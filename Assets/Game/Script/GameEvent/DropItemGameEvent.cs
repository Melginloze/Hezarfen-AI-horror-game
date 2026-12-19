using UnityEngine;

public class DropItemGameEvent : GameEventBase
{
    [SerializeField]
    private Rigidbody _itemRigidbody;

    [SerializeField]
    private Vector3 _pushForce = new Vector3(0f, 0f, -2f);

    [SerializeField]
    private bool _isDestroyAfterFinished;

    private void Awake()
    {
        if (_itemRigidbody != null)
        {
            _itemRigidbody.useGravity = false;
            _itemRigidbody.isKinematic = true;
        }
    }

    public override void Trigger()
    {
        if (_itemRigidbody != null)
        {
            _itemRigidbody.isKinematic = false;
            _itemRigidbody.useGravity = true;
            _itemRigidbody.AddForce(_pushForce, ForceMode.Impulse);
        }
        base.Trigger();
    }

    public override void Finish()
    {
        if (_itemRigidbody != null && _isDestroyAfterFinished)
        {
            Destroy(_itemRigidbody.gameObject);
        }
        base.Finish();
    }
}