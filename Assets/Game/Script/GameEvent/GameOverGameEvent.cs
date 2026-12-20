using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverGameEvent : GameEventBase
{
    [SerializeField]
    private GameObject _gameOverPanel;

    [SerializeField]
    private PlayerCharacter _player;

    public override void Trigger()
    {
        if (_gameOverPanel != null)
        {
            _gameOverPanel.SetActive(true);
        }

        if (_player != null)
        {
            _player.Movement.SetEnabled(false);
            _player.Camera.SetCameraInputEnabled(false);
            _player.InteractDetector.SetEnabled(false);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;

        base.Trigger();
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}