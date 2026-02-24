using UnityEngine;

public class ResetVolume : MonoBehaviour
{
    public GameManager gameManager;

    private void Start()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.GetComponent<ThirdPersonVRCharacterController>())
        {
            return;
        }

        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManager>();
            if (gameManager == null)
            {
                Debug.LogWarning("ResetVolume: GameManager not found.");
                return;
            }
        }

        gameManager.ResetGame();
    }
}