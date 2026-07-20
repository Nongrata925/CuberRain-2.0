using TMPro;
using UnityEngine;

public class StatisticUIUpdater<T> : MonoBehaviour where T : MonoBehaviour
{
    [SerializeField] private GenericSpawner<T> _spawner;
    [SerializeField] private TMP_Text _spawnedCountText;
    [SerializeField] private TMP_Text _createdCountText;
    [SerializeField] private TMP_Text _activeCountText;
    
    private int _spawnedTotal;
    private int _createdCount;
    private int _activeCount;

    private void OnEnable()
    {
        _spawner.Activated += OnActivated;
        _spawner.Created += OnCreated;
        _spawner.Spawned += OnSpawned;
        _spawner.Deactivated += OnDeactivated;
    }

    private void OnDisable()
    {
        _spawner.Activated -= OnActivated;
        _spawner.Created -= OnCreated;
        _spawner.Spawned -= OnSpawned;
        _spawner.Deactivated -= OnDeactivated;
    }
    
    private void UpdateUI()
    {
        _spawnedCountText.text = $"Spawned: {_spawnedTotal}";
        _createdCountText.text = $"Created: {_createdCount}";
        _activeCountText.text = $"Active: {_activeCount}";
    }

    private void OnActivated()
    {
        _activeCount++;
        UpdateUI();
    }

    private void OnCreated()
    {
        _createdCount++;
        UpdateUI();
    }

    private void OnDeactivated()
    {
        _activeCount--;
        UpdateUI();
    }

    private void OnSpawned()
    {
        _spawnedTotal++;
        UpdateUI();
    }
}
