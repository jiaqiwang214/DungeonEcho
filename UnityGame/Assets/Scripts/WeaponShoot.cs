using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

[DefaultExecutionOrder(100)]
public class WeaponShoot : MonoBehaviour
{
    [Header("Weapon References")]

    [SerializeField]
    private GameObject bulletPrefab;

    [SerializeField]
    private Transform firePoint;

    [Header("Weapon Settings")]

    [SerializeField]
    private float fireRate = 5f;

    [SerializeField]
    private float damage = 25f;

    [Header("Mobile Controls")]

    [SerializeField]
    private VirtualJoystick aimJoystick;

    [SerializeField]
    private VirtualJoystick moveJoystick;

    [SerializeField]
    [Range(0.15f, 1f)]
    private float shootThreshold = 0.2f;

    private float nextFireTime;

    private bool mouseBlockedUntilRelease;

    private void LateUpdate()
    {
        if (Time.timeScale == 0f)
        {
            mouseBlockedUntilRelease = true;
            return;
        }

        bool joystickShooting = false;

        if (aimJoystick != null &&
            aimJoystick.isActiveAndEnabled &&
            aimJoystick.IsHeld)
        {
            joystickShooting =
                aimJoystick.Direction.magnitude
                >= shootThreshold;
        }

        bool mouseShooting = false;

        if (!Application.isMobilePlatform &&
            Mouse.current != null)
        {
            bool mousePressed =
                Mouse.current.leftButton.isPressed;

            bool moveHeld =
                moveJoystick != null &&
                moveJoystick.isActiveAndEnabled &&
                moveJoystick.IsHeld;

            bool aimHeld =
                aimJoystick != null &&
                aimJoystick.isActiveAndEnabled &&
                aimJoystick.IsHeld;

            bool pointerOverUI =
                EventSystem.current != null &&
                EventSystem.current
                .IsPointerOverGameObject(
                    Mouse.current.deviceId
                );

            if (!mousePressed)
            {
                mouseBlockedUntilRelease = false;
            }
            else if (pointerOverUI ||
                     moveHeld ||
                     aimHeld)
            {
                mouseBlockedUntilRelease = true;
            }

            mouseShooting =
                mousePressed &&
                !mouseBlockedUntilRelease &&
                !pointerOverUI &&
                !moveHeld &&
                !aimHeld;
        }

        bool shouldShoot =
            joystickShooting || mouseShooting;

        if (!shouldShoot)
            return;

        if (Time.time >= nextFireTime)
        {
            Shoot();

            nextFireTime =
                Time.time + 1f /
                Mathf.Max(0.1f, fireRate);
        }
    }

    private void Shoot()
    {
        if (bulletPrefab == null ||
            firePoint == null)
            return;

        GameObject bullet = Instantiate(
            bulletPrefab,
            firePoint.position,
            firePoint.rotation
        );

        Bullet bulletScript =
            bullet.GetComponent<Bullet>();

        if (bulletScript != null)
        {
            bulletScript.SetDamage(
                Mathf.RoundToInt(damage)
            );
        }

        AudioManager.Instance?.PlayShoot();
    }

    public void UpgradeFireRate()
    {
        fireRate *= 1.2f;

        Debug.Log(
            "Fire rate upgraded: " + fireRate
        );
    }

    public void UpgradeDamage()
    {
        damage *= 1.25f;

        Debug.Log(
            "Damage upgraded: " + damage
        );
    }
}
