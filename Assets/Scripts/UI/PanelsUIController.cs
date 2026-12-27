using UnityEngine;

public class PanelsUIController : MonoBehaviour
{
    public static PanelsUIController Instance { get; private set; }

    [SerializeField] private GameObject _gameOverPanel;
    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private GameObject _winPanel;
    [SerializeField] private LevelUpView _levelUpPrefab;
    public LevelUpView LevelUp { get; private set; }

    private void Awake()
    {
        Instance = this;

        _gameOverPanel.SetActive(false);
        _pausePanel.SetActive(false);
        _winPanel.SetActive(false);
        if (_levelUpPrefab != null)
        {
            LevelUp = Instantiate(_levelUpPrefab, _pausePanel.transform.parent);
            LevelUp.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void ShowGameOver()
    {
        _gameOverPanel.SetActive(true);
    }

    public void ShowPause()
    {
        _pausePanel.SetActive(true);
    }

    public void HidePause()
    {
        _pausePanel.SetActive(false);
    }

    public void ShowWin()
    {
        _winPanel.SetActive(true);
    }
}
