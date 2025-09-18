using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CreateRoomView : View
{
    [SerializeField] private Button _createButton;

    public override void Initialize()
    {
        _createButton.onClick.AddListener(() => SceneManager.LoadScene("CreateRoom"));

    }
}
