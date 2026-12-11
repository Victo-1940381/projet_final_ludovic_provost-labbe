using UnityEngine;

public class ZoneTriggerQuete : MonoBehaviour
{
    [SerializeField,Tooltip("Gestion quete")]
    private GestionQuete gestionQuete;
    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Personnage")
        {
            gestionQuete.TerminerQueteActuel();
            this.gameObject.GetComponent<BoxCollider>().enabled = false;
        }
        
    }
}
