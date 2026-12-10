using UnityEngine;
using UnityEngine.Events;

public class ZoneWin : MonoBehaviour
{
    [SerializeField,Tooltip("ce qui se passe quand on gagne")]
    private UnityEvent win;
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Personnage")
        {
            win?.Invoke();
        }
    }
}
