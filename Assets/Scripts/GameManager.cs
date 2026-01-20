using System.Linq;
using TarodevController;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
	[SerializeField]
	private PlayerController[] _players;

	[SerializeField]
	private GameObject _menu;

	[SerializeField]
	private GameObject _pressButtonToJoinText;

	[SerializeField]
	private GameObject _pressButtonToStartText;

	[SerializeField]
	private GameObject _gameOver;

	[SerializeField]
	private TMP_Text _winnerText;

	[SerializeField]
	private GameObject _gameField;

	[SerializeField]
	private LevelGenerator _levelGenerator;

	public static GameManager Instance { get; private set; }

	public string Winner { get; set; }

	public enum GameState
	{
		Menu,
		Running,
		GameOver
	}

	public GameState State { get; private set; } = GameState.Menu;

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
		SetGameState(GameState.Menu);
	}

	private void OnEnable()
	{
		_inputAction.UI.AnyButton.performed += AnyButton_performed;
		_inputAction.UI.Enable();
	}

	private void OnDisable()
	{
		_inputAction.UI.Disable();
		_inputAction.UI.AnyButton.performed -= AnyButton_performed;
	}

	private void AnyButton_performed(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
	{
		if (State == GameState.Menu)
		{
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
			if (_players.All(item => item.deviceId != 0) && !_pressButtonToStartText.gameObject.activeSelf)
			{
				_pressButtonToJoinText.SetActive(false);
				_pressButtonToStartText.SetActive(true);
			}
			else if (_players.All(item => item.deviceId != 0) && _pressButtonToStartText.gameObject.activeSelf)
			{
				SetGameState(GameState.Running);
			}
		}
		else if (State == GameState.GameOver)
		{
			SetGameState(GameState.Menu);
		}
	}

	public void SetGameState(GameState newState)
	{
		_menu.SetActive(newState == GameState.Menu);
		_gameOver.SetActive(newState == GameState.GameOver);
		_gameField.SetActive(newState == GameState.Running);

		State = newState;
		if (newState == GameState.Running)
		{
			_levelGenerator.GenerateLevel();
		}
		else if (newState == GameState.Menu)
		{
			_pressButtonToJoinText.SetActive(true);
			_pressButtonToStartText.SetActive(false);
		}
		else if (newState == GameState.GameOver)
		{
			_winnerText.text = $"Winner {Winner}";
			_players[0].gameObject.SetActive(false);
			_players[0].deviceId = 0;
			_players[1].gameObject.SetActive(false);
			_players[1].deviceId = 0;
		}
	}
}