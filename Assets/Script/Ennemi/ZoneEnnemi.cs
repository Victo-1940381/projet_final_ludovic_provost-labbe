using UnityEngine;
using UnityEngine.Events;

public class ZoneEnnemi : MonoBehaviour
{
    [SerializeField,Tooltip("quete associer a cet zone")]
    private Quete queteDeLaZone;
    [SerializeField,Tooltip("quand tout les ennemi sont morts")]
    private UnityEvent toutEnnemiMort;
   
    private int ennemi;
    private void Start()
    {
        ennemi = 0;
    }

    public void AjouterEnnemi()
    {
        ennemi++;
        if (ennemi>= queteDeLaZone.nombreRequis)
        {
            toutEnnemiMort.Invoke();
        }
    }
}
