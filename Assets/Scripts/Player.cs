using System;
using UnityEngine;

namespace ActionsOfPlayer
{
    public class Player
    {
        private int maxHealth;
        private int currentHealth;
        private Weapon _weapon;
       

        public Player(Weapon weapon)
        {
            maxHealth = 100;
            currentHealth = maxHealth;
            _weapon = weapon;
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
                if (value < 0) currentHealth = 0;
                else if (value > maxHealth) currentHealth = maxHealth;
                else currentHealth = value;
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

        public void Attack(Enemy enemy)
        {
            if(enemy == null){
                Debug.Log("Enemy is null");
                return;
            } 
            if (_weapon == null)
            {
                Debug.Log("Weapon is Broken!");
                return;
            } 
            _weapon.Attack(enemy);
        }
    }
}
