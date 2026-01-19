using System.Linq;
using TarodevController;
using UnityEngine;

public class GameManager : MonoBehaviour
{
	[SerializeField]
	private PlayerController[] _players;

	[SerializeField]
	private GameObject _menu;

	[SerializeField]
	private GameObject _gameOver;

	public static GameManager Instance { get; private set; }

	public enum GameState
	{
		Menu,
		Running,
		GameOver
	}

	public GameState State { get; set; } = GameState.Menu;

	private PlayerActionControls _inputAction = null;

	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Destroy(gameObject);
			return;
		}

		Instance = this;
		DontDestroyOnLoad(gameObject);

		_inputAction = new PlayerActionControls();
	}

	private void OnEnable()
	{
		_inputAction.UI.JoinGame.performed += JoinGame_performed;
		_inputAction.UI.StartGame.performed += StartGame_performed;
		_inputAction.UI.Enable();
	}

	private void OnDisable()
	{
		_inputAction.UI.Disable();
		_inputAction.UI.JoinGame.performed -= JoinGame_performed;
		_inputAction.UI.StartGame.performed -= StartGame_performed;
	}

	private void StartGame_performed(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
	{
		if (State == GameState.Menu)
		{
			Debug.Log("Start Game");
			if (_players.All(item => item.deviceId != 0))
			{
				State = GameState.Running;
			}
		}
	}

	private void JoinGame_performed(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
	{
		if (State == GameState.Menu)
		{
			Debug.Log("Join Game");
			var deviceId = ctx.control.device.deviceId;
			foreach (var player in _players)
			{
				if (player.deviceId == 0)
				{
					player.deviceId = deviceId;
					player.gameObject.SetActive(true);
					break;
				}
			}
		}
	}

	private void Update()
	{
		_menu.SetActive(State == GameState.Menu);
		_gameOver.SetActive(State == GameState.GameOver);
	}
}