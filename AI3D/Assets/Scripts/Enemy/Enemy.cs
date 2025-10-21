using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour, IDamageable
{
    public float maxHealth = 100;
    [SerializeField] private int exp = 1;
    [SerializeField] private int level = 1;
    public float health;

    public void TakeDamage(float damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    private void AddSelfToDamageableList()
    {
        GameManager.instance.GetDamageables().Add(this);    
    }

    public void Die()
    {
        // destroy the enemy object and removes it from the damageables list
        GameManager.instance.GetDamageables().Remove(this);
        //GameEventsManager.instance.enemyEvents.EnemyDeath(exp);
        ObjectsDropManager.instance.DropObject(transform.position);
        gameObject.SetActive(false);
        Destroy(gameObject);
    }
    
    private void OnEnable()
    {
        health = maxHealth;
        AddSelfToDamageableList();
    }

    /* public void CalculateStats(int level)
    {
        this.level = level;
        // Calculate stats based on level
        maxHealth = 100 + (level * 10);
        health = maxHealth;
        exp = 1 + level;
    } */

    public Transform GetTransform()
    {
        return transform;
    }
}

