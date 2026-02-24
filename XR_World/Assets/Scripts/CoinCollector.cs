using UnityEngine;

public class CoinCollector : MonoBehaviour
{
    [Header("Goal")]
    [SerializeField] private int goalCoinCount = 5;

    [Header("References")]
    [SerializeField] private GameObject playerControllerToDisable;
    [SerializeField] private GameObject successImageObject;
    [SerializeField] private UIHud uiHud;
    [SerializeField] private GameManager gameManager;

    private int _collectedCoins = 0;
    private bool _isGoalReached = false;

    public int CollectedCoins => _collectedCoins;
    public int GoalCoinCount => goalCoinCount;
    public bool IsGoalReached => _isGoalReached;

    private void Start()
    {
        if (successImageObject != null)
        {
            successImageObject.SetActive(false);
        }

        RefreshUI();
    }

    public void AddCoin(int amount = 1)
    {
        if (_isGoalReached)
        {
            return;
        }

        _collectedCoins += amount;
        if (_collectedCoins < 0)
        {
            _collectedCoins = 0;
        }

        RefreshUI();

        if (_collectedCoins >= goalCoinCount)
        {
            OnGoalReached();
        }
    }

    public void ResetCollectorState()
    {
        _collectedCoins = 0;
        _isGoalReached = false;

        if (successImageObject != null)
        {
            successImageObject.SetActive(false);
        }

        if (playerControllerToDisable != null)
        {
            playerControllerToDisable.SetActive(true);
        }

        RefreshUI();
    }

    private void OnGoalReached()
    {
        _isGoalReached = true;

        if (playerControllerToDisable != null)
        {
            playerControllerToDisable.SetActive(false);
        }

        if (successImageObject != null)
        {
            successImageObject.SetActive(true);
        }

        if (gameManager != null)
        {
            gameManager.OnGameSuccess();
        }
    }

    private void RefreshUI()
    {
        if (uiHud != null)
        {
            uiHud.SetCoinText(_collectedCoins, goalCoinCount);
        }
    }
}