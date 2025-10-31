using UnityEngine;

public class RangedAttack : MonoBehaviour, IAttack
{
    /*--------------------------------------------------------------------
    Mettere questo script sul nemico che deve sparare e assegnare il prefab del proiettile
    --------------------------------------------------------------------*/

    [Header("Projectile Settings")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float damagePerWave = 2.0f; // Damage increase per wave
    private float projectileDamage = 10.0f;
    [SerializeField] private float projectileSpeed = 1.0f;
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private GameObject projectileSpawnPoint;

    [Header("Animations")]
    [SerializeField] private EnemyAnimation animationController;

    private GameObject target;

    void Awake()
    {
        if (projectilePrefab == null)
        {
            Debug.LogError("Projectile prefab is not assigned in the inspector.");
        }
        if (projectileSpawnPoint == null)
        {
            Debug.LogError("Projectile spawn point is not assigned in the inspector.");
        }
        if (animationController == null)
        {
            animationController = GetComponentInParent<EnemyAnimation>();
            if (animationController == null)
            {
                Debug.LogError("EnemyAnimation component is not found on the GameObject.");
            }
        }
    }

    ////////////////////////////////////////////////////////////////////
    /////////////////// IAttack Interface Implementation ///////////////
    ////////////////////////////////////////////////////////////////////
    public void Attack()
    {
        animationController.AttackAnimation();

        GameObject projectile = Instantiate(projectilePrefab, projectileSpawnPoint.transform.position, Quaternion.identity);
        Projectile projectileScript = projectile.GetComponent<Projectile>();
        Rigidbody projectileRb = projectile.GetComponent<Rigidbody>();
        if (projectileScript != null)
        {
            projectileScript.SetDamage(
                projectileDamage
            );
        }
        else
        {
            Debug.LogError("Projectile script not found on the projectile prefab.");
            return;
        }
        projectile.transform.LookAt(target.transform);
        projectileRb.AddForce(projectileSpeed * projectile.transform.forward, ForceMode.Impulse);
        Destroy(projectile, lifeTime); // Destroy the projectile after a certain time
    }
    public void SetDamage(int wave)
    {
        // Calculate the new damage based on the wave number
        float projectileDamage = damagePerWave * wave;
    }

    public WeaponType GetWeaponType()
    {
        return WeaponType.Ranged;
    }
    ////////////////////////////////////////////////////////////////////
    ////////////////////////////////////////////////////////////////////
    ////////////////////////////////////////////////////////////////////
    public void SetTarget(GameObject newTarget)
    {
        target = newTarget;
    }
}

        


    
           


