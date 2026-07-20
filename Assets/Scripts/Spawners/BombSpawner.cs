using UnityEngine;

public class BombSpawner : GenericSpawner<Bomb>
{
    private Vector3 _spawnPosition;
    
    public void SpawnBomb(Vector3 position)
    {
        _spawnPosition = position;
        SpawnObject();
    }
    
     protected override void ActivateObject(Bomb spawnObject)
    {
        spawnObject.transform.position = _spawnPosition;
        spawnObject.TimeExpired += ReleaseObject;
        spawnObject.gameObject.SetActive(true);
    }

    protected override void DeactivateObject(Bomb obj)
    {
        obj.TimeExpired -= ReleaseObject;
        obj.gameObject.SetActive(false);
    }
}
