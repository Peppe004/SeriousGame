using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCamera : MonoBehaviour
{
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private Transform playerOrientation;
    
    //Camera variables
    [SerializeField] private float cameraSensitivity = 1f;
    private float xRotation;
    private float yRotation;
    void Start()
    {
        xRotation = playerOrientation.transform.rotation.eulerAngles.x;
        yRotation = playerOrientation.transform.rotation.eulerAngles.y;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 lookDirection = cameraSensitivity * lookAction.action.ReadValue<Vector2>();
        xRotation -= lookDirection.y;
        yRotation += lookDirection.x;

        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        playerOrientation.rotation = Quaternion.Euler(0, yRotation, 0);
    }

}
