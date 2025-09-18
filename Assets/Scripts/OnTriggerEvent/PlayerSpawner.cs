using UnityEngine;
using Photon.Pun;

/// <summary>
/// Spawns a networked player using a prefab reference.
/// No Resources folder needed.
/// </summary>
public class PlayerSpawner : MonoBehaviour, IPunPrefabPool
{
    [Header("Assign your player prefab here (must have PhotonView)")]
    public GameObject playerPrefab;

    [Header("Optional: spawn points to choose from")]
    public Transform[] spawnPoints;

    [Tooltip("Key used by PhotonNetwork.Instantiate. Keep default unless you want multiple prefab types.")]
    [SerializeField] private string prefabKey = "Player";

    private void Awake()
    {
        if (playerPrefab == null)
        {
            Debug.LogError("[PlayerSpawner] playerPrefab is not assigned in the Inspector!");
            return;
        }

        // Register this as Photon’s prefab pool
        PhotonNetwork.PrefabPool = this;
    }

    private void Start()
    {
        if (!PhotonNetwork.InRoom)
        {
            Debug.LogError("[PlayerSpawner] Not in a Photon room. Join/Create a room before loading this scene.");
            return;
        }

        Vector3 pos = Vector3.zero;
        Quaternion rot = Quaternion.identity;

        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            int i = Random.Range(0, spawnPoints.Length);
            pos = spawnPoints[i].position;
            rot = spawnPoints[i].rotation;
        }

        PhotonNetwork.Instantiate(prefabKey, pos, rot);
    }

    // -------- IPunPrefabPool implementation --------
    public GameObject Instantiate(string prefabId, Vector3 position, Quaternion rotation)
    {
        if (prefabId != prefabKey || playerPrefab == null)
        {
            Debug.LogError($"[PlayerSpawner] No prefab mapped for key \"{prefabId}\".");
            return null;
        }

        // Photon requires prefabs to be spawned inactive
        GameObject obj = Object.Instantiate(playerPrefab, position, rotation);
        obj.SetActive(false);
        return obj;
    }

    public void Destroy(GameObject gameObject)
    {
        Object.Destroy(gameObject);
    }
}
