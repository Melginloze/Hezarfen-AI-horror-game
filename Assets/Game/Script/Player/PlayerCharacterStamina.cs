using UnityEngine;

public class PlayerCharacterStamina : MonoBehaviour
{
    // Membuat variable untuk reference ke script PlayerCharacterMovement
    [SerializeField]
    private PlayerCharacterMovement _characterMovement;

    [SerializeField]
    private float _maxStamina = 100f;

    [SerializeField]
    private float _sprintStaminaCost = 25f;

    [SerializeField]
    private float _staminaRegenValue = 15f;

    private float _currentStamina;

    private void Awake()
    {
        // Di awal game stamina player diset menjadi maksimum
        _currentStamina = _maxStamina;
    }

    public void CalculateStamina()
    {
        // Mengecek apakah character sedang sprint atau tidak
        if (_characterMovement.IsSprint)
        {
            // Jika sedang sprint dan stamina masih ada, stamina dikurangi
            if (_currentStamina > 0f)
            {
                _currentStamina = _currentStamina - _sprintStaminaCost * Time.deltaTime;
            }
            else
            {
                // Jika stamina habis, player berhenti sprint
                _characterMovement.SetSprint(false);
            }
        }
        else
        {
            // Jika tidak sedang sprint, stamina diisi kembali secara bertahap
            _currentStamina = _currentStamina + _staminaRegenValue * Time.deltaTime;
        }

        // Membatasi stamina agar tidak kurang dari 0 dan tidak lebih dari maksimum
        _currentStamina = Mathf.Clamp(_currentStamina, 0f, _maxStamina);
    }

    private void Update()
    {
        // Menghitung stamina terus menerus sepanjang game
        CalculateStamina();
    }
}