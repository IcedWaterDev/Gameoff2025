using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int Energy { get; private set; } = 0;
    public bool isGameOver = false;

    public event Action OnEnergyUpdated;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // persists between scenes
    }

    private void Start()
    {
        // Initialize game state
        isGameOver = false;
        Energy = 0;
    }

    public void SetEnergy(int amount)
    {
        Energy = amount;
        OnEnergyUpdated?.Invoke();
    }

    public void UpdateEnergy(int amount)
    {
        Energy += amount;
        OnEnergyUpdated?.Invoke();
    }

    public void GameOver()
    {
        isGameOver = true;
        // Optionally load a GameOver scene or show a UI panel
    }

    public void RestartGame()
    {
        // Reset state and reload the current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        isGameOver = false;
        Energy = 0;
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
