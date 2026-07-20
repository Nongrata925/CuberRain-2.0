using System.Collections;
using UnityEngine;

public class CubeSpawner : GenericSpawner<Cube>
{
    [SerializeField] private SpawnPoint[] _spawnPoints;
    [SerializeField] private BombSpawner _bombSpawner;

    private float _delay = 1f;

    private void Start()
    {
        StartCoroutine(SpawnCubes(_delay));
    }
    
    protected override void ActivateObject(Cube cube)
    {
        int randomIndex = Random.Range(0, _spawnPoints.Length);
        
        cube.transform.position = _spawnPoints[randomIndex].transform.position;
        cube.Bumped += ReleaseObject;
        cube.gameObject.SetActive(true);
    }

    protected override void DeactivateObject(Cube cube)
    {
        cube.Bumped -= ReleaseObject;
        _bombSpawner.SpawnBomb(cube.transform.position);
        cube.gameObject.SetActive(false);
    }
    
    private IEnumerator SpawnCubes(float delay)
    {
        var wait = new WaitForSeconds(delay);
        
        while (enabled)
        {
            SpawnObject();

            yield return wait;
        }
    }
}
