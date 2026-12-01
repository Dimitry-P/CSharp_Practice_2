using UnityEngine;

public class CharacterHealth : MonoBehaviour
{
    private Player player;
    private int damage = 100;
    private int regainHealthLev = 20;
  
    public void Awake()
    {
        player = new Player();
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
