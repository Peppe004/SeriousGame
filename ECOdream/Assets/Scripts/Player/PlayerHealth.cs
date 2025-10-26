using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;
    PlayerController playerController;

    void Start()
    {
        currentHealth = maxHealth;
        playerController = GetComponent<PlayerController>();
        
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
        if(!playerController.isInvulnerable){

            currentHealth -= damage;
            Debug.Log("Player took " + damage + " damage. Current health: " + currentHealth);
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

            if (currentHealth <= 0)
            {
                Die();
            }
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
