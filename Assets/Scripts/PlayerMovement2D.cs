using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement2D : MonoBehaviour
{
    public InputActionAsset inputActions;
    [Header("Movement")]
    [SerializeField]private InputAction moveAction;

    [SerializeField]private Vector2 moveInput;
    [SerializeField]private Rigidbody2D rigidbody2D;

    public float moveSpeed = 5f;

    private void Awake()
    {
        var playerActionMap = inputActions.FindActionMap("Player");
        moveAction = playerActionMap.FindAction("Move");

        rigidbody2D = GetComponent<Rigidbody2D>();
    }
    private void OnEnable()
    {
        inputActions.FindActionMap("Player").Enable();
    }

    private void OnDisable()
    {
        inputActions.FindActionMap("Player").Disable();
    }

    // Update is called once per frame
    void Update()
    {
        moveInput = moveAction.ReadValue<Vector2>();
        
        if (Mathf.Abs(moveInput.x) > 0.6f && Mathf.Abs(moveInput.y) > 0.6f)
        {
            moveInput = new Vector2(Mathf.Sign(moveInput.x), 0f);
        }
    }

    private void FixedUpdate()
    {
        Walk();
    }

    private void Walk()
    {
        rigidbody2D.linearVelocity = new Vector2(moveInput.x * moveSpeed, rigidbody2D.linearVelocity.y);
    }
}