using UnityEngine;

public class GunFire : MonoBehaviour
{
    public Camera playerCamera; 
    public Transform muzzlePoint; 
    public GameObject bulletPrefab; 
    public float bulletSpeed = 50f; 
    public float maxDistance = 1000f;

    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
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
        
        // Aggiungi forza al proiettile per farlo muovere in quella direzione
        bullet.GetComponent<Rigidbody>().linearVelocity = direction * bulletSpeed;
    }
}