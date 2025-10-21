using UnityEngine;

public class ObjectsDropManager : MonoBehaviour
{
    [Header("Variables")]
    public static ObjectsDropManager instance { get; private set; }
    public GameObject[] objectsToDrop { get; private set; }
    [SerializeField] private float dropChance = 0.7f; 
    [SerializeField] private float dropOffsetY = 0.5f;

    //==================================================================


    #region _UNITY CALLBACKS_
    private void Awake()
    {
        // Gets droppable objects from Resources folder
        try { 
            objectsToDrop = Resources.LoadAll<GameObject>("DropObjects");
        }
        catch
        {
            Debug.LogWarning("No objects found in Resources/DropObjects folder.");
        }

        // Singleton instantiation
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    #endregion

    //==================================================================

    // DROP OBECJT LOGIC //
    
    // Called to attempt to drop an object at the specified position
    public void DropObject(Vector3 position)
    {
        if (objectsToDrop.Length == 0) return;

        if (Random.Range(0f, 1f) <= dropChance)
        {
            int randomIndex = Random.Range(0, objectsToDrop.Length);
            Instantiate(objectsToDrop[randomIndex], position + new Vector3(0, dropOffsetY, 0), Quaternion.identity);
        }

    }


}
