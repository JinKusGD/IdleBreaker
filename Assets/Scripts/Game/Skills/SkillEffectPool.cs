using System.Collections.Generic;
using UnityEngine;

public class SkillEffectPool
{
    private readonly string _name;
    private readonly Stack<SpriteRenderer> _idle = new Stack<SpriteRenderer>();

    private bool _isDisposed;

    public SkillEffectPool(string name)
    {
        _name = name;
    }

    public SpriteRenderer Get(Sprite sprite, Vector2 position, float angle, float scale, int sortingOrder)
    {
        if (sprite == null || _isDisposed) { return null; }

        SpriteRenderer effect = PopIdle();

        if (effect == null)
        {
            effect = CreateEffect();
        }

        effect.sprite = sprite;
        effect.sortingOrder = sortingOrder;
        effect.color = Color.white;

        Transform effectTransform = effect.transform;
        effectTransform.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, angle));
        effectTransform.localScale = Vector3.one * scale;

        effect.gameObject.SetActive(true);

        return effect;
    }

    public void Release(SpriteRenderer effect)
    {
        if (effect == null) { return; }

        if (_isDisposed)
        {
            Object.Destroy(effect.gameObject);
            return;
        }

        effect.gameObject.SetActive(false);
        _idle.Push(effect);
    }

    public void Dispose()
    {
        _isDisposed = true;

        while (_idle.Count > 0)
        {
            SpriteRenderer effect = _idle.Pop();

            if (effect != null)
            {
                Object.Destroy(effect.gameObject);
            }
        }
    }

    private SpriteRenderer CreateEffect()
    {
        GameObject effect = new GameObject(_name);
        return effect.AddComponent<SpriteRenderer>();
    }

    private SpriteRenderer PopIdle()
    {
        while (_idle.Count > 0)
        {
            SpriteRenderer effect = _idle.Pop();

            if (effect != null) { return effect; }
        }

        return null;
    }
}
