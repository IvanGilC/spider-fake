using UnityEngine;

public class ZonaActivacionAtaque : MonoBehaviour
{
    [SerializeField] private VenomControler controlador;
    [SerializeField] private int indiceAtaque;

    private void OnTriggerStay2D(Collider2D otro)
    {
        if (!otro.CompareTag("Player"))
            return;

        if (controlador != null)
            controlador.IntentarActivarAtaque(indiceAtaque);
    }
}