using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ActionsOfPlayer
{
    public class Weapon
    {
        private int maxDurability;
        private int currentDurability;
        private int damage;
        public int MaxDurability => maxDurability;
        public int CurrentDurability => currentDurability;
        public int Damage => damage;
        
        
       
        private bool weaponIsBroken => currentDurability == 0;

        public Weapon()
        {
            maxDurability = 100;
            currentDurability = maxDurability;
            damage = 30;
        }


        public void Attack(Enemy enemy)
        {
            if(enemy == null) return;
            if (weaponIsBroken) return;
            enemy.TakeDamage(this.Damage);
        }

        public void TakeDamage(int damage)
        {
            if (damage <= 0)return;
            if (currentDurability - damage <= 0)currentDurability = 0;
            if (weaponIsBroken == true)
            {
                Debug.Log("Weapon is Broken!");
                return;
            }
            currentDurability -= damage;
        }

        public void Repair(int amount)
        {
            if (amount <= 0 || currentDurability == maxDurability)return;
            if (currentDurability + amount >= maxDurability)
            {
                currentDurability = maxDurability;
                return;
            }
            else
            {
                currentDurability += amount;
            }
        }
    }
}

