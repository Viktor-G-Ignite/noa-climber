using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TarodevController
{
	/// <summary>
	/// Hey!
	/// Tarodev here. I built this controller as there was a severe lack of quality & free 2D controllers out there.
	/// I have a premium version on Patreon, which has every feature you'd expect from a polished controller. Link: https://www.patreon.com/tarodev
	/// You can play and compete for best times here: https://tarodev.itch.io/extended-ultimate-2d-controller
	/// If you hve any questions or would like to brag about your score, come to discord: https://discord.gg/tarodev
	/// </summary>
	[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
	public class PlayerController : MonoBehaviour, IPlayerController
	{
		[SerializeField]
		private ScriptableStats _stats;
		private Rigidbody _rb;
		private FrameInput _frameInput;
		private Vector2 _frameVelocity;

		[SerializeField]
		private float _groundCheckDistance = 0.1f;

		[SerializeField]
		private LayerMask _groundLayer;

		private Vector2 _moveInput;
		private PlayerActionControls _inputAction = null;

		public int deviceId;

		public bool _jumpHeld;
		public bool _jumpDown;

		private BoxCollider _col;

		#region Interface

		public Vector2 FrameInput => _frameInput.Move;
		public event Action<bool, float> GroundedChanged;
		public event Action Jumped;

		#endregion

		private float _time;

		private void Awake()
		{
			_rb = GetComponent<Rigidbody>();
			_col = GetComponent<BoxCollider>();
			_inputAction = new PlayerActionControls();
		}

		private void Update()
		{
			_time += Time.deltaTime;
			GatherInput();
			_jumpDown = false;
			_jumpHeld = false;
		}

		private void OnEnable()
		{
			_inputAction.Player.Jump.started += OnInput;
			_inputAction.Player.Jump.canceled += OnInput;
			_inputAction.Player.Jump.performed += OnInput;

			_inputAction.Player.Move.started += OnInput;
			_inputAction.Player.Move.canceled += OnInput;
			_inputAction.Player.Move.performed += OnInput;

			_inputAction.Player.Enable();
		}

		private void OnDisable()
		{
			_inputAction.Player.Jump.started -= OnInput;
			_inputAction.Player.Jump.canceled -= OnInput;
			_inputAction.Player.Jump.performed -= OnInput;

			_inputAction.Player.Move.started -= OnInput;
			_inputAction.Player.Move.canceled -= OnInput;
			_inputAction.Player.Move.performed -= OnInput;

			_inputAction.Player.Disable();
		}

		private void OnInput(InputAction.CallbackContext ctx)
		{
			if (ctx.control.device.deviceId == deviceId)
			{
				if (ctx.action == _inputAction.Player.Move)
				{
					_moveInput = _inputAction.Player.Move.ReadValue<Vector2>();
				}
				else if (ctx.action == _inputAction.Player.Jump)
				{
					if (ctx.performed)
					{
						_jumpDown = true;
					}
					_jumpHeld = ctx.ReadValue<float>() != 0;
				}
			}
		}

		private void GatherInput()
		{
			_frameInput = new FrameInput
			{
				JumpDown = _jumpDown,
				JumpHeld = _jumpHeld,
				Move = _moveInput
			};
			if (_stats.SnapInput)
			{
				_frameInput.Move.x = Mathf.Abs(_frameInput.Move.x) < _stats.HorizontalDeadZoneThreshold ? 0 : Mathf.Sign(_frameInput.Move.x);
				_frameInput.Move.y = Mathf.Abs(_frameInput.Move.y) < _stats.VerticalDeadZoneThreshold ? 0 : Mathf.Sign(_frameInput.Move.y);
			}

			if (_frameInput.JumpDown)
			{
				_jumpToConsume = true;
				_timeJumpWasPressed = _time;
			}
		}

		private void FixedUpdate()
		{
			CheckCollisions();

			HandleJump();
			HandleDirection();
			HandleGravity();

			ApplyMovement();
		}

		#region Collisions

		private float _frameLeftGrounded = float.MinValue;
		private bool _grounded;

		private void CheckCollisions()
		{
			//Physics2D.queriesStartInColliders = false;

			//// Ground and Ceiling
			//bool groundHit = Physics.CapsuleCast(_col.bounds.center, _col.size, _col.direction, 0, Vector2.down, _stats.GrounderDistance, ~_stats.PlayerLayer);
			//bool ceilingHit = Physics.CapsuleCast(_col.bounds.center, _col.size, _col.direction, 0, Vector2.up, _stats.GrounderDistance, ~_stats.PlayerLayer);

			//// Hit a Ceiling
			//if (ceilingHit) _frameVelocity.y = Mathf.Min(0, _frameVelocity.y);

			//// Landed on the Ground
			//if (!_grounded && groundHit)
			//{
			//	_grounded = true;
			//	_coyoteUsable = true;
			//	_bufferedJumpUsable = true;
			//	_endedJumpEarly = false;
			//	GroundedChanged?.Invoke(true, Mathf.Abs(_frameVelocity.y));
			//}
			//// Left the Ground
			//else if (_grounded && !groundHit)
			//{
			//	_grounded = false;
			//	_frameLeftGrounded = _time;
			//	GroundedChanged?.Invoke(false, 0);
			//}

			//Physics2D.queriesStartInColliders = _cachedQueryStartInColliders;

			//var oldGroundState = _grounded;
			//RaycastHit hit;
			//if (Physics.Raycast(transform.position, Vector3.down, out hit, _groundCheckDistance + 0.6f, _groundLayer))
			//{
			//	_grounded = Vector3.Dot(hit.normal, Vector3.up) > 0.7f;
			//}
			//_grounded = false;
			//if (_grounded != oldGroundState && _grounded == true)
			//{
			//	_bufferedJumpUsable = true;
			//	_coyoteUsable = true;
			//}
			//else
			//{
			//	_bufferedJumpUsable = false;
			//	_coyoteUsable = false;
			//}
			CheckGrounded3D();
		}

		void CheckGrounded3D()
		{
			Bounds bounds = _col.bounds;

			// Shrink box slightly to avoid wall / self-intersections
			Vector3 halfExtents = bounds.extents;
			halfExtents.x *= 0.95f;
			halfExtents.z *= 0.95f;

			// Offset origin slightly so we don't start inside colliders
			Vector3 origin = bounds.center + Vector3.up * 0.01f;

			Quaternion rotation = transform.rotation;

			// Ground & ceiling checks
			bool groundHit = Physics.BoxCast(
					origin,
					halfExtents,
					Vector3.down,
					rotation,
					_stats.GrounderDistance,
					~_stats.PlayerLayer,
					QueryTriggerInteraction.Ignore
			);

			bool ceilingHit = Physics.BoxCast(
					origin,
					halfExtents,
					Vector3.up,
					rotation,
					_stats.GrounderDistance,
					~_stats.PlayerLayer,
					QueryTriggerInteraction.Ignore
			);

			// Hit a ceiling
			if (ceilingHit)
				_frameVelocity.y = Mathf.Min(0f, _frameVelocity.y);

			// Landed on the ground
			if (!_grounded && groundHit)
			{
				_grounded = true;
				_coyoteUsable = true;
				_bufferedJumpUsable = true;
				_endedJumpEarly = false;

				GroundedChanged?.Invoke(true, Mathf.Abs(_frameVelocity.y));
			}
			// Left the ground
			else if (_grounded && !groundHit)
			{
				_grounded = false;
				_frameLeftGrounded = _time;

				GroundedChanged?.Invoke(false, 0f);
			}
		}

		#endregion

		#region Jumping

		private bool _jumpToConsume;
		private bool _bufferedJumpUsable;
		private bool _endedJumpEarly;
		private bool _coyoteUsable;
		private float _timeJumpWasPressed;

		private bool HasBufferedJump => _bufferedJumpUsable && _time < _timeJumpWasPressed + _stats.JumpBuffer;
		private bool CanUseCoyote => _coyoteUsable && !_grounded && _time < _frameLeftGrounded + _stats.CoyoteTime;

		private void HandleJump()
		{
			if (!_endedJumpEarly && !_grounded && !_frameInput.JumpHeld && _rb.linearVelocity.y > 0)
			{
				_endedJumpEarly = true;
			}
			
			if (!_jumpToConsume && !HasBufferedJump)
			{
				return;
			}

			if (_grounded || CanUseCoyote)
			{
				ExecuteJump();
			}
			_jumpToConsume = false;
		}

		private void ExecuteJump()
		{
			_endedJumpEarly = false;
			_timeJumpWasPressed = 0;
			_bufferedJumpUsable = false;
			_coyoteUsable = false;
			_frameVelocity.y = _stats.JumpPower;
			Jumped?.Invoke();
		}

		#endregion

		#region Horizontal

		private void HandleDirection()
		{
			if (_frameInput.Move.x == 0)
			{
				var deceleration = _grounded ? _stats.GroundDeceleration : _stats.AirDeceleration;
				_frameVelocity.x = Mathf.MoveTowards(_frameVelocity.x, 0, deceleration * Time.fixedDeltaTime);
			}
			else
			{
				_frameVelocity.x = Mathf.MoveTowards(_frameVelocity.x, _frameInput.Move.x * _stats.MaxSpeed, _stats.Acceleration * Time.fixedDeltaTime);
			}
		}

		#endregion

		#region Gravity

		private void HandleGravity()
		{
			if (_grounded && _frameVelocity.y <= 0f)
			{
				_frameVelocity.y = _stats.GroundingForce;
			}
			else
			{
				var inAirGravity = _stats.FallAcceleration;
				if (_endedJumpEarly && _frameVelocity.y > 0) inAirGravity *= _stats.JumpEndEarlyGravityModifier;
				_frameVelocity.y = Mathf.MoveTowards(_frameVelocity.y, -_stats.MaxFallSpeed, inAirGravity * Time.fixedDeltaTime);
			}
		}

		#endregion

		private void ApplyMovement() => _rb.linearVelocity = _frameVelocity;

#if UNITY_EDITOR
		private void OnValidate()
		{
			if (_stats == null) Debug.LogWarning("Please assign a ScriptableStats asset to the Player Controller's Stats slot", this);
		}
#endif
	}

	public struct FrameInput
	{
		public bool JumpDown;
		public bool JumpHeld;
		public Vector2 Move;
	}

	public interface IPlayerController
	{
		public event Action<bool, float> GroundedChanged;

		public event Action Jumped;
		public Vector2 FrameInput { get; }
	}
}