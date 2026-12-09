using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class WeaponAim : MonoBehaviour
{
    [Header("References")]

    [SerializeField]
    private Transform player;

    [SerializeField]
    private VirtualJoystick aimJoystick;

    [SerializeField]
    private VirtualJoystick moveJoystick;

    [Header("Aim Settings")]

    [SerializeField]
    private float weaponOffset = 0.25f;

    private Camera mainCamera;

    private Vector2 lastAimDirection =
        Vector2.right;

    public Vector2 AimDirection =>
        lastAimDirection;

    private void Awake()
    {
        mainCamera = Camera.main;

        if (player == null)
        {
            player = transform.parent;
        }
    }

    private void LateUpdate()
    {
        if (Time.timeScale == 0f)
            return;

        if (player == null)
            return;

        Vector2 direction = lastAimDirection;

        bool aimHeld =
            aimJoystick != null &&
            aimJoystick.isActiveAndEnabled &&
            aimJoystick.IsHeld;

        bool moveHeld =
            moveJoystick != null &&
            moveJoystick.isActiveAndEnabled &&
            moveJoystick.IsHeld;

        if (aimHeld)
        {
            Vector2 joystickDirection =
                aimJoystick.Direction;

            if (joystickDirection.sqrMagnitude > 0f)
            {
                direction =
                    joystickDirection.normalized;
            }
        }
        else if (!Application.isMobilePlatform &&
                 !moveHeld &&
                 Mouse.current != null &&
                 mainCamera != null)
        {
            bool pointerOverUI =
                EventSystem.current != null &&
                EventSystem.current
                .IsPointerOverGameObject(
                    Mouse.current.deviceId
                );

            if (!pointerOverUI)
            {
                Vector2 mousePosition =
                    Mouse.current.position.ReadValue();

                Vector3 mouseWorldPosition =
                    mainCamera.ScreenToWorldPoint(
                        new Vector3(
                            mousePosition.x,
                            mousePosition.y,
                            -mainCamera.transform.position.z
                        )
                    );

                Vector2 mouseDirection =
                    mouseWorldPosition -
                    player.position;

                if (mouseDirection.sqrMagnitude > 0.001f)
                {
                    direction =
                        mouseDirection.normalized;
                }
            }
        }

        lastAimDirection = direction;

        transform.position =
            player.position +
            (Vector3)(direction * weaponOffset);

        float angle = Mathf.Atan2(
            direction.y,
            direction.x
        ) * Mathf.Rad2Deg;

        transform.rotation =
            Quaternion.Euler(0f, 0f, angle);
    }
}
