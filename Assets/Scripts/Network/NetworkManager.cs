using Fusion;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameNetwork
{
    public class NetworkManager : NetworkBehaviour
    {
        [SerializeField] private NetworkRunner runnerPrefab;

        public NetworkRunner runner { get; private set; }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        async void Start()
        {
            runner = Instantiate(runnerPrefab);
            await runner.StartGame(new StartGameArgs
            {
                GameMode = GameMode.Host,
                SessionName = "ROOM 1",
            });
        }
    }
}