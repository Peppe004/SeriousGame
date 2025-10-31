using UnityEngine;

public class Shooting : MonoBehaviour
{
    [SerializeField] private Camera playerCamera; 
    [SerializeField] private Transform muzzlePoint; 
    [SerializeField] private GameObject bulletPrefab; 
    [SerializeField] private float bulletSpeed = 50f;
    [SerializeField] private float maxDistance = 1000f;
    [SerializeField] private float nextFire = 0.0f;
    [SerializeField] private float fireRate = 0.08f; // Intervallo di fuoco in secondi
    [SerializeField] private GameObject explosionEffect;


    private void Awake()
    {
        explosionEffect.SetActive(false);
    }
    void Update()
    {
        if (Input.GetButton("Fire1") && Time.time > nextFire)
        {
            nextFire = Time.time + fireRate; 
            Shoot();
        }
    }

    void Shoot()
    {
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        // Punto di destinazione del proiettile
        Vector3 targetPoint;
        if (Physics.Raycast(ray, out hit, maxDistance))
        {
            // Se colpisce qualcosa, il target è il punto di impatto
            targetPoint = hit.point;
        }
        else
        {
            // Se non colpisce nulla, il target è un punto lontano nella direzione della camera
            targetPoint = ray.GetPoint(maxDistance);
        }

        // Calcola la direzione dalla canna del fucile al punto di destinazione
        Vector3 direction = (targetPoint - muzzlePoint.position).normalized;

        // Istanzia il proiettile nel punto della canna e con la sua rotazione
        GameObject bullet = Instantiate(bulletPrefab, muzzlePoint.position, muzzlePoint.rotation);
        Spark(explosionEffect);
        // Aggiungi forza al proiettile per farlo muovere in quella direzione
        bullet.GetComponent<Rigidbody>().linearVelocity = direction * bulletSpeed;
    }
    
    private void Spark(GameObject explosion)
    {
        explosion.SetActive(true);
        ParticleSystem[] particles = explosion.GetComponentsInChildren<ParticleSystem>();
        foreach (ParticleSystem ps in particles)
        {
            ps.Play();
        }
    }
}