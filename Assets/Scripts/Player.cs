using System;

namespace ActionsOfPlayer
{
    public class Player
    {
        private int maxHealth;
        private int currentHealth;
        public event Action<int> HealthChanged;

        public Player()
        {
            maxHealth = 100;
            currentHealth = maxHealth;
        }
    
        public bool IsDead => currentHealth == 0;
   
    

        public int MaxHealth
        {
            get {return maxHealth;} 
        }

        public int CurrentHealth
        {
            get {return currentHealth;}
            set
            {
                int oldHealth = currentHealth;
                if (value < 0) currentHealth = 0;
                else if (value > maxHealth) currentHealth = maxHealth;
                else currentHealth = value;
                if(oldHealth != currentHealth)HealthChanged?.Invoke(currentHealth);
            }
        }
        public void TakeDamage(int damage)
        {
            if (damage <= 0) return;
            CurrentHealth -= damage;
        }

        public void Heal(int amount)
        {
            if(amount <= 0 || IsDead) return;
            CurrentHealth += amount;
        }
    }
}
