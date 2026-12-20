using System.Collections;
using UnityEngine;

public class ShowGhostGameEvent : GameEventBase
{
    [SerializeField]
    private GameObject _ghostObject;

    [SerializeField]
    private float _showDuration = 1.5f;

    [SerializeField]
    private bool _isDestroyAfterFinished;

    public override void Trigger()
    {
        if (_ghostObject != null)
        {
            _ghostObject.SetActive(true);
            StartCoroutine(AutoHideGhost());
        }
        base.Trigger();
    }

    private IEnumerator AutoHideGhost()
    {
        yield return new WaitForSeconds(_showDuration);
        Finish();
    }

    public override void Finish()
    {
        if (_ghostObject != null)
        {
            if (_isDestroyAfterFinished)
            {
                Destroy(_ghostObject);
            }
            else
            {
                _ghostObject.SetActive(false);
            }
        }
        base.Finish();
    }
}