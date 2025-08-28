using Fusion;
using UnityEngine;
using System.Collections.Generic;

public class GameLogic : NetworkBehaviour
{
    [SerializeField] private NetworkPrefabRef playerPrefab;
    
    [Networked, Capacity(12)] 
    private NetworkDictionary<PlayerRef, NetworkPlayer> Players => default;
    
    private Dictionary<PlayerRef, NetworkPlayer> _players = new Dictionary<PlayerRef, NetworkPlayer>();
    
    public override void Spawned()
    {
        base.Spawned();
        if (HasStateAuthority)
        {
            Debug.Log("GameLogic spawned with State Authority");
        }
    }
    
    public void HandlePlayerJoined(PlayerRef player)
    {
        if (HasStateAuthority)
        {
            Debug.Log($"Player {player} joined, spawning player prefab");
            
            // Spawn player at random position
            Vector3 spawnPos = GetRandomSpawnPosition();
            NetworkObject playerObject = Runner.Spawn(playerPrefab, spawnPos, Quaternion.identity, player);
            
            if (playerObject != null)
            {
                NetworkPlayer playerBehaviour = playerObject.GetComponent<NetworkPlayer>();
                if (playerBehaviour != null)
                {
                    _players[player] = playerBehaviour;
                    Debug.Log($"Player {player} spawned successfully at {spawnPos}");
                }
            }
        }
    }
    
    public void HandlePlayerLeft(PlayerRef player)
    {
        if (HasStateAuthority)
        {
            Debug.Log($"Player {player} left");
            
            if (_players.TryGetValue(player, out NetworkPlayer playerBehaviour))
            {
                if (playerBehaviour != null && playerBehaviour.Object != null)
                {
                    Runner.Despawn(playerBehaviour.Object);
                }
                _players.Remove(player);
            }
        }
    }
    
    private Vector3 GetRandomSpawnPosition()
    {
        // Simple random spawn position
        float x = Random.Range(-10f, 10f);
        float z = Random.Range(-10f, 10f);
        return new Vector3(x, 1f, z);
    }
}
