using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(SphereCollider))]
public class Attack : MonoBehaviour
{
    public int damage = 10;
    public float attackDelay = 5f;
    public float attackRadius = 5f;
    public delegate void AttackEvent(IDamageable target);
    public AttackEvent OnAttack;
    private float lastAttackTime = 0f;

    private void Awake()
    {
        SphereCollider sphereCollider = GetComponent<SphereCollider>();
        sphereCollider.isTrigger = true;
        sphereCollider.radius = attackRadius;
    }

    /* private void OnTriggerEnter(Collider other)
    {
        IDamageable damageable = other.GetComponent<IDamageable>();

        if (damageable != null && !damageables.Contains(damageable))
        {
            damageables.Add(damageable);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        IDamageable damageable = other.GetComponent<IDamageable>();

        if (damageable != null && damageables.Contains(damageable))
        {
            damageables.Remove(damageable);
        }
    }

    private void Update()
    {
        if (Time.time >= lastAttackTime + attackDelay)
        {
            PerformAttack();
            lastAttackTime = Time.time; //Update the last attack time
        }
    }

    private void PerformAttack()
    {
        // Check if there are any damageables in the list
        for (int i = damageables.Count - 1; i >= 0; i--)
        {
            IDamageable damageable = damageables[i];

            if (damageable != null && damageable.GetTransform().gameObject.activeSelf)
            {
                damageable.TakeDamage(damage);
                OnAttack?.Invoke(damageable);
            }
            else
            {
                damageables.RemoveAt(i);
            }
        }
    } */
}

