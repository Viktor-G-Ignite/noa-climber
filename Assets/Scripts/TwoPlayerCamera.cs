using UnityEngine;

public class TwoPlayerCamera : MonoBehaviour
{
	[Header("Targets")]
	public Transform playerA;
	public Transform playerB;

	[Header("Movement")]
	public Vector3 offset = new Vector3(0, 5, -10);
	public float smoothTime = 0.25f;

	[Header("Zoom")]
	public float minFOV = 40f;
	public float maxFOV = 70f;
	public float zoomLimiter = 10f;

	private Vector3 _velocity;
	private Camera _cam;

	void Awake()
	{
		_cam = GetComponent<Camera>();
	}

	void LateUpdate()
	{
		if (!playerA || !playerB)
			return;

		MoveCamera();
		ZoomCamera();
	}

	void MoveCamera()
	{
		Vector3 centerPoint = GetCenterPoint();
		Vector3 desiredPosition = centerPoint + offset;

		transform.position = Vector3.SmoothDamp(
				transform.position,
				desiredPosition,
				ref _velocity,
				smoothTime
		);
	}

	void ZoomCamera()
	{
		float distance = GetPlayersDistance();
		float targetFOV = Mathf.Lerp(minFOV, maxFOV, distance / zoomLimiter);

		_cam.fieldOfView = Mathf.Lerp(
				_cam.fieldOfView,
				targetFOV,
				Time.deltaTime * 5f
		);
	}

	Vector3 GetCenterPoint()
	{
		Bounds bounds = new Bounds(playerA.position, Vector3.zero);
		bounds.Encapsulate(playerB.position);
		return bounds.center;
	}

	float GetPlayersDistance()
	{
		return Vector3.Distance(playerA.position, playerB.position);
	}
}
