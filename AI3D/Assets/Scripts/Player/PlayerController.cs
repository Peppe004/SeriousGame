using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour, IDamageable
{
    //Player components
    [SerializeField] private Rigidbody playerRigidbody;
    [SerializeField] private Transform orientation;


    //Input System variables
    InputSystem_Actions playerInputActions;

    //Movement variables
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    private Vector3 _moveDirection;

    ///////////////////////////////////
    ///////////////////////////////////
    ///////////////////////////////////
    void Awake()
    {
        if(playerRigidbody == null)
            playerRigidbody = GetComponent<Rigidbody>();
        if(orientation == null)
            orientation = transform.Find("Orientation");
        playerInputActions = new InputSystem_Actions();
        playerInputActions.Enable();
    }
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        // Prevents the player from tipping over
        playerRigidbody.freezeRotation = true; 
    }

    void Update()
    {
        GetMoveDirection();
    }

    void FixedUpdate()
    {
        Move();
    }
    ///////////////////////////////////
    ///////////////////////////////////
    ///////////////////////////////////
    
    void GetMoveDirection()
    {
        Vector2 tempDirection = playerInputActions.Player.Move.ReadValue<Vector2>().normalized;
        _moveDirection = new Vector3(tempDirection.x, 0, tempDirection.y);
        _moveDirection = orientation.gameObject.transform.TransformDirection(_moveDirection);
    }


    ///////////////////////////////////
    ///////////////////////////////////
    ///////////////////////////////////

    void Move()
    {
        Vector3 move = moveSpeed * 100f * Time.deltaTime * _moveDirection;
        playerRigidbody.AddForce(move, ForceMode.Force);
    }

    public void TakeDamage(float damage)
    {
        // Implement damage logic here
        Debug.Log("Player took " + damage + " damage.");
    }
    
    public Transform GetTransform()
    {
        return transform;
    }   

}
