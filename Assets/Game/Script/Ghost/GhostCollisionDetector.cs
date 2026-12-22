using UnityEngine;

public class GhostCollisionDetector : MonoBehaviour
{
    [SerializeField]
    private string _playerTag = "Player";

    [SerializeField]
    private string _gameOverEventId = "GameEvent_003";

    private bool _hasTriggered;

    private void OnEnable()
    {
        _hasTriggered = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_hasTriggered)
        {
            return;
        }

        if (!other.CompareTag(_playerTag))
        {
            return;
        }

        PlayerCharacter player = other.GetComponentInParent<PlayerCharacter>();
        if (player != null)
        {
            _hasTriggered = true;
            player.Die();
            return;
        }

        if (GameEventManager.Instance != null)
        {
            _hasTriggered = true;
            GameEventManager.Instance.TriggerEvent(_gameOverEventId);
        }
    }
}