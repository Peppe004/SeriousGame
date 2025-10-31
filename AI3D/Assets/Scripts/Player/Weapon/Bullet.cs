using UnityEngine;

public class Bullet : MonoBehaviour, IDamage
{
    private void Start()
    {
        Destroy(gameObject, 0.5f); 
    }
    void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }

    [SerializeField] private float bulletDamage = 5.0f;

    public float OutputDamage()
    {
        return bulletDamage;
    }
}
