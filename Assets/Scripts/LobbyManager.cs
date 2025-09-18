using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Photon.Pun;
using Photon.Realtime;

public class LobbyManager : MonoBehaviourPunCallbacks
{
    [Header("Inputs")]
    [SerializeField] private TMP_InputField input_Create;
    [SerializeField] private TMP_InputField input_Join;

    [Header("Room List UI")]
    [SerializeField] private GameObject roomItemPrefab;
    [SerializeField] private Transform roomListContent;

    [Header("Player Info UI")]
    [SerializeField] private Text playerNameText;   // legacy Text

    [Header("Settings")]
    [SerializeField] private string gameSceneName = "GameScene";

    private readonly List<GameObject> _spawnedRoomItems = new List<GameObject>();

    private void Start()
    {
        // Resolve nickname (Photon -> PlayerPrefs -> new Guest####)
        string nick = PhotonNetwork.NickName;
        if (string.IsNullOrEmpty(nick))
            nick = PlayerPrefs.GetString("player_name", "Guest" + Random.Range(1000, 9999));

        PhotonNetwork.NickName = nick;       // ensure Photon has it
        if (playerNameText) playerNameText.text = nick;

        if (PhotonNetwork.IsConnectedAndReady)
            PhotonNetwork.JoinLobby();
    }

    public override void OnConnectedToMaster()
    {
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedRoom()
    {
        PhotonNetwork.LoadLevel(gameSceneName);
    }

    public void CreateRoom()
    {
        string name = string.IsNullOrWhiteSpace(input_Create.text) ? null : input_Create.text;
        if (string.IsNullOrEmpty(name)) return;

        PhotonNetwork.CreateRoom(
            name,
            new RoomOptions { MaxPlayers = 4, IsVisible = true, IsOpen = true , BroadcastPropsChangeToAll = true },
            TypedLobby.Default,
            null
        );
    }

    public void JoinRoom()
    {
        string name = string.IsNullOrWhiteSpace(input_Join.text) ? null : input_Join.text;
        if (string.IsNullOrEmpty(name)) return;

        PhotonNetwork.JoinRoom(name);
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        for (int i = 0; i < _spawnedRoomItems.Count; i++)
            if (_spawnedRoomItems[i]) Destroy(_spawnedRoomItems[i]);
        _spawnedRoomItems.Clear();

        for (int i = 0; i < roomList.Count; i++)
        {
            var info = roomList[i];
            if (!info.IsOpen || !info.IsVisible || info.RemovedFromList) continue;

            GameObject item = Instantiate(roomItemPrefab, roomListContent);
            _spawnedRoomItems.Add(item);

            TMP_Text tmp = item.GetComponentInChildren<TMP_Text>(true);
            Text txt = tmp ? null : item.GetComponentInChildren<Text>(true);
            if (tmp) tmp.text = info.Name; else if (txt) txt.text = info.Name;

            Button btn = item.GetComponentInChildren<Button>(true);
            if (btn != null)
            {
                string roomName = info.Name;
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => PhotonNetwork.JoinRoom(roomName));
            }
        }
    }
}
