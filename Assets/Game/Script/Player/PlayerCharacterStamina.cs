using System.Collections;
using UnityEngine;

public class PlayerCharacterStamina : MonoBehaviour
{
    [SerializeField]
    private PlayerCharacterMovement _characterMovement;

    [SerializeField]
    private float _maxStamina = 100f;

    [SerializeField]
    private float _sprintStaminaCost = 25f;

    [SerializeField]
    private float _staminaRegenValue = 15f;

    [SerializeField]
    private AudioSource _breathingAudio;

    private float _currentStamina;
    private Coroutine _stopRegenCoroutine;
    private bool _needHideUI;

    private void Start()
    {
        _currentStamina = _maxStamina;
        if (HUDManager.Instance != null && HUDManager.Instance.StaminaUI != null)
        {
            HUDManager.Instance.StaminaUI.SetStaminaFill(_currentStamina, _maxStamina);
            HUDManager.Instance.StaminaUI.SetVisible(false);
        }
    }

    public void CalculateStamina()
    {
        if (_characterMovement.IsSprint)
        {
            if (_stopRegenCoroutine != null)
            {
                StopCoroutine(_stopRegenCoroutine);
                _stopRegenCoroutine = null;
            }

            _needHideUI = true;

            if (_currentStamina > 0f)
            {
                _currentStamina = _currentStamina - _sprintStaminaCost * Time.deltaTime;
            }
            else
            {
                _characterMovement.SetSprint(false);
            }
        }
        else
        {
            if (_currentStamina < _maxStamina)
            {
                _currentStamina = _currentStamina + _staminaRegenValue * Time.deltaTime;
                _needHideUI = true;
            }
            else if (_needHideUI && _stopRegenCoroutine == null)
            {
                _stopRegenCoroutine = StartCoroutine(StopRegenStaminaWait());
            }
        }

        _currentStamina = Mathf.Clamp(_currentStamina, 0f, _maxStamina);

        if (HUDManager.Instance != null && HUDManager.Instance.StaminaUI != null)
        {
            HUDManager.Instance.StaminaUI.SetStaminaFill(_currentStamina, _maxStamina);
        }

        if (_breathingAudio != null)
        {
            _breathingAudio.volume = 1f - (_currentStamina / _maxStamina);
        }
    }

    private IEnumerator StopRegenStaminaWait()
    {
        yield return new WaitForSeconds(1f);

        if (HUDManager.Instance != null && HUDManager.Instance.StaminaUI != null)
        {
            HUDManager.Instance.StaminaUI.SetVisible(false);
        }

        _needHideUI = false;
        _stopRegenCoroutine = null;
    }

    private void Update()
    {
        CalculateStamina();
    }
}