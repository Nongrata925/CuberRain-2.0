using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(TransparencyChanger))]
[RequireComponent(typeof(Detonator))]
public class Bomb : MonoBehaviour
{
    private TransparencyChanger _transparencyChanger;
    private Detonator _detonator;
    
    private float _minLifeTime = 2f;
    private float _maxLifeTime = 5f;

    public event Action<Bomb> TimeExpired;
    
    private Coroutine _transparencyCoroutine;

    private void Awake()
    {
        _transparencyChanger = GetComponent<TransparencyChanger>();
        _detonator = GetComponent<Detonator>();
    }

    private void OnEnable()
    {
        ResetState();
        _transparencyCoroutine = StartCoroutine(ChangeAlpha());
    }

    private void OnDisable()
    {
        StopTransparencyCoroutine();
    }

    private void ResetState()
    {
        _transparencyChanger.SetValue(_transparencyChanger.MaxValue);
    }

    private IEnumerator ChangeAlpha()
    {
        float alphaRange = 1.0f;
        
        float duration = Random.Range(_minLifeTime, _maxLifeTime);

        while (_transparencyChanger.Value > _transparencyChanger.MinValue)
        {
            float newValue = Mathf.MoveTowards(_transparencyChanger.Value, _transparencyChanger.MinValue, alphaRange / duration * Time.deltaTime);
            
            _transparencyChanger.SetValue(newValue);
            yield return null;
        }

        _detonator.Explode();
        TimeExpired?.Invoke(this);
    }

    private void StopTransparencyCoroutine()
    {
        if (_transparencyCoroutine != null)
        {
            StopCoroutine(_transparencyCoroutine);
            _transparencyCoroutine = null;
        }
    }
}
