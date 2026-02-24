using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Coin : MonoBehaviour
{
    [SerializeField] private int coinValue = 1;

    private bool _isCollected = false;

    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_isCollected)
        {
            return;
        }

        CoinCollector collector = other.GetComponent<CoinCollector>();
        if (collector == null)
        {
            return;
        }

        _isCollected = true;
        collector.AddCoin(coinValue);

        // Simple disappear
        gameObject.SetActive(false);
    }
}