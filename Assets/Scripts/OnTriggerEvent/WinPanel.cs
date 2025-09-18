using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class WinPanel : MonoBehaviour
{
    [SerializeField] private Button _nextLevelButton;

    private void Start()
    {
        // Add listener to button to load the next level
        _nextLevelButton.onClick.AddListener(LoadNextLevel);
    }

    private void LoadNextLevel()
    {

            SceneManager.LoadScene("GameScene");
            Time.timeScale = 1f; // Reset timescale if the game was paused
    }
}