using UnityEngine;
using System.Collections;


public class ExplodeAttack : MonoBehaviour, IAttack
{
    [SerializeField] private float explosionDamage = 100.0f;
    [SerializeField] private LayerMask excludedLayers;
    [SerializeField] private GameObject explosionEffect;
    private Enemy enemy;

    private void Awake()
    {
        if (enemy == null)
            enemy = GetComponent<Enemy>();
        if (explosionEffect == null)
            Debug.LogWarning("Explosion effect not assigned in ExplodeAttack.");
        else
            Debug.Log("Explosion effect assigned in ExplodeAttack.");
    }

    public void Attack()
    {
        Debug.Log("ExplodeAttack triggered.");
        CheckForPlayer();
    }

    public void SetDamage(int dmg)
    {
        
    }

    public WeaponType GetWeaponType()
    {
        return WeaponType.None;
    }

    private void CheckForPlayer()
    {
        Collider[] collider = Physics.OverlapSphere(transform.position, 10.0f, ~excludedLayers);
        foreach (Collider hit in collider)
        {
            IDamageable damageable = hit.GetComponent<IDamageable>();
            if (damageable != null)
            {
                Debug.Log("Imboutta blow...");

                damageable.TakeDamage(explosionDamage);
                StartCoroutine(ExplodeRoutine());
                enemy.Die();

            }
        }
    }
    
    private IEnumerator ExplodeRoutine()
    {
        if (explosionEffect == null)
        {
            Debug.LogWarning("No ParticleSystem assigned.");
            yield return null;
        }

        Debug.Log("Explosion effect played.");
        Instantiate(explosionEffect, transform.position, Quaternion.identity);
        ParticleSystem[] particles = explosionEffect.GetComponentsInChildren<ParticleSystem>();
        foreach (ParticleSystem ps in particles)
        {
            ps.Play();
        }
        yield return new WaitForSeconds(2.0f);

    }
}
