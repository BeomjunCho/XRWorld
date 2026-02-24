using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Timer")]
    [SerializeField] private float timeLimitSeconds = 60f;
    [SerializeField] private bool stopTimerOnSuccess = true;

    [Header("References")]
    [SerializeField] private UIHud uiHud;
    [SerializeField] private GameObject successImageObject;

    [Header("Input System (Quest 2 Reset Button)")]
    [SerializeField] private InputActionReference resetActionReference;

    private float _remainingTime;
    private bool _isGameEnded = false;

    public float RemainingTime => _remainingTime;

    private void OnEnable()
    {
        if (resetActionReference != null && resetActionReference.action != null)
        {
            resetActionReference.action.Enable();
            resetActionReference.action.performed += OnResetPerformed;
        }
    }

    private void OnDisable()
    {
        if (resetActionReference != null && resetActionReference.action != null)
        {
            resetActionReference.action.performed -= OnResetPerformed;
            resetActionReference.action.Disable();
        }
    }

    private void Start()
    {
        _remainingTime = timeLimitSeconds;

        if (successImageObject != null)
        {
            successImageObject.SetActive(false);
        }

        RefreshTimerUI();
    }

    private void Update()
    {
        if (_isGameEnded && stopTimerOnSuccess)
        {
            return;
        }

        _remainingTime -= Time.deltaTime;
        if (_remainingTime < 0f)
        {
            _remainingTime = 0f;
        }

        RefreshTimerUI();

        if (_remainingTime <= 0f)
        {
            ResetGame();
        }
    }

    public void OnGameSuccess()
    {
        _isGameEnded = true;
    }

    public void ResetGame()
    {
        if (successImageObject != null)
        {
            successImageObject.SetActive(false);
        }

        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }

    private void OnResetPerformed(InputAction.CallbackContext context)
    {
        ResetGame();
    }

    private void RefreshTimerUI()
    {
        if (uiHud != null)
        {
            uiHud.SetTimeText(_remainingTime);
        }
    }
}