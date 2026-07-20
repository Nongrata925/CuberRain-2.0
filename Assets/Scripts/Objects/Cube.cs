using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(ColorChanger))]
public class Cube : MonoBehaviour
{
    private Rigidbody _rigidbody;
    private Renderer _renderer;
    private ColorChanger _colorChanger;

    private int _minDelay = 2;
    private int _maxDelay = 5;
    private int _delay;

    private bool _isBumped;

    public event Action<Cube> Bumped;
    
    private void Awake()
    {
        _colorChanger = GetComponent<ColorChanger>();
        _rigidbody = GetComponent<Rigidbody>();
        _renderer = GetComponent<Renderer>();
    }

    private void OnEnable()
    {
        ResetState();
    }

    private void ResetState()
    {
        _rigidbody.transform.rotation = Quaternion.identity;
        _rigidbody.velocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
        _renderer.material.color = _colorChanger.ResetColor();
        _isBumped = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_isBumped == false && collision.gameObject.TryGetComponent<Platform>(out _))
        {
            _isBumped = true;

            _delay = UnityEngine.Random.Range(_minDelay, _maxDelay + 1);
            
            _renderer.material.color = _colorChanger.SetRandomColor();

            StartCoroutine(ReleaseAfterDelay(_delay));
        }
    }

    private IEnumerator ReleaseAfterDelay(int delay)
    {
        yield return new WaitForSeconds(delay);

        Bumped?.Invoke(this);
    }
}