using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
	private PlayerActionControls _inputAction = null;

	[SerializeField]
	private float _moveSpeed = 6f;

	[SerializeField]
	private float _jumpForce = 7f;

	[SerializeField]
	private float _groundCheckDistance = 0.1f;

	[SerializeField]
	private LayerMask _groundLayer;

	[SerializeField]
	private float _moveForce = 20f;

	[SerializeField]
	private float _maxSpeed = 6f;

	private Rigidbody _rb;
	private Vector2 _moveInput;

	public int deviceId;

	private void Awake()
	{
		_inputAction = new PlayerActionControls();
		_rb = GetComponent<Rigidbody>();
	}

	private void OnEnable()
	{
		_inputAction.Player.Jump.performed += Jump_performed;
		_inputAction.Player.Jump.Enable();

		_inputAction.Player.Move.Enable();
		_inputAction.Player.Move.performed += Move_performed;
	}

	private void Move_performed(InputAction.CallbackContext ctx)
	{
		if (ctx.control.device.deviceId == deviceId && GameManager.Instance.State == GameManager.GameState.Running)
		{
			_moveInput = _inputAction.Player.Move.ReadValue<Vector2>();
		}
	}

	private void Jump_performed(InputAction.CallbackContext ctx)
	{
		if (ctx.control.device.deviceId == deviceId && GameManager.Instance.State == GameManager.GameState.Running)
		{
			JumpUp();
		}
	}

	private void OnDisable()
	{
		_inputAction.Player.Jump.Disable();
		_inputAction.Player.Jump.performed -= Jump_performed;

		_inputAction.Player.Move.Disable();
		_inputAction.Player.Move.performed -= Move_performed;
	}

	private void JumpUp()
	{
		if (IsGrounded())
		{
			_rb.linearVelocity = new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z);
			_rb.AddForce(Vector3.up * _jumpForce, ForceMode.Impulse);
		}
	}

	private void FixedUpdate()
	{
		_rb.linearVelocity = new Vector3(
				_moveInput.x * _moveSpeed,
				_rb.linearVelocity.y,
				_rb.linearVelocity.z
		);

		var force = new Vector3(_moveInput.x, 0f, _moveInput.y) * _moveForce;
		var horizontalVelocity = new Vector3(_rb.linearVelocity.x, 0f, _rb.linearVelocity.z);
		if (horizontalVelocity.magnitude < _maxSpeed)
		{
			_rb.AddForce(force, ForceMode.Acceleration);
		}
	}

	private bool IsGrounded()
	{
		RaycastHit hit;
		if (Physics.Raycast(transform.position, Vector3.down, out hit, _groundCheckDistance + 0.6f, _groundLayer))
		{
			return Vector3.Dot(hit.normal, Vector3.up) > 0.7f;
		}
		return false;
	}
}