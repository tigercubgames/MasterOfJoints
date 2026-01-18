using System.Collections;
using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private Ball _ballPrefab;
    [SerializeField] private float _delay = 0.5f;
    
    private Coroutine _spawnCoroutine;

    public void Spawn()
    {
        if (_spawnCoroutine != null)
        {
            StopCoroutine(_spawnCoroutine);
        }

        _spawnCoroutine = StartCoroutine(SpawnWithDelay());
    }

    private IEnumerator SpawnWithDelay()
    {
        var wait = new WaitForSeconds(_delay);

        yield return wait;
        Instantiate(_ballPrefab, _spawnPoint.position, _spawnPoint.rotation);
    }
}
