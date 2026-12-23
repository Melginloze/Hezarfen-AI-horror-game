using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MovingGhost : MonoBehaviour
{
    [SerializeField] private List<Vector3> _destinations = new List<Vector3>();
    [SerializeField] private float _speed = 2f;
    [SerializeField] private bool _playOnAwake = true;
    [SerializeField] private UnityEvent _onStartMoving;
    [SerializeField] private UnityEvent _onReachDestination;
    [SerializeField] private UnityEvent _onReachAllDestination;

    private int _currentIndex = -1;
    private bool _isMoving;

    private void Start()
    {
        if (_playOnAwake && _destinations.Count > 0)
        {
            MoveToNextDestination();
        }
    }

    private void Update()
    {
        if (!_isMoving || _currentIndex < 0 || _currentIndex >= _destinations.Count) return;

        Vector3 target = _destinations[_currentIndex];
        transform.position = Vector3.MoveTowards(transform.position, target, _speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) <= 0.05f)
        {
            transform.position = target;
            _isMoving = false;

            if (_currentIndex >= _destinations.Count - 1)
            {
                _onReachAllDestination?.Invoke();
            }
            else
            {
                _onReachDestination?.Invoke();
            }
        }
    }

    public void MoveToNextDestination()
    {
        if (_isMoving) return;

        _currentIndex++;
        if (_currentIndex >= _destinations.Count) return;

        _isMoving = true;
        RotateToDestination();
        _onStartMoving?.Invoke();
    }

    public void RotateToDestination()
    {
        int lookIndex = _isMoving ? _currentIndex : _currentIndex + 1;
        if (lookIndex < 0 || lookIndex >= _destinations.Count) return;

        Vector3 dir = _destinations[lookIndex] - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.LookRotation(dir);
        }
    }
}