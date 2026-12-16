using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class Cle : MonoBehaviour
{
    [SerializeField,Tooltip("licone de la cle dans la fenetre de vie")]
    private GameObject cleUI;
    [SerializeField,Tooltip("rammaser la cle")]
    private UnityEvent rammaserCle;
    private int nbString;
    [SerializeField,Tooltip("box collider de la zone interaction de la cle")]
    private BoxCollider zoneCleInteraction;
      [SerializeField,Tooltip("le personnage")]
    private Personnage personnage;
    
   public void RammasserCle()
    {
        cleUI.SetActive(true);
        gameObject.SetActive(false);
        rammaserCle.Invoke();
        personnage.ZoneInteraction = null;
        zoneCleInteraction.enabled = false;
        
    }
}
