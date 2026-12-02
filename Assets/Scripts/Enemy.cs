using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ActionsOfPlayer
{
    public class Enemy 
    {
        private int maxHealth;
        private int currentHealth;
        public int MaxHealth => maxHealth;
        public int CurrentHealth => currentHealth;
        public bool IsDead =>  currentHealth == 0;
        
        public Enemy()
        {
            maxHealth = 100;
            currentHealth = maxHealth;
        }

     

        public void TakeDamage(int damage)
        {
            if(damage <= 0 || IsDead) return;
            
            if (currentHealth - damage <= 0)
            {
                currentHealth = 0;
                Debug.Log($"Enemy is DEAD, Damage is{damage}");
                return;
            }
            currentHealth -= damage;
            Debug.Log($"Enemy's health: {currentHealth}");
        }
    }
}
