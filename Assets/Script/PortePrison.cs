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
    private BoxCollider ZonePorteInteraction;
    private string triggerOuvrir = "Ouvrir";
    private string boolCle = "Cle";
    private bool cle;
    [SerializeField,Tooltip("animator du message temporaire")]
    private Animator Message;
    [SerializeField,Tooltip("le game object de icone de cle dans ui")]
    private GameObject CleUi;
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
        Message.SetBool("EstOuvert", true);
        yield return new WaitForSeconds(3);
        Message.SetBool("EstOuvert", false);
    }
    public void OuvrirPorte()
    {
        if (cle)
        {

            animPorte.SetTrigger(triggerOuvrir);
            CleUi.SetActive(false);
            personnage.ZoneInteraction = null;
            ZonePorteInteraction.enabled = false;
        }
        else
        {
            StartCoroutine(CoroutineMessage());
            
        }
    }

}
