using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class TransparencyChanger : MonoBehaviour
{
    private Renderer _renderer;

    public float Value => _renderer.material.color.a;
    public float MaxValue { get; } = 1;
    public float MinValue { get; } = 0;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
    }

    public void SetValue(float value)
    {
        Color color = _renderer.material.color;
        
        color.a = value;
        
        _renderer.material.color = color;
    }
}
