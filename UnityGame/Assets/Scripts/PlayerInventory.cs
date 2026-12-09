using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    private int coins = 0;

    public int Coins => coins;

    public void AddCoins(int amount)
    {
        if (amount <= 0)
            return;

        coins += amount;

        Debug.Log("Coins: " + coins);
    }
}
