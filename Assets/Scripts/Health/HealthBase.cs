using UnityEngine;
using System;
using System.Collections.Generic;
using System.Collections;

public class HealthBase : MonoBehaviour
{
    public Action OnKill;  

    public int startLife = 10;
    public bool destroyOnKill = false;
    public float delayOnKill = 0f;
    public int _currentLife; 
    private bool _isDead = false;
    

    private FlashColor _flashColor;

    private void Awake()
    {
       Init();
       if(_flashColor == null)
       {
            _flashColor = GetComponentInChildren<FlashColor>();
       }
    }

    private void Init()
    {
        _isDead = false;
        _currentLife = startLife;
        Debug.Log(_currentLife);
    }

    public void Damage(int damage)
    {
        if(_isDead) return;

        _currentLife -= damage;
        Debug.Log(_currentLife);
        UIinGameManager.UpdateTextHeart(_currentLife.ToString());

        if(_currentLife <= 0)
        {
            Kill();
        }

        if(_flashColor != null)
        {
            _flashColor.Flash();
        }
    }

    public void Heal(int value)
    {
        if(_isDead) return;

        _currentLife += value;
        UIinGameManager.UpdateTextHeart(_currentLife.ToString());
        Debug.Log(_currentLife);
    }

    private void Kill()
    {
        _isDead = true;
        if(destroyOnKill)
        {
            Destroy(gameObject, delayOnKill);
        }

        OnKill?.Invoke();

    }

}
