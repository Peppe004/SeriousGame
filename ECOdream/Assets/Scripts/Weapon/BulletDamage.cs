using UnityEngine;

public class BulletDamage :MonoBehaviour, IDamage
{
    [SerializeField] private float bulletDamage = 5.0f;

    public float OutputDamage()
    {
        return bulletDamage;
    }
}
