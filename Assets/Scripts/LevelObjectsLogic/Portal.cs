using UnityEngine;

public class Portal : MonoBehaviour
{
    [SerializeField] private Portal connectedPortal;

    private bool active = true;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Ball" && active)
        {
            connectedPortal.DisablePortal();
            collision.gameObject.transform.position = connectedPortal.transform.position;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Ball")
            active = true;
    }

    public void DisablePortal() => active = false;
}
