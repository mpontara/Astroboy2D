using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class MenuButtonsManager : MonoBehaviour
{
    [Header("Animation")]
    public float duration = 0.2f;
    public float delay = 0.05f;
    public Ease ease = Ease.OutBack;

    public List<GameObject> buttons = new List<GameObject>();

    private void Awake()
    {
        HideAllButtons();
        ShowButtons();
    }

    private void HideAllButtons()
    {
        foreach (var b in buttons)
        {
           b.transform.localScale = Vector3.zero; 
           b.SetActive(false);
        }
    }

    public void ShowButtons()
    {
        if (buttons == null) return;

        for (int i = 0; i < buttons.Count; i++)
        {
            GameObject b = buttons[i];
            if (b == null) continue;

            b.SetActive(true);
            b.transform.DOKill();
            b.transform.localScale = Vector3.zero;
            b.transform.DOScale(1f, duration).SetDelay(i * delay).SetEase(ease);
        }
    }
}