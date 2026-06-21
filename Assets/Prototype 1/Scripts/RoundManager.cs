using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RoundManager : GenericSingleton<RoundManager>
{
    [SerializeField] private List<Round> roundList = new List<Round>();
    [SerializeField] private SpawnManager spawnManager;
    [SerializeField] private TextMeshProUGUI remainingLabel;
    [SerializeField] private TextMeshProUGUI roundLabel;

    private Round currentRound;
    private float timePassed;
    private int roundIndex = 0;
    private int animalCounter;
    private int animalsSpawned;

    private bool startSpawning;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartRound();
    }

    private void Update()
    {
        // Starts spawning animals every equal to the spawn timer in the current round
        if (startSpawning == true)
        {
            timePassed += Time.deltaTime;

            if (timePassed > currentRound.spawnTimer)
            {
                animalsSpawned++;
                spawnManager.SpawnAnimal(currentRound.GetRandomAnimal());

                timePassed = 0;

                // Once enough animals are spawned, it stops
                if (animalsSpawned == currentRound.animalNumber) startSpawning = false;
            }
        }
    }

    public void DecreaseCounter()
    {
        // If enough animals are destroyed, move on to next round
        animalCounter--;
        remainingLabel.text = $"Remaining: {animalCounter}";

        if (animalCounter == 0)
        {
            EndRound();
        }
    }

    private void StartRound()
    {
        // Starts the round and gets information needed from the current round
        animalCounter = roundList[roundIndex].animalNumber;
        remainingLabel.text = $"Remaining: {animalCounter}";
        roundLabel.text = $"Round: {roundIndex+1}";

        currentRound = roundList[roundIndex];
        animalsSpawned = 0;
        startSpawning = true;
    }

    // Ends the round and moves onto the next one
    // If there are no more rounds then the player wins the game
    private void EndRound()
    {
        roundIndex++;
        roundLabel.text = $"Round: {roundIndex + 1}";

        if (roundIndex == roundList.Count) WinLoseHandler.Instance.WinGame();
        else StartRound();
    }
}
