using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Coin : MonoBehaviour
{
    [SerializeField] private int coinValue = 1;

    [Header("Audio")]
    [SerializeField] private AudioClip collectSfx;
    [SerializeField][Range(0f, 1f)] private float collectSfxVolume = 1f;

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

        // If player collider is child object, this is safer than GetComponent
        CoinCollector collector = other.GetComponentInParent<CoinCollector>();
        if (collector == null)
        {
            return;
        }

        _isCollected = true;

        PlayCollectSfx();
        collector.AddCoin(coinValue);

        // Simple disappear
        gameObject.SetActive(false);
    }

    private void PlayCollectSfx()
    {
        if (collectSfx == null)
        {
            return;
        }

        AudioSource.PlayClipAtPoint(collectSfx, transform.position, collectSfxVolume);
    }
}