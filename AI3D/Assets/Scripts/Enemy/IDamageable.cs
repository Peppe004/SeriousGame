using UnityEngine;

// Interface for damageable objects
public interface IDamageable
{
    void TakeDamage(float damage);

    Transform GetTransform();
}