using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private float spawnRange;
    [SerializeField] private float spawnTime;

    public void SpawnAnimal(GameObject _animal )
    {
        Vector3 _spawnPos = new Vector3(Random.Range(-spawnRange, spawnRange), transform.position.y, transform.position.z);
        Instantiate(_animal, _spawnPos, _animal.transform.rotation);
    }
}
