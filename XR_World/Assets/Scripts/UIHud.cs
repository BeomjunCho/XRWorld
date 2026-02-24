using TMPro;
using UnityEngine;

public class UIHud : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text coinText;
    [SerializeField] private TMP_Text timeText;

    public void SetCoinText(int collected, int goal)
    {
        if (coinText == null)
        {
            return;
        }

        coinText.text = "Coins: " + collected + " / " + goal;
    }

    public void SetTimeText(float remainingSeconds)
    {
        if (timeText == null)
        {
            return;
        }

        int seconds = Mathf.CeilToInt(remainingSeconds);
        timeText.text = "Time: " + seconds;
    }
}