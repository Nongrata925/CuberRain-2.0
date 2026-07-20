using UnityEngine;

public class Detonator : MonoBehaviour
{
    [SerializeField] private float _explosionRadius = 10f;
    [SerializeField] private float _explosionForce = 10f;
    [SerializeField] private float _explosionUpwardModifier = 1f;
    [SerializeField] private int _maxColliders = 50;

    private Collider[] _hitColliders;

    private void Awake()
    {
        _hitColliders = new Collider[_maxColliders];
    }

    public void Explode()
    {
        int hitCount = Physics.OverlapSphereNonAlloc(transform.position, _explosionRadius, _hitColliders);

        for (int i = 0; i < hitCount; i++)
        {
            Collider hit = _hitColliders[i];

            if (hit.TryGetComponent<Rigidbody>(out Rigidbody rigidbody))
            {
                rigidbody.AddExplosionForce(_explosionForce, transform.position, _explosionRadius,
                    _explosionUpwardModifier, ForceMode.Impulse);
            }
        }
    }
}