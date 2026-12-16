using NUnit.Framework;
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
    private BoxCollider zonePorteInteraction;
    private string triggerOuvrir;
    private string boolCle;
    private bool cle;
    [SerializeField,Tooltip("animator du message temporaire")]
    private Animator message;
    [SerializeField,Tooltip("le game object de icone de cle dans ui")]
    private GameObject cleUi;
    private void Awake()
    {
        cle = false;
        triggerOuvrir = "Ouvrir";
        boolCle = "Cle";
    }
    public void RamasserCle()
    {
        cle = true;
        animPorte.SetBool(boolCle, true);
    }
    private IEnumerator CoroutineMessage()
    {
        message.SetBool("EstOuvert", true);
        yield return new WaitForSeconds(3);
        message.SetBool("EstOuvert", false);
    }
    public void OuvrirPorte()
    {
        if (cle)
        {

            animPorte.SetTrigger(triggerOuvrir);
            cleUi.SetActive(false);
            personnage.ZoneInteraction = null;
            zonePorteInteraction.enabled = false;
        }
        else
        {
            StartCoroutine(CoroutineMessage());
            
        }
    }

}
