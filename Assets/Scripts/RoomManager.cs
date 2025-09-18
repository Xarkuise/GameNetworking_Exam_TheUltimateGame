using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class RoomManager : MonoBehaviourPunCallbacks
{
    [Header("UI References")]
    public Text roomNameText;
    public Transform playerItemParent;          // Content
    public PlayerItem playerItemPrefab;
    public GameObject playButton;
    public Button leaveRoomButton;

    [Header("Layout Controls (assign in Inspector)")]
    public LayoutGroup contentLayout;           // HorizontalLayoutGroup OR VerticalLayoutGroup on Content
    public LayoutElement contentLayoutElement;  // LayoutElement on Content
    public RectTransform scrollViewport;        // Viewport RectTransform

    private readonly List<PlayerItem> playerItemList = new List<PlayerItem>();
    private bool _leaving;

    private void Start()
    {
        if (leaveRoomButton) leaveRoomButton.onClick.AddListener(OnClickLeaveRoom);

        if (PhotonNetwork.InRoom && roomNameText != null)
            roomNameText.text = "Room Name: " + PhotonNetwork.CurrentRoom.Name;

        if (playButton)
        {
            playButton.SetActive(false);
            playButton.GetComponent<Button>().onClick.AddListener(OnClickPlayButton);
        }

        if (PhotonNetwork.InRoom)
            UpdatePlayerList();
    }

    private void Update()
    {
        if (playButton)
            playButton.SetActive(PhotonNetwork.IsMasterClient && PhotonNetwork.CurrentRoom.PlayerCount >= 1);
    }

    /* ---------------- Player List ---------------- */

    private void UpdatePlayerList()
    {
        // Clear old
        foreach (var item in playerItemList)
            if (item) Destroy(item.gameObject);
        playerItemList.Clear();

        if (PhotonNetwork.CurrentRoom == null || playerItemPrefab == null || playerItemParent == null)
            return;

        foreach (var kvp in PhotonNetwork.CurrentRoom.Players)
        {
            Player p = kvp.Value;
            var newItem = Instantiate(playerItemPrefab, playerItemParent);
            // optional: ensure sane UI transforms
            var rt = newItem.GetComponent<RectTransform>();
            if (rt) { rt.localScale = Vector3.one; rt.anchoredPosition3D = Vector3.zero; }

            newItem.SetPlayerInfo(p);
            if (p == PhotonNetwork.LocalPlayer) newItem.ApplyLocalChanges();

            playerItemList.Add(newItem);
        }

        AdjustContentAlignment(playerItemList.Count);
    }

    private void AdjustContentAlignment(int count)
    {
        if (contentLayout == null || contentLayoutElement == null || scrollViewport == null) return;

        // If only one item, put it in the corner (UpperLeft).
        // If 2 or more, center them.
        var horizontal = contentLayout as HorizontalLayoutGroup;
        var vertical = contentLayout as VerticalLayoutGroup;

        if (count <= 1)
        {
            if (horizontal) horizontal.childAlignment = TextAnchor.UpperLeft;
            if (vertical) vertical.childAlignment = TextAnchor.UpperLeft;

            // Make content at least viewport width so centering logic doesn't interfere
            contentLayoutElement.minWidth = 0f; // let content shrink to item width (stays at top-left)
        }
        else
        {
            if (horizontal) horizontal.childAlignment = TextAnchor.MiddleCenter;
            if (vertical) vertical.childAlignment = TextAnchor.MiddleCenter;

            // Ensure content is at least as wide as the viewport so childAlignment can actually center
            contentLayoutElement.minWidth = scrollViewport.rect.width;
        }

        // Force a layout rebuild so changes apply immediately
        LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)playerItemParent);
    }

    public override void OnJoinedRoom()
    {
        if (roomNameText) roomNameText.text = "Room Name: " + PhotonNetwork.CurrentRoom.Name;
        UpdatePlayerList();
    }

    public override void OnPlayerEnteredRoom(Player newPlayer) => UpdatePlayerList();
    public override void OnPlayerLeftRoom(Player otherPlayer) => UpdatePlayerList();

    /* ---------------- Leave Room ---------------- */

    public void OnClickLeaveRoom()
    {
        if (_leaving) return;
        _leaving = true;

        if (leaveRoomButton) leaveRoomButton.interactable = false;
        if (playButton) playButton.SetActive(false);

        if (PhotonNetwork.InRoom && PhotonNetwork.IsConnectedAndReady)
            PhotonNetwork.LeaveRoom();
        else
            SceneManager.LoadScene("Lobby");
    }

    public override void OnLeftRoom() => SceneManager.LoadScene("Lobby");
    public override void OnDisconnected(DisconnectCause cause) => SceneManager.LoadScene("Lobby");

    /* ---------------- Play Game ---------------- */

    public void OnClickPlayButton()
    {
        if (!PhotonNetwork.IsMasterClient) return;

        PhotonNetwork.CurrentRoom.IsOpen = false;
        PhotonNetwork.CurrentRoom.IsVisible = false;
        PhotonNetwork.LoadLevel("GameScene");
    }
}
