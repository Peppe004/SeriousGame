using Unity.VisualScripting;
using UnityEngine;

public class PickUpAndDrop : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    public float pickUpRange = 3f;
    [SerializeField] private Transform hand;

    private Rigidbody currentObjectRB;
    private Collider currentObjectCollider;
    private Quaternion originalRotation;
    private Vector3 originalScale;
    [SerializeField] private float heldObjectScale = 0.5f;

    void Update()
    {
        HandleEClick();
        HandleRightClick();
    }

    void HandleEClick()
    {
        if (!Input.GetKeyDown(KeyCode.E)) return;

        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        if (!Physics.Raycast(ray, out RaycastHit hit, pickUpRange)) return;

        GameObject target = hit.collider.gameObject;

        if (currentObjectRB == null && target.CompareTag("Pickable"))
        {
            PickUpObject(target);
        }
        else if (currentObjectRB != null && target.CompareTag("Pickable"))
        {
            ReplaceObject(target);
        }
    }

    void HandleRightClick()
    {
        if (!Input.GetMouseButtonDown(1)) return;

        DropObject();

    }

    void PickUpObject(GameObject hit)
    {
        if (hit.GetComponent<Rigidbody>() == null) return;

        currentObjectRB = hit.GetComponent<Rigidbody>();
        currentObjectCollider = hit.GetComponent<Collider>();
        originalRotation = currentObjectRB.transform.rotation;
        originalScale = currentObjectRB.transform.localScale;

        AttachToHand();

        Debug.Log("Raccolto: " + currentObjectRB.name);
    }

    void DropObject()
    {
        if (currentObjectRB == null) return;

        currentObjectRB.isKinematic = false;
        currentObjectRB.useGravity = true;
        currentObjectCollider.enabled = true;
        currentObjectCollider.isTrigger = false;
        currentObjectRB.transform.SetParent(null);

        // Sposta l’oggetto un po’ in avanti e in alto per evitare che attraversi il pavimento o il player
        currentObjectRB.transform.position = hand.position + hand.forward * 0.5f + Vector3.up * 0.2f;

        currentObjectRB.transform.rotation = originalRotation;
        currentObjectRB.transform.localScale = originalScale;

        ClearState();
    }


    void AttachToHand()
    {
        currentObjectRB.isKinematic = true;
        currentObjectRB.useGravity = false;
        currentObjectRB.transform.SetParent(hand);
        currentObjectRB.transform.localPosition = Vector3.zero;
        currentObjectRB.transform.localRotation = Quaternion.identity;

        // Scala proporzionale all’originale
        currentObjectRB.transform.localScale = originalScale * heldObjectScale;

        // Disabilita il collider mentre lo tieni
        currentObjectCollider.enabled = false;
    }
    private void ClearState()
    {
        currentObjectRB = null;
        currentObjectCollider = null;
    }

    void ReplaceObject(GameObject obj)
    {
        DropObject();
        PickUpObject(obj);
    }


}
