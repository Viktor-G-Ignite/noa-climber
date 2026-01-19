using UnityEngine;

public class CameraFollowY : MonoBehaviour
{
	[SerializeField]
	private Transform _target;

	[SerializeField]
	private float _smoothTime = 0.2f;

	[SerializeField]
	private float _yOffset = 1.5f;

	private float velocityY;

	private void LateUpdate()
	{
		if (!_target)
		{
			return;
		}
		float targetY = _target.position.y + _yOffset;
		float newY = Mathf.SmoothDamp(transform.position.y, targetY, ref velocityY, _smoothTime);
		transform.position = new Vector3(transform.position.x, newY, transform.position.z);
	}
}