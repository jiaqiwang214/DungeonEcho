using UnityEngine;

public class MobileControlsUI : MonoBehaviour
{
    [Header("References")]

    [SerializeField]
    private GameObject mobileControls;

    [SerializeField]
    private PlayerHealth playerHealth;

    [Header("Testing")]

    [SerializeField]
    private bool showInEditor = true;

    private void Start()
    {
        RefreshControls();
    }

    private void Update()
    {
        RefreshControls();
    }

    private void RefreshControls()
    {
        if (mobileControls == null)
            return;

        bool supportedPlatform =
            Application.isMobilePlatform ||
            (Application.isEditor && showInEditor);

        bool playerAlive =
            playerHealth != null &&
            !playerHealth.IsDead;

        bool gameplayActive =
            Time.timeScale > 0f &&
            playerAlive;

        bool shouldShow =
            supportedPlatform &&
            gameplayActive;

        if (mobileControls.activeSelf != shouldShow)
        {
            mobileControls.SetActive(shouldShow);
        }
    }
}
