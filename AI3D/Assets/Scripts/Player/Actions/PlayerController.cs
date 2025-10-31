using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Mouse and Movement Settings")]
    #region 
    [SerializeField] private Transform playerCamera;
    [SerializeField][Range(0.0f, 0.5f)] private float mouseSmoothTime = 0.03f;
    [SerializeField] private bool cursorLock = true;
    [SerializeField] private float mouseSensivity = 3.5f;
    [SerializeField] private float speed = 10.0f;
    private Transform myTransform;
    private float cameraCap;
    private Vector2 currentMouseDelta;
    private Vector2 currentMouseDeltaVelocity;
    private CharacterController controller;
    #endregion

    [Header("Dodge Parameters")]
    #region
    public bool isDodging;
    [SerializeField] private float dodgeSpeed = 25f;
    [SerializeField] private float dodgeDuration = 0.3f;
    [SerializeField] private float dodgeTotalTime = 0.8f;
    [SerializeField] private float dodgeCooldown = 1f;
    private float lastDodgeTime;
    public bool isInvulnerable;
    #endregion

    [Header("Gravity Parameters")]
    #region
    [SerializeField] private float gravity = -19.62f;
    private float verticalVelocity;
    [SerializeField] private float jumpHeight = 5f;
    #endregion

    void Start()
    {
        controller = GetComponent<CharacterController>();
        myTransform = GetComponent<Transform>();

        if (cursorLock)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void Update()
    {
        /*if (PauseMenu.GameIsPaused)
        {
            return;
        }*/

        UpdateMouse();
        UpdateMove();
        ApplyGravity();
        Dodge();
        Jump();
    }

    void UpdateMouse()
    {
        Vector2 targetMouseDelta = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
        currentMouseDelta = Vector2.SmoothDamp(currentMouseDelta, targetMouseDelta, ref currentMouseDeltaVelocity, mouseSmoothTime);

        cameraCap -= currentMouseDelta.y * mouseSensivity;
        cameraCap = Mathf.Clamp(cameraCap, -90f, 90f);

        playerCamera.localEulerAngles = Vector3.right * cameraCap;
        transform.Rotate(Vector3.up * currentMouseDelta.x * mouseSensivity);
    }

    void UpdateMove()
    {

        if (isDodging)
        {
            return;
        }

        // Legge solo input orizzontali
        Vector3 movementInput = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));

        if (movementInput.magnitude > 1f)
            movementInput.Normalize();

        // Converte l'input in movimento relativo al player (sempre su asse XZ)
        Vector3 move = myTransform.right * movementInput.x + myTransform.forward * movementInput.z;

        // Applica solo il movimento orizzontale
        controller.Move(move * Time.deltaTime * speed);
    }
    
    private void ApplyGravity()
    {

            // Applica gravità
            if (controller.isGrounded && verticalVelocity < 0)
            {
                // Se siamo a terra resetta la velocità verticale
                verticalVelocity = -2f; 
            }
            else
            {
                // Se siamo in aria, accumula gravità
                verticalVelocity += gravity * Time.deltaTime;
            }

            // Applica il movimento verticale (solo gravità)
            controller.Move(new Vector3(0, verticalVelocity * Time.deltaTime, 0));
        }

    private void Dodge()
    {
        // Controllo se siamo a terra per schivare
        if (Input.GetKeyDown(KeyCode.V) && controller.isGrounded && Time.time > lastDodgeTime + dodgeTotalTime + dodgeCooldown && !isDodging)
        {
            Debug.Log("Dodge!");
            StartCoroutine(PerformDodge());
        }
    }

    private IEnumerator PerformDodge()
    {
        isDodging = true;
        isInvulnerable = true;
        lastDodgeTime = Time.time;

        Vector3 dodgeInput = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));

        if (dodgeInput.magnitude < 0.1f)
        {
            dodgeInput = Vector3.back;
        }
        dodgeInput.Normalize();

        Vector3 dodgeDirection = myTransform.TransformDirection(dodgeInput);

        float timer = 0f;
        while (timer < dodgeDuration)
        {
            // Calcola il movimento per questo frame
            Vector3 movement = dodgeDirection * dodgeSpeed * Time.deltaTime;

            controller.Move(movement);

            timer += Time.deltaTime;
            yield return null;
        }

        float remainingTime = dodgeTotalTime - dodgeDuration;
        if (remainingTime > 0)
        {
            yield return new WaitForSeconds(remainingTime);
        }

        isDodging = false;
        isInvulnerable = false;
    }
    
    private void Jump()
    {
        if (!controller.isGrounded)
            return; 

        if(Input.GetKeyDown(KeyCode.Space))
        {
            verticalVelocity += jumpHeight;
            controller.Move(Vector3.up * verticalVelocity * Time.deltaTime);
            Debug.Log("The Nigga Hooped!");
        }
    }
}