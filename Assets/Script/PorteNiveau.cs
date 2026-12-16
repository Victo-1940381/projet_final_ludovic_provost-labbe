using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Animator))]
public class Porte : MonoBehaviour
{
    [SerializeField,Tooltip("animator de la porte")]
    private Animator animPorte;
    [SerializeField,Tooltip("si la porte est ouverte au depart")]
    private bool estOuverteAuDepart;
    private string triggerOuvrir;
    private string triggerFermer;
    private string boolEnnemiMort;
    [field:SerializeField]
    public bool EstOuvert { get; private set; }
    private EtatPorte etatPrecedent;
    private EtatPorte etatSuivant;
    public bool EnnemisMort {  get; private set; }
    [SerializeField]
    private UnityEvent porteOuverte;
    [SerializeField]
    private UnityEvent porteFermer;
    private void Awake()
    {
        triggerFermer = "Fermer";
        triggerOuvrir = "Ouvrir";
        boolEnnemiMort = "EnnemiMort";
        EnnemisMort =false;
        EstOuvert = estOuverteAuDepart;
        etatSuivant = EstOuvert ? new EtatPorteOuverte() : new EtatPorteFermee();
        etatPrecedent = etatSuivant;
    }
    private void FixedUpdate()
    {
        if (etatPrecedent != etatSuivant)
        {
            etatSuivant.EntrerEtat(this);
        }
        etatPrecedent = etatSuivant;
        etatSuivant = etatSuivant.ExecuterEtat(this);

        if (etatPrecedent != etatSuivant)
        {
            etatPrecedent.SortirEtat(this);
        }
    }
    public void DemanderFermeture()
    {
        EstOuvert = false;
    }
    public void DemanderOuverture()
    {
        EstOuvert = true;
    }
    public void EnnemiMort()
    {
        EnnemisMort=true;
        animPorte.SetBool(boolEnnemiMort, true);
    }
    public void FermerPorte()
    {
        porteFermer?.Invoke();
        animPorte.ResetTrigger(triggerOuvrir);
        Debug.Log("fermeture de la porte");
        animPorte.SetTrigger(triggerFermer);
        
    }
    public void OuvrirPorte()
    {
        if (!EnnemisMort)
        {
            return;
        }
        porteOuverte?.Invoke();
        animPorte.ResetTrigger(triggerFermer);
        //Debug.Log("ouverture de la porte");
        animPorte.SetTrigger(triggerOuvrir);
        
    }

}
