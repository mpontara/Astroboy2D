using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class FlashColor : MonoBehaviour
{
    public List<SpriteRenderer> spriteRenderers = new List<SpriteRenderer>();

    [ColorUsage(true, true)]
    public Color color = new Color(1.8f, 0.05f, 0.05f, 1f);

    [Min(0.01f)]
    public float duration = 0.25f;

    public Ease ease = Ease.OutQuad;

    private readonly Dictionary<SpriteRenderer, Color> _originalColors = new Dictionary<SpriteRenderer, Color>();
    private readonly List<Tween> _activeTweens = new List<Tween>();

    private void OnValidate()
    {
        spriteRenderers = new List<SpriteRenderer>(GetComponentsInChildren<SpriteRenderer>());
    }

    private void Awake()
    {
        foreach (var sr in spriteRenderers)
        {
            if (sr != null && !_originalColors.ContainsKey(sr))
            {
                _originalColors[sr] = sr.color;
            }
        }
    }

    public void Flash()
    {
        StopActiveFlashes();

        foreach (var sr in spriteRenderers)
        {
            if (sr == null) continue;

            Color baseColor = _originalColors.TryGetValue(sr, out var saved) ? saved : sr.color;
            sr.color = baseColor;

            Tween t = sr.DOColor(color, duration)
                .SetEase(ease)
                .SetLoops(2, LoopType.Yoyo)
                .OnComplete(() => sr.color = baseColor);

            _activeTweens.Add(t);
        }
    }

    private void StopActiveFlashes()
    {
        foreach (var t in _activeTweens)
        {
            if (t != null && t.IsActive())
            {
                t.Kill();
            }
        }
        _activeTweens.Clear();

        foreach (var sr in spriteRenderers)
        {
            if (sr != null && _originalColors.TryGetValue(sr, out var baseColor))
            {
                sr.color = baseColor;
            }
        }
    }

    private void OnDestroy()
    {
        StopActiveFlashes();
    }
}