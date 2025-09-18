using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverPanel : MonoBehaviour
{
    [SerializeField] private Button _backButton;

    private void Start()
    {
        _backButton.onClick.AddListener(LoadGameScene);
    }

    private void LoadGameScene()
    {
        // Load the GameScene directly
        SceneManager.LoadScene("GameScene");
        Time.timeScale = 1f; // Reset timescale if the game was paused
    }
}
