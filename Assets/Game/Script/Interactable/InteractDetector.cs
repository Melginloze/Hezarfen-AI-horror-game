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

    private void Start()
    {
        HideInteractionUI();
    }

    public void SetEnabled(bool isEnabled)
    {
        Enabled = isEnabled;
        if (!Enabled)
        {
            ClearDetection();
        }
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

        if (Enabled == false || Camera.main == null)
        {
            ClearDetection();
            return;
        }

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
                if (_detectedInteractable != interactable)
                {
                    _detectedInteractable = interactable;
                    ShowInteractionUI(hit.collider.gameObject, interactable);
                }
                return;
            }
        }

        ClearDetection();
    }

    public void Interact()
    {
        if (_detectedInteractable != null && Enabled == true)
        {
            IInteractable target = _detectedInteractable;
            ClearDetection();
            _isInteracting = true;
            target.Interact(_owner);
        }
    }

    private void ShowInteractionUI(GameObject targetObject, IInteractable interactable)
    {
        if (HUDManager.Instance == null || HUDManager.Instance.InteractionInfoUI == null || HUDManager.Instance.CrosshairUI == null)
        {
            return;
        }

        string objectName = targetObject.name;
        if (interactable is Item item && !string.IsNullOrEmpty(item.ItemName))
        {
            objectName = item.ItemName;
        }

        HUDManager.Instance.InteractionInfoUI.SetNameText(objectName);
        HUDManager.Instance.InteractionInfoUI.SetVisible(true);
        HUDManager.Instance.CrosshairUI.SetHighlight(true);
    }

    private void ClearDetection()
    {
        if (_detectedInteractable != null)
        {
            _detectedInteractable = null;
            HideInteractionUI();
        }
    }

    private void HideInteractionUI()
    {
        if (HUDManager.Instance == null || HUDManager.Instance.InteractionInfoUI == null || HUDManager.Instance.CrosshairUI == null)
        {
            return;
        }

        HUDManager.Instance.InteractionInfoUI.SetVisible(false);
        HUDManager.Instance.CrosshairUI.SetHighlight(false);
    }
}