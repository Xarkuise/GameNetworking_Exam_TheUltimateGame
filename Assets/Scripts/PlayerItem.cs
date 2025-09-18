using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using Photon.Realtime;

public class PlayerItem : MonoBehaviourPunCallbacks
{
    [Header("UI")]
    public Text playerName;
    public Image playerAvatar;

    [Header("Visuals")]
    public Color highlightColor = Color.white;

    private Image backgroundImage;
    private Player player;

    private void Awake()
    {
        backgroundImage = GetComponent<Image>();
    }

    public void SetPlayerInfo(Player _player)
    {
        player = _player;

        if (playerName)
            playerName.text = _player.NickName;

        // Avatar sprite is just whatever you assign in the prefab/Inspector
        // Nothing to change dynamically anymore
    }

    public void ApplyLocalChanges()
    {
        if (backgroundImage)
            backgroundImage.color = highlightColor;
    }

    /* ---------------- Photon Callbacks ---------------- */

    public override void OnPlayerPropertiesUpdate(Player targetPlayer, ExitGames.Client.Photon.Hashtable changedProps)
    {
        // Not needed anymore since we don’t change avatars dynamically
    }
}
