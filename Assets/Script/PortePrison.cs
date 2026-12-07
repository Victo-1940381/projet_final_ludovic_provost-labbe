using System.Collections;
using UnityEngine;
[RequireComponent(typeof(Animator))]
public class PortePrison : MonoBehaviour
{
    [SerializeField, Tooltip("animator de la porte de prison")]
    private Animator animPorte;
    [SerializeField,Tooltip("le personnage")]
    private Personnage personnage;
    [SerializeField]
    private BoxCollider ZonePorteInteraction;
    private string triggerOuvrir = "Ouvrir";
    private string boolCle = "Cle";
    private bool cle;
    [SerializeField,Tooltip("gameobject du message temporaire")]
    private GameObject Message;

    private void Awake()
    {
        cle = false;

    }
    public void RamasserCle()
    {
        cle = true;
        animPorte.SetBool(boolCle, true);
    }
    private IEnumerator CoroutineMessage()
    {
        Message.SetActive(true);
        yield return new WaitForSeconds(20);
        Message.SetActive(false);
    }
    public void OuvrirPorte()
    {
        if (cle)
        {
            animPorte.SetTrigger(triggerOuvrir);
            personnage.ZoneInteraction = null;
            ZonePorteInteraction.enabled = false;
        }
        else
        {
            StartCoroutine(CoroutineMessage());
            
        }
    }

}
