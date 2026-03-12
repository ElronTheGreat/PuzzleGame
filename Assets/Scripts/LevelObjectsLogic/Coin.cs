using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private GameObject onCollectParticle;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Ball")
        {
            Instantiate(onCollectParticle, transform.position, Quaternion.identity);
            this.gameObject.SetActive(false);
            AudioController.Play("CoinReceivedSound");
            GameController.coinReceivedEvent.Invoke();
        }
    }
}
