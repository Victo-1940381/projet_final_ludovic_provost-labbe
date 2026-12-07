using UnityEngine;

/// <summary>
/// code emprunter du projet demo-rpg
/// https://github.com/Cours-Alexandre-Ouellet/demo-rpg
/// </summary>
public class ZoneInteraction : MonoBehaviour
{
    [field:SerializeField,Tooltip("objet avec lequel la zone interagit")]
    public ObjetInteractif Objet {  get; private set; }
    

    [field:SerializeField,Tooltip("la duree de l'interaction")]
    public float DureeInteraction {  get; private set; }

    public void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Personnage personnage) && Objet != null && !Objet.interactionDejaFini)
        {
            personnage.ZoneInteraction = this;
        }
    }
    public void OnTriggerExit(Collider other)
    {
        if(other.TryGetComponent(out Personnage personnage) && personnage.ZoneInteraction == this)
        {
            personnage.ZoneInteraction = null;
        }
    }
}
