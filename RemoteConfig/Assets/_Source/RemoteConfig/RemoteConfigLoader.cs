using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

namespace RemoteConfig
{
    public class RemoteConfigLoader : MonoBehaviour
    {
        private const string CacheFileName = "weapon-config.csv";

        [SerializeField] private string url = "https://docs.google.com/spreadsheets/d/e/2PACX-1vTtSYQ5DLzRF8MQwJT5b2g4eGx9M3NKd0_lAZ6ooqo9E3SxXqepoRmSlIyQXuL9b24XmZj3laqoaR8O/pub?gid=0&single=true&output=csv";
        [SerializeField, Min(1)] private int timeout = 10;
        [SerializeField] private Weapon[] weapons = Array.Empty<Weapon>();

        private string CachePath => Path.Combine(Application.persistentDataPath, CacheFileName);

        private IEnumerator Start()
        {
            string error = "Set a valid HTTP or HTTPS config URL in Inspector.";
            if (Uri.TryCreate(url, UriKind.Absolute, out Uri configUri) &&
                (configUri.Scheme == Uri.UriSchemeHttps || configUri.Scheme == Uri.UriSchemeHttp))
            {
                using UnityWebRequest request = UnityWebRequest.Get(configUri);
                request.timeout = timeout;
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    string csv = request.downloadHandler.text;
                    if (TryReadConfig(csv, out var remoteConfig, out error))
                    {
                        SaveCache(csv);
                        ApplyConfig(remoteConfig, "remote CSV");
                        yield break;
                    }
                }
                else
                {
                    error = request.error;
                }
            }

            Debug.LogWarning($"[RemoteConfig] Remote config unavailable: {error}", this);

            if (TryLoadCache(out var cachedConfig, out error))
            {
                ApplyConfig(cachedConfig, "local cache");
                yield break;
            }

            Debug.LogError($"[RemoteConfig] Local config unavailable: {error} Using weapon defaults.", this);
        }

        private bool TryReadConfig(
            string csv, out Dictionary<string, (int Damage, float Cooldown)> config, out string error)
        {
            if (!WeaponConfigCsv.TryParse(csv, out config, out error))
                return false;

            foreach (Weapon weapon in weapons)
            {
                if (weapon != null && !config.ContainsKey(weapon.Id ?? string.Empty))
                {
                    error = $"No CSV row matches '{weapon.name}' with id '{weapon.Id}'.";
                    return false;
                }
            }

            return true;
        }

        private bool TryLoadCache(
            out Dictionary<string, (int Damage, float Cooldown)> config, out string error)
        {
            try
            {
                return TryReadConfig(File.ReadAllText(CachePath), out config, out error);
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                config = null;
                error = exception.Message;
                return false;
            }
        }

        private void SaveCache(string csv)
        {
            string cachePath = CachePath;
            string temporaryPath = cachePath + ".tmp";

            try
            {
                Directory.CreateDirectory(Application.persistentDataPath);
                File.WriteAllText(temporaryPath, csv);

                if (File.Exists(cachePath))
                    File.Replace(temporaryPath, cachePath, null);
                else
                    File.Move(temporaryPath, cachePath);
            }
            catch (Exception exception) when (exception is IOException || exception is UnauthorizedAccessException)
            {
                Debug.LogWarning($"[RemoteConfig] Could not save the local config: {exception.Message}", this);
            }
        }

        private void ApplyConfig(Dictionary<string, (int Damage, float Cooldown)> config, string source)
        {
            foreach (Weapon weapon in weapons)
            {
                if (weapon == null)
                    continue;

                var (damage, cooldown) = config[weapon.Id];
                weapon.ApplyConfig(damage, cooldown);
                Debug.Log($"[RemoteConfig] {weapon.Id}: damage={damage}, cooldown={cooldown} ({source}).", weapon);
            }
        }
    }
}
