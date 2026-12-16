using TMPro;
using UnityEngine;
using Pontara.Core.Singleton;

public class UIinGameManager : Singleton<UIinGameManager>
{
    public TextMeshProUGUI uiTextCoins;
    public TextMeshProUGUI uiTextHeart;
    
    
    public static void UpdateTextCoins(string s)
    {
      Instance.uiTextCoins.text = s;
    }

    public static void UpdateTextHeart(string s)
    {
      Instance.uiTextHeart.text = s;
    }


}
