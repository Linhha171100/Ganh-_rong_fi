using UnityEngine;

[RequireComponent(typeof(Collider))]
public class AreaZone : MonoBehaviour
{
	[Header("Area Settings")]
	public string areaName = "Khu Vực";
	[Tooltip("Chỉ hiển thị khi nhân vật đi vào vùng")]
	public bool onlyOnEnter = true;
	[Tooltip("Tự động đặt Layer = Ignore Raycast để không chặn chuột/raycast")] 
	public bool autoIgnoreRaycastLayer = true;

	[Header("Player Detection")]
	public string playerTag = "Player";

	void Reset()
	{
		// Ensure collider is trigger by default
		Collider col = GetComponent<Collider>();
		if (col != null) col.isTrigger = true;

		// Set layer to Ignore Raycast to avoid blocking mouse interactions in editor
		if (autoIgnoreRaycastLayer)
		{
			int ignoreLayer = LayerMask.NameToLayer("Ignore Raycast");
			if (ignoreLayer != -1) gameObject.layer = ignoreLayer;
		}
	}

	void Awake()
	{
		// Re-enforce settings at runtime
		var col = GetComponent<Collider>();
		if (col != null) col.isTrigger = true;
		if (autoIgnoreRaycastLayer)
		{
			int ignoreLayer = LayerMask.NameToLayer("Ignore Raycast");
			if (ignoreLayer != -1) gameObject.layer = ignoreLayer;
		}
	}

	void OnTriggerEnter(Collider other)
	{
		if (!other.CompareTag(playerTag)) return;
		SetAreaName();
	}

	void OnTriggerStay(Collider other)
	{
		if (onlyOnEnter) return;
		if (!other.CompareTag(playerTag)) return;
		SetAreaName();
	}

	private void SetAreaName()
	{
		if (CharacterManager.Instance != null)
		{
			CharacterManager.Instance.Environment = areaName;
		}
	}

	void OnDrawGizmos()
	{
		Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.15f);
		var col = GetComponent<Collider>();
		if (col is BoxCollider box)
		{
			var m = transform.localToWorldMatrix;
			Gizmos.matrix = m;
			Gizmos.DrawCube(box.center, box.size);
			Gizmos.color = new Color(0.2f, 0.8f, 1f, 0.6f);
			Gizmos.DrawWireCube(box.center, box.size);
		}
	}
}
