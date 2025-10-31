using UnityEngine;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour, IDamage
{
    private float projectileDamage = 0.0f;
    
    public float OutputDamage()
    {
        return projectileDamage;
    }
    public void SetDamage(float newDamage)
    {
        projectileDamage = newDamage;
    }
}