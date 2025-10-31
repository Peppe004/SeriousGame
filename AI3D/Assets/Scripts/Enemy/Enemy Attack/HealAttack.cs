using UnityEngine;
using System.Collections.Generic;

public class HealAttack : MonoBehaviour, IAttack
{
    //Questo deve curae il nemico con salute più bassa, ogni tot tempo
    [SerializeField] private EnemyAI enemyAI;
    private List<Enemy> enemies = new List<Enemy>();
    [SerializeField] private float damagePerWave = 2.0f; // Damage increase per wave
    private float healAmount = 10.0f;

    [Header("Animations")]
    [SerializeField] private EnemyAnimation animationController;

    void Start()
    {
        if(enemyAI == null)
        {
            enemyAI = GetComponentInParent<EnemyAI>();
        }
        if (animationController == null)
        {
            animationController = GetComponentInParent<EnemyAnimation>();
            if (animationController == null)
            {
                Debug.LogError("EnemyAnimation component is not found on the GameObject.");
            }
        }
        //enemies = SpawnManager.instance.aliveEnemies; // Assuming SpawnManager keeps track of all alive enemies
    }
    public void Attack()
    {
        //Itera nella lista e sceglie un nemico da curare 
        Enemy enemyToHeal = PickEnemyToHeal();

        if (enemyToHeal != null && enemyToHeal.health < enemyToHeal.maxHealth)
        {
            animationController.AttackAnimation();
            enemyAI.SetTarget(enemyToHeal.gameObject); // Set the target for the enemy AI to the one being healed
            enemyToHeal.health += enemyToHeal.health < enemyToHeal.maxHealth ? enemyToHeal.maxHealth % 2 : 0;
            //Debug.Log("Healed " + enemyToHeal.name + " to " + enemyToHeal.health);
        }
        else
        {
            enemyAI.SetTarget(GameObject.FindGameObjectWithTag("Player")); // Reset target to player if no enemy to heal
            Debug.Log("No enemy to heal or enemy is not tagged as 'Enemy'");
            return;
        }
    }

    private Enemy PickEnemyToHeal()
    {
        Enemy enemyToHeal = null;
        float lowestHealth = 1;

        foreach (Enemy enemy in enemies)
        {
            if (enemy != null && enemy.health < enemy.maxHealth)
            {
                if (enemy.health / enemy.maxHealth < lowestHealth)
                {
                    lowestHealth = enemy.health / enemy.maxHealth;
                    enemyToHeal = enemy;
                }
            }
        }

        return enemyToHeal;
    }

    public void SetDamage(int wave)
    {
        healAmount = damagePerWave * wave; // Set the heal amount
    }
    public WeaponType GetWeaponType()
    {
        return WeaponType.Heal; // Assuming you have a Heal type in your WeaponType enum
    }
}