using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Round
{
    // Serializable class for Round Manager
    // Makes it easier to implement new rounds when needed
    public List<GameObject> animalPrefabs = new List<GameObject>();
    public float spawnTimer;
    public int animalNumber;

    // Gets a random animal from the Prefabs List
    // Allows you to change what animals can/can't show up in a round
    // However there is only one animal
    public GameObject GetRandomAnimal()
    {
        int _aIndex = UnityEngine.Random.Range(0, animalPrefabs.Count);
        return animalPrefabs[_aIndex];
    }
}
