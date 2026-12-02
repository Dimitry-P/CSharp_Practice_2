using UnityEngine;

namespace ActionsOfPlayer
{
    public class BattleTestRunner : MonoBehaviour
    {
        private void Start()
        {
            Weapon weapon = new Weapon();
            Player player = new Player(weapon);
            Enemy enemy = new Enemy();

            player.Attack(enemy);
            player.Attack(enemy);
            player.Attack(enemy);
            player.Attack(enemy);
        }
    }
}