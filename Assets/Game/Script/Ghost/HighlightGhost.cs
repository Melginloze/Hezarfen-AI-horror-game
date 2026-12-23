using UnityEngine;
using UnityEngine.Events;

public class HighlightGhost : MonoBehaviour
{
    [SerializeField] private float _maxDistance = 8f;
    [SerializeField] private float _viewAngle = 45f;
    [SerializeField] private bool _autoActive = true;
    [SerializeField] private bool _useLineOfSight = true;
    [SerializeField] private UnityEvent _onSeeGhost;

    private bool _isActive;
    private Camera _playerCamera;

    private void Start()
    {
        _isActive = _autoActive;
        _playerCamera = Camera.main;
    }

    private void Update()
    {
        if (!_isActive) return;

        if (_playerCamera == null)
        {
            _playerCamera = Camera.main;
            if (_playerCamera == null) return;
        }

        Vector3 targetPoint = transform.position + Vector3.up * 1.2f;
        Vector3 toGhost = targetPoint - _playerCamera.transform.position;
        float distance = toGhost.magnitude;

        if (distance > _maxDistance) return;

        float angle = Vector3.Angle(_playerCamera.transform.forward, toGhost);
        if (angle > _viewAngle) return;

        if (_useLineOfSight && Physics.Linecast(_playerCamera.transform.position, targetPoint, out RaycastHit hit, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            if (hit.transform != transform && !hit.transform.IsChildOf(transform))
            {
                return;
            }
        }

        _isActive = false;
        _onSeeGhost?.Invoke();
    }

    public void SetActive(bool value)
    {
        _isActive = value;
    }
}