using UnityEngine;

public class CameraFollow : MonoBehaviour
{
	[SerializeField]
	private Transform _target;

	[SerializeField]
	private float _smoothTime = 0.2f;

	[SerializeField]
	private Vector2 _offset = new Vector2(0f, 1.5f);

	private float _velocityX;
	private float _velocityY;

	private void LateUpdate()
	{
		if (!_target)
		{
			return;
		}

		var targetX = _target.position.x + _offset.x;
		var targetY = _target.position.y + _offset.y;
		var newX = Mathf.SmoothDamp(transform.position.x, targetX, ref _velocityX, _smoothTime);
		var newY = Mathf.SmoothDamp(transform.position.y, targetY, ref _velocityY, _smoothTime);
		transform.position = new Vector3(newX, newY, transform.position.z);
	}
}
