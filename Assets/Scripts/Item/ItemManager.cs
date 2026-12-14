using TMPro;
using UnityEngine;
using Pontara.Core.Singleton;

public class ItemManager : Singleton<ItemManager>
{
    [Header("HUD")]
    //[SerializeField] private TMP_Text coinsText;
    //[SerializeField] private string prefix = "";
    public TextMeshProUGUI uiTextCoins;
    public SOInt coins; 

    private void Start()
    {
        Reset();
    }

    private void Reset()
    {
        coins.value = 0;
        UpdateHUD();
    }

    public void AddCoins(int amount = 1)
    {
        coins.value += amount;
        UpdateHUD();
    }

    private void UpdateHUD()
    {

        
        //UIinGameManager.UpdateTextCoins(coins.value.ToString());

        //uiTextCoins.text = coins.ToString(); 

        //if (coinsText != null)
        //{
        //    coinsText.text = $"{prefix}{coins}";
        //}
    }
}
