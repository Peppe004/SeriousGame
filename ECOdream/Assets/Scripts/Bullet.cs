using UnityEngine;

public class Bullet : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Colpito:" + other.name);
        Destroy(gameObject);
    }
}
