using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
	[SerializeField]
	private GameObject _platformPrefab;

	[SerializeField]
	private Transform _platformContainer;

	public int _platformCount = 10;

	private float[] _xPositions = { -4f, -2.0f, 0.0f, 2.0f, 4.0f };

	public void GenerateLevel()
	{
		foreach (Transform child in _platformContainer)
		{
			Destroy(child.gameObject);
		}
		var currentY = -1.5f;
		var previousX = 0f;

		for (int i = 0; i < _platformCount; i++)
		{
			var x = 0.0f;
			do
			{
				x = _xPositions[Random.Range(0, _xPositions.Length)];
			} while (x == previousX);

			var position = new Vector3(x, currentY, -0.5f);
			var platform = Instantiate(_platformPrefab, position, Quaternion.identity, _platformContainer);
			var scale = platform.transform.localScale;

			scale.x = 4.0f;
			platform.transform.localScale = scale;
			previousX = x;

			if (x == -4.0f)
			{
				position = new Vector3(4.0f, currentY, -0.5f);
				platform = Instantiate(_platformPrefab, position, Quaternion.identity, _platformContainer);
				scale = platform.transform.localScale;
				scale.x = 4.0f;
				platform.transform.localScale = scale;
			}

			currentY += 3.5f;
		}
	}
}