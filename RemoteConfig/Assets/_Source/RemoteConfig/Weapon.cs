using UnityEngine;

namespace RemoteConfig
{
    public class Weapon : MonoBehaviour
    {
        [SerializeField] private string id;
        [SerializeField, Min(0)] private int damage = 1;
        [SerializeField, Min(0.01f)] private float cooldown = 1f;

        public string Id => id;
        public int Damage => damage;
        public float Cooldown => cooldown;

        public void ApplyConfig(int damage, float cooldown)
        {
            this.damage = damage;
            this.cooldown = cooldown;
        }
    }
}
