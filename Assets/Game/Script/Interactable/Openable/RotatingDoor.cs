using System.Collections;
using UnityEngine;

public class RotatingDoor : Door
{
    [SerializeField]
    private float _openAngle = 90f;

    private Quaternion _closedRotation;
    private Quaternion _openRotation;
    private Coroutine _doorCoroutine;

    private void Awake()
    {
        if (_doorTransform == null)
        {
            _doorTransform = transform;
        }

        _closedRotation = _doorTransform.localRotation;
        _openRotation = _closedRotation * Quaternion.Euler(0f, _openAngle, 0f);
    }

    public override void Open()
    {
        SetIsOpen(true);
        StartDoorAnimation(_openRotation);
    }

    public override void Close()
    {
        SetIsOpen(false);
        StartDoorAnimation(_closedRotation);
    }

    private void StartDoorAnimation(Quaternion targetRotation)
    {
        if (_doorCoroutine != null)
        {
            StopCoroutine(_doorCoroutine);
        }
        _doorCoroutine = StartCoroutine(AnimateRotation(targetRotation));
    }

    private IEnumerator AnimateRotation(Quaternion targetRotation)
    {
        IsAnimating = true;
        float time = 0f;
        Quaternion startRotation = _doorTransform.localRotation;

        while (time < _duration)
        {
            time += Time.deltaTime;
            _doorTransform.localRotation = Quaternion.Lerp(startRotation, targetRotation, time / _duration);
            yield return null;
        }

        _doorTransform.localRotation = targetRotation;
        IsAnimating = false;
    }
}