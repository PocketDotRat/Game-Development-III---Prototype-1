using UnityEngine;
using UnityEngine.SceneManagement;

public class WinLoseHandler : GenericSingleton<WinLoseHandler>
{
    [SerializeField] private GameObject winScreen;
    [SerializeField] private GameObject loseScreen;

    public void WinGame()
    {
        if (loseScreen.activeSelf) return;

        winScreen.SetActive(true);
    }

    public void LoseGame()
    {
        if (winScreen.activeSelf) return;

        loseScreen.SetActive(true);
    }

    public void RestartLevel()
    {
        if (!winScreen.activeSelf && !loseScreen.activeSelf) return;

        SceneManager.LoadScene("Prototype 1");
    }
}
