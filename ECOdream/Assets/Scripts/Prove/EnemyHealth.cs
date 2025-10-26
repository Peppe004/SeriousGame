using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    void Start()
    {
        currentHealth = maxHealth;
        
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent<IDamage>(out IDamage damageDealer))
        {
            float damage = damageDealer.OutputDamage();
            TakeDamage(damage);
        }
        else
        {
            Debug.Log(collision.gameObject.name + " non ha un componente IDamage.");
        }
    }

    public void TakeDamage(float damage)
    {
            currentHealth -= damage;
            Debug.Log("Player took " + damage + " damage. Current health: " + currentHealth);
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

            if (currentHealth <= 0)
            {
                Die();
            }
    }

    public Transform GetTransform()
    {
        return this.transform;
    }

    private void Die()
    {
        Debug.Log("Player has died.");
    }
}
