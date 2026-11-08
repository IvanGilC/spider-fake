using UnityEngine;

public class VenomContacto : MonoBehaviour
{
    private VenomControler venomControler;

    void Start()
    {
        venomControler = FindObjectOfType<VenomControler>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        IntentarDanar(collision);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        IntentarDanar(collision);
    }

    private void IntentarDanar(Collider2D collision)
    {
        if (venomControler == null)
        {
            return;
        }

        bool esJugador = collision.CompareTag("Player") ||
                         collision.transform.root.CompareTag("Player") ||
                         (collision.attachedRigidbody != null && collision.attachedRigidbody.CompareTag("Player"));

        if (esJugador)
        {
            venomControler.ReiniciarPelea();
        }
    }
}
