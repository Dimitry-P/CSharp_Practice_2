using Unity.VisualScripting;
using UnityEngine;

public class Player
{
    private int maxHealth;
    private int currentHealth;

    public Player()
    {
        maxHealth = 100;
        currentHealth = maxHealth;
    }
    
    public bool IsDead
    {
        get
        {
            if(currentHealth == 0) return true;
            return false;
        }
    }
    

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
        if(amount <= 0) return;
        CurrentHealth += amount;
    }
}



public class CharacterHealth
{
    private Player player;
    private int damage = 30;
    private int regainHealthLev = 20;
    private bool playerDied = false;
  
    public void Awake()
    {
        player = new Player();
    }

    private void Start()
    {
        player.CurrentHealth = player.MaxHealth;
    }
    
    public void MakeDamage()
    {
        player.TakeDamage(damage);
        playerIsDead();
    }

    public void RegainHealth()
    {
        player.Heal(regainHealthLev);
    }

    private void playerIsDead()
    {
        if (player.IsDead)
        {
            playerDied = true;
        }
    }
}
