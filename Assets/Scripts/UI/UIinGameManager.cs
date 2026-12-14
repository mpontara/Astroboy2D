using TMPro;
using UnityEngine;
using Pontara.Core.Singleton;

public class UIinGameManager : Singleton<UIinGameManager>
{
    public TextMeshProUGUI uiTextCoins;
    
    public static void UpdateTextCoins(string s)
    {
      Instance.uiTextCoins.text = s;
    }
}
