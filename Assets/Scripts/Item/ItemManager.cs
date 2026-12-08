using TMPro;
using UnityEngine;
using Pontara.Core.Singleton;

public class ItemManager : Singleton<ItemManager>
{
    [Header("HUD")]
    [SerializeField] private TMP_Text coinsText;
    [SerializeField] private string prefix = "";
    public int coins; 

    private void Start()
    {
        Reset();
    }

    private void Reset()
    {
        coins = 0;
        UpdateHUD();
    }

    public void AddCoins(int amount = 1)
    {
        coins += amount;
        UpdateHUD();
    }

    private void UpdateHUD()
    {
        if (coinsText != null)
        {
            coinsText.text = $"{prefix}{coins}";
        }
    }
}
