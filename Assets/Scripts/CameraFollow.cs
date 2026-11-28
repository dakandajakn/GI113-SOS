using UnityEngine;

public class CameraFollow : MonoBehaviour
{
	[Header("Target")]
	[SerializeField] Transform target; 
	[Header("Mario Camera Settings")]
	[SerializeField] Vector3 offset = new Vector3(2f, 1f, -10f); 
	[SerializeField] float smoothSpeed = 5f; 
	[SerializeField] bool followY = false; 
	[SerializeField] bool lockLeftScroll = false; 
	[Header("Level Boundaries (ขอบเขตฉาก)")]
	[SerializeField] float minX = 0f;  
	[SerializeField] float maxX = 50f;  

	void LateUpdate()
	{
		if (target == null) return;
		float halfWidth = Camera.main.orthographicSize * Camera.main.aspect; // ครึ่งความกว้างที่กล้องมองเห็น
		float desiredX = target.position.x + offset.x;

		if (lockLeftScroll && transform.position.x - halfWidth > minX)
		{
			minX = transform.position.x - halfWidth;
		}

		float clampedX = Mathf.Clamp(desiredX, minX + halfWidth, maxX - halfWidth); // ขอบกล้องไม่เลยขอบฉาก

		float desiredY = followY ? (target.position.y + offset.y) : offset.y;

		Vector3 targetPosition = new Vector3(clampedX, desiredY, offset.z);

		transform.position = Vector3.Lerp(transform.position, targetPosition, smoothSpeed * Time.deltaTime);
	}
}
