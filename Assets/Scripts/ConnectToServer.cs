using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Photon.Pun;

public class ConnectToServer : MonoBehaviourPunCallbacks
{
    [Header("UI")]
    public InputField usernameInput;   // legacy InputField
    public Text buttonText;            // legacy Text on the Connect button

    [Header("Scenes")]
    public string lobbySceneName = "Lobby";

    public void OnClickConnect()
    {
        // Use typed name, otherwise make a Guest#### name
        string name = (usernameInput.text ?? "").Trim();
        if (string.IsNullOrEmpty(name))
            name = "Guest" + Random.Range(1000, 9999);

        PhotonNetwork.NickName = name;
        PlayerPrefs.SetString("player_name", name);   // cache as fallback

        if (buttonText) buttonText.text = "Connecting...";
        PhotonNetwork.AutomaticallySyncScene = true;
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        SceneManager.LoadScene(lobbySceneName);
    }
}
