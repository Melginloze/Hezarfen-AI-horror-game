using UnityEngine;

public class InteractDetector : MonoBehaviour
{
    [SerializeField]
    private PlayerCharacter _owner;

    [SerializeField]
    private float _detectorDistance = 2.5f;

    [SerializeField]
    private Vector3 _detectorBoxSize = new Vector3(0.3f, 0.3f, 0.3f);

    [SerializeField]
    private LayerMask _interactableLayer;

    private IInteractable _detectedInteractable;
    private bool _isInteracting;

    public bool Enabled { get; private set; } = true;

    public void SetEnabled(bool isEnabled)
    {
        Enabled = isEnabled;
    }

    private void Update()
    {
        UpdateDetection();
    }

    private void UpdateDetection()
    {
        if (_isInteracting)
        {
            _isInteracting = false;
            return;
        }

        if (Enabled == true)
        {
            Transform cameraTransform = Camera.main.transform;
            bool isDetectingInteractable = Physics.BoxCast(
                cameraTransform.position,
                _detectorBoxSize * 0.5f,
                cameraTransform.forward,
                out RaycastHit hit,
                Quaternion.identity,
                _detectorDistance,
                _interactableLayer
            );

            if (isDetectingInteractable)
            {
                IInteractable interactable = hit.collider.gameObject.GetComponent<IInteractable>();
                if (interactable != null)
                {
                    _detectedInteractable = interactable;
                }
            }
            else
            {
                _detectedInteractable = null;
            }
        }
    }

    public void Interact()
    {
        if (_detectedInteractable != null && Enabled == true)
        {
            _detectedInteractable.Interact(_owner);
            _detectedInteractable = null;
            _isInteracting = true;
        }
    }
}