using System.Collections;
using UnityEngine;

public class SlidingDoor : Door
{
    [SerializeField]
    private Vector3 _slideOffset = new Vector3(1.2f, 0f, 0f);

    private Vector3 _closedPosition;
    private Vector3 _openPosition;
    private Coroutine _doorCoroutine;

    private void Awake()
    {
        if (_doorTransform == null)
        {
            _doorTransform = transform;
        }

        _closedPosition = _doorTransform.localPosition;
        _openPosition = _closedPosition + _slideOffset;
    }

    public override void Open()
    {
        SetIsOpen(true);
        StartDoorAnimation(_openPosition);
    }

    public override void Close()
    {
        SetIsOpen(false);
        StartDoorAnimation(_closedPosition);
    }

    private void StartDoorAnimation(Vector3 targetPosition)
    {
        if (_doorCoroutine != null)
        {
            StopCoroutine(_doorCoroutine);
        }
        _doorCoroutine = StartCoroutine(AnimateSlide(targetPosition));
    }

    private IEnumerator AnimateSlide(Vector3 targetPosition)
    {
        IsAnimating = true;
        float time = 0f;
        Vector3 startPosition = _doorTransform.localPosition;

        while (time < _duration)
        {
            time += Time.deltaTime;
            _doorTransform.localPosition = Vector3.Lerp(startPosition, targetPosition, time / _duration);
            yield return null;
        }

        _doorTransform.localPosition = targetPosition;
        IsAnimating = false;
    }
}