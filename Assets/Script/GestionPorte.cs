using UnityEngine;
using UnityEngine.Events;

public class GestionPorte : MonoBehaviour
{
    [SerializeField,Tooltip("quands tu entre dans la zone")]
    private UnityEvent entrerDansZone;

    private void OnTriggerEnter(Collider other)
    {
        entrerDansZone.Invoke();
    }
}
