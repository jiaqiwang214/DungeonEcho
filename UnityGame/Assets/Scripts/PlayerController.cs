using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]

    [SerializeField]
    private float moveSpeed = 5f;

    [Header("Mobile Controls")]

    [SerializeField]
    private VirtualJoystick moveJoystick;

    private Rigidbody2D rb;

    private Vector2 moveInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (Time.timeScale == 0f)
        {
            moveInput = Vector2.zero;

            rb.linearVelocity = Vector2.zero;

            return;
        }

        Vector2 keyboardInput = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed ||
                Keyboard.current.upArrowKey.isPressed)
            {
                keyboardInput.y += 1f;
            }

            if (Keyboard.current.sKey.isPressed ||
                Keyboard.current.downArrowKey.isPressed)
            {
                keyboardInput.y -= 1f;
            }

            if (Keyboard.current.aKey.isPressed ||
                Keyboard.current.leftArrowKey.isPressed)
            {
                keyboardInput.x -= 1f;
            }

            if (Keyboard.current.dKey.isPressed ||
                Keyboard.current.rightArrowKey.isPressed)
            {
                keyboardInput.x += 1f;
            }
        }

        Vector2 joystickInput = Vector2.zero;

        if (moveJoystick != null &&
            moveJoystick.isActiveAndEnabled)
        {
            joystickInput =
                moveJoystick.Direction;
        }

        if (joystickInput.sqrMagnitude > 0f)
        {
            moveInput = joystickInput;
        }
        else
        {
            moveInput = keyboardInput.normalized;
        }
    }

    private void FixedUpdate()
    {
        if (Time.timeScale == 0f)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        rb.linearVelocity =
            moveInput * moveSpeed;
    }

    public void UpgradeMoveSpeed()
    {
        moveSpeed *= 1.15f;

        Debug.Log(
            "Move speed upgraded: " + moveSpeed
        );
    }
}
