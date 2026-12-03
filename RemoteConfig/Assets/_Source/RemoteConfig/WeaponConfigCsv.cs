using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace RemoteConfig
{
    internal static class WeaponConfigCsv
    {
        private const string Field = @"(?:""(?<value>(?:[^""]|"""")*)""|(?<value>[^"",\r\n]*))";
        private const string EndOfRow = @"(?:\r\n|\n|\r|\z)";
        private static readonly Regex _row = new Regex(
            @"\G(?:(?<blank>[ \t]*" + EndOfRow + ")|" + Field + "," + Field + "," + Field + EndOfRow + ")");

        public static bool TryParse(
            string csv, out Dictionary<string, (int Damage, float Cooldown)> config, out string error)
        {
            config = new Dictionary<string, (int Damage, float Cooldown)>(StringComparer.Ordinal);
            csv = csv.TrimStart('\uFEFF');
            bool hasHeader = false;
            int position = 0;
            int rowNumber = 0;

            while (position < csv.Length)
            {
                rowNumber++;
                Match row = _row.Match(csv, position);
                if (!row.Success)
                {
                    error = $"CSV row {rowNumber} must contain three fields.";
                    return false;
                }

                position += row.Length;
                if (row.Groups["blank"].Success)
                    continue;

                CaptureCollection fields = row.Groups["value"].Captures;
                string id = fields[0].Value.Replace("\"\"", "\"").Trim();
                string damageText = fields[1].Value.Trim();
                string cooldownText = fields[2].Value.Trim();

                if (!hasHeader)
                {
                    if (id != "id" || damageText != "damage" || cooldownText != "cooldown")
                    {
                        error = "Expected the CSV header id,damage,cooldown.";
                        return false;
                    }

                    hasHeader = true;
                    continue;
                }

                if (string.IsNullOrEmpty(id) || config.ContainsKey(id))
                {
                    error = $"CSV row {rowNumber} has an empty or duplicate id '{id}'.";
                    return false;
                }

                if (!int.TryParse(damageText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int damage) ||
                    damage < 0)
                {
                    error = $"CSV row {rowNumber} ('{id}') requires a non-negative integer damage.";
                    return false;
                }

                if (!float.TryParse(cooldownText.Replace(',', '.'), NumberStyles.Float,
                        CultureInfo.InvariantCulture, out float cooldown) ||
                    float.IsNaN(cooldown) || float.IsInfinity(cooldown) || cooldown <= 0f)
                {
                    error = $"CSV row {rowNumber} ('{id}') requires a finite cooldown greater than zero.";
                    return false;
                }

                config.Add(id, (damage, cooldown));
            }

            error = config.Count == 0 ? "The CSV contains no weapon rows." : null;
            return error == null;
        }
    }
}
