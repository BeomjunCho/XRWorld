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

    // Parent object under Canvas (e.g. "HudTexts")
    // Contains: TMP_CoinAmount, TMP_Guide, TMP_TimeRemaining
    [SerializeField] private GameObject hudTextGroupObject;

    [Header("Input System (Quest 2 Reset Button)")]
    [SerializeField] private InputActionReference resetActionReference;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip startAudioClip;
    [SerializeField] private bool playStartAudioOnStart = true;
    [SerializeField] private bool useOneShot = true;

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
        _isGameEnded = false;

        if (successImageObject != null)
        {
            successImageObject.SetActive(false);
        }

        // Reset scene => Start() runs again, so HUD text comes back here
        if (hudTextGroupObject != null)
        {
            hudTextGroupObject.SetActive(true);
        }

        PlayStartAudio();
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

        if (hudTextGroupObject != null)
        {
            hudTextGroupObject.SetActive(false);
        }
    }

    public void ResetGame()
    {
        if (successImageObject != null)
        {
            successImageObject.SetActive(false);
        }

        if (hudTextGroupObject != null)
        {
            hudTextGroupObject.SetActive(true);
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

    private void PlayStartAudio()
    {
        if (!playStartAudioOnStart)
        {
            return;
        }

        if (startAudioClip == null)
        {
            return;
        }

        if (audioSource == null)
        {
            Debug.LogWarning("GameManager: AudioSource is not assigned.");
            return;
        }

        if (useOneShot)
        {
            audioSource.PlayOneShot(startAudioClip);
        }
        else
        {
            audioSource.clip = startAudioClip;
            audioSource.Play();
        }
    }
}