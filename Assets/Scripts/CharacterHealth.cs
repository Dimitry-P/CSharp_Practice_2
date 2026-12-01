using UnityEngine;

namespace ActionsOfPlayer
{
    public class CharacterHealth : MonoBehaviour
    {
        private Player player;
        private int damage = 100;
        private int regainHealthLev = 20;
      
        private void Awake()
        {
            player = new Player();
        }

        private void OnEnable()
        {
            if (player == null) return;
            player.HealthChanged += OnHealthChanged;
        }
        
        private void OnHealthChanged(int curHealth)
        {
            Debug.Log($"Current health changed: {curHealth}");
        }

        private void OnDisable()
        {
            if (player == null) return;
            player.HealthChanged -= OnHealthChanged;
        }

        private void Start()
        {
            Debug.Log($"Current Health: {player.CurrentHealth}");
            MakeDamage();
            Debug.Log($"Current Health: {player.CurrentHealth}");
            RegainHealth();
            Debug.Log($"Current Health: {player.CurrentHealth}");
        }
        
        public void MakeDamage()
        {
            player.TakeDamage(damage);
            if (player.IsDead)
            {
                Debug.Log($"Player is dead!");
            }
            else
            {
                Debug.Log($"Player is now health: {player.CurrentHealth}");
            }
        }

        public void RegainHealth()
        {
            player.Heal(regainHealthLev);
        }
    }
}
