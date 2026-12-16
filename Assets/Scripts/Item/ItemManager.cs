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
    public SOInt heart;

    private void Start()
    {
        Reset();
    }

    private void Reset()
    {
        coins.value = 0;
        //heart.value = 10;
        UpdateHUD("coin");
        UpdateHUD("heart");
    }

    public void AddCoins(int amount = 1)
    {
        coins.value += amount;
        UpdateHUD();
    }

    public void AddHeart(int amount = 10)
    {
        //heart.value += amount;
        UpdateHUD("heart");
    }

    private void UpdateHUD(string param = "coin")
    {

        if(param == "coin")
        {
            UIinGameManager.UpdateTextCoins(coins.value.ToString());
        }
        else
        {
            UIinGameManager.UpdateTextHeart(heart.value.ToString());
        }
        

        //uiTextCoins.text = coins.ToString(); 

        //if (coinsText != null)
        //{
        //    coinsText.text = $"{prefix}{coins}";
        //}
    }
}
