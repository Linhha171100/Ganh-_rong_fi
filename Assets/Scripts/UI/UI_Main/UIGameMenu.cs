using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Starter
{
	/// <summary>
	/// Shows in-game menu and handles cursor locking.
	/// Note: Network functionality has been removed. This is now a simple UI menu.
	/// </summary>
	public class UIGameMenu : MonoBehaviour
	{
		[Header("UI Setup")]
		public CanvasGroup PanelGroup;
		public TMP_InputField RoomText;
		public TMP_InputField NicknameText;
		public TextMeshProUGUI StatusText;
		public GameObject StartGroup;
		public GameObject DisconnectGroup;

		private void OnEnable()
		{
			Application.targetFrameRate = 60;

			var nickname = PlayerPrefs.GetString("PlayerName");
			if (string.IsNullOrEmpty(nickname))
			{
				nickname = "Player" + Random.Range(10000, 100000);
			}

			if (NicknameText != null)
			{
				NicknameText.text = nickname;
			}

			if (StatusText != null)
			{
				StatusText.text = string.Empty;
			}
		}

		private void Update()
		{
			if (PanelGroup == null)
			{
				Debug.LogWarning("PanelGroup chưa được gán trong Inspector!");
				return;
			}

			// Enter/Esc key is used for locking/unlocking cursor in game view.
			if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape))
			{
				TogglePanelVisibility();
			}

			if (PanelGroup.gameObject.activeSelf)
			{
				if (StartGroup != null)
					StartGroup.SetActive(true);
				if (DisconnectGroup != null)
					DisconnectGroup.SetActive(false);
				if (RoomText != null)
					RoomText.interactable = true;
				if (NicknameText != null)
					NicknameText.interactable = true;

				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
			}
			else
			{
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
			}
		}

		public void TogglePanelVisibility()
		{
			if (PanelGroup == null) return;
			PanelGroup.gameObject.SetActive(!PanelGroup.gameObject.activeSelf);
		}

		public void BackToMenu()
		{
			SceneManager.LoadScene(0);
		}
	}
}
