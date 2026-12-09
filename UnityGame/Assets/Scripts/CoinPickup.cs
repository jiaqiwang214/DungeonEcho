using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    [Header("Coin Settings")]

    [SerializeField]
    private int value = 1;

    private bool collected;

    private void OnTriggerEnter2D(
        Collider2D other
    )
    {
        if (collected)
            return;

        PlayerInventory inventory =
            other.GetComponentInParent<PlayerInventory>();

        if (inventory == null)
            return;

        collected = true;

        // Update player inventory.

        inventory.AddCoins(value);

        // Record current run statistics.

        RunStatsManager.Instance?.RecordCoins(
            value
        );

        // Save lifetime coin statistics.

        SaveManager.Instance?.RecordCoins(
            value
        );

        // Android SDK Analytics.

        SDKManager.Instance?.TrackCoinCollected(
            value
        );

        // Play coin pickup sound.

        AudioManager.Instance?.PlayCoin();

        Destroy(gameObject);
    }
}
