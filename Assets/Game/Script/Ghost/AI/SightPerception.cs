using UnityEngine;

public class SightPerception : MonoBehaviour
{
    [SerializeField]
    private Transform _eyePosition;

    [SerializeField]
    private Transform _target;

    [SerializeField]
    private float _viewDistance = 8f;

    [SerializeField]
    private float _viewAngle = 70f;

    [SerializeField]
    private LayerMask _targetLayer;

    public bool CanSeePlayer { get; private set; }

    private void Update()
    {
        CanSeePlayer = CheckSight();
    }

    private bool CheckSight()
    {
        if (_eyePosition == null || _target == null)
        {
            return false;
        }

        Vector3 targetCenter = _target.position + Vector3.up * 1.2f;
        Vector3 directionToTarget = targetCenter - _eyePosition.position;
        float distanceToTarget = directionToTarget.magnitude;

        if (distanceToTarget > _viewDistance)
        {
            return false;
        }

        float angleToTarget = Vector3.Angle(_eyePosition.forward, directionToTarget.normalized);
        if (angleToTarget > _viewAngle * 0.5f)
        {
            return false;
        }

        if (Physics.Raycast(_eyePosition.position, directionToTarget.normalized, out RaycastHit hit, _viewDistance, _targetLayer))
        {
            if (hit.transform == _target || hit.transform.IsChildOf(_target))
            {
                return true;
            }
        }

        return false;
    }

    private void OnDrawGizmos()
    {
        if (_eyePosition == null)
        {
            return;
        }

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(_eyePosition.position, _viewDistance);

        Vector3 leftBoundary = Quaternion.Euler(0f, -_viewAngle * 0.5f, 0f) * _eyePosition.forward;
        Vector3 rightBoundary = Quaternion.Euler(0f, _viewAngle * 0.5f, 0f) * _eyePosition.forward;

        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(_eyePosition.position, leftBoundary * _viewDistance);
        Gizmos.DrawRay(_eyePosition.position, rightBoundary * _viewDistance);

        if (_target != null)
        {
            Gizmos.color = CanSeePlayer ? Color.green : Color.red;
            Gizmos.DrawLine(_eyePosition.position, _target.position + Vector3.up * 1.2f);
        }
    }
}