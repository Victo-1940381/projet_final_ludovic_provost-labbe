using TMPro;
using UnityEngine;

public class Cle : MonoBehaviour
{
    [SerializeField,Tooltip("licone de la cle dans la fenetre de vie")]
    private GameObject CleUI;
    private int nbString;
    [SerializeField,Tooltip("box collider de la zone interaction de la cle")]
    private BoxCollider zoneCleInteraction;
      [SerializeField,Tooltip("le personnage")]
    private Personnage personnage;
    
   public void RammasserCle()
    {
        CleUI.SetActive(true);
        gameObject.SetActive(false);
        personnage.ZoneInteraction = null;
        zoneCleInteraction.enabled = false;
        
    }
}
