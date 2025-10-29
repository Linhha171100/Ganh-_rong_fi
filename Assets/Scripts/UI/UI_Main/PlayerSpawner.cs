using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public Transform spawnPoint;
    public GameObject playerBoyPrefab;
    public GameObject playerGirlPrefab;

    private void Start()
    {
        if (UI_ChoosenManager.Instance == null) return;

        GameObject player = null;

        switch (UI_ChoosenManager.Instance.SelectedPlayer)
        {
            case UI_ChoosenManager.PlayerType.Boy:
                player = Instantiate(playerBoyPrefab, spawnPoint.position, spawnPoint.rotation);
                break;

            case UI_ChoosenManager.PlayerType.Girl:
                player = Instantiate(playerGirlPrefab, spawnPoint.position, spawnPoint.rotation);
                break;
        }

        if (player != null)
        {
            // Gán tag "Player" cho chắc
            player.tag = "Player";

            // Tìm CameraController trên Main Camera
            CameraController cam = Camera.main.GetComponent<CameraController>();
            if (cam != null)
            {
                cam.SetTarget(player.transform);
            }
        }
    }
}
