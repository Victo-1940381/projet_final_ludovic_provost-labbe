using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Animator))]
public class Porte : MonoBehaviour
{
    [SerializeField,Tooltip("animator de la porte")]
    private Animator animPorte;
    [SerializeField,Tooltip("si la porte est ouverte au depart")]
    private bool estOuverteAuDepart;
    private string triggerOuvrir = "Ouvrir";
    private string triggerFermer = "Fermer";
    private string BoolEnnemiMort = "EnnemiMort";
    [field:SerializeField]
    public bool EstOuvert { get; private set; }
    private EtatPorte etatPrecedent;
    private EtatPorte etatSuivant;
    public bool ennemiMort {  get; private set; }
    [SerializeField]
    private UnityEvent PorteOuverte;
    [SerializeField]
    private UnityEvent PorteFermer;
    private void Awake()
    {
        ennemiMort=false;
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
        ennemiMort=true;
        animPorte.SetBool(BoolEnnemiMort, true);
    }
    public void FermerPorte()
    {
        PorteFermer?.Invoke();
        animPorte.ResetTrigger(triggerOuvrir);
        Debug.Log("fermeture de la porte");
        animPorte.SetTrigger(triggerFermer);
        
    }
    public void OuvrirPorte()
    {
        if (!ennemiMort)
        {
            return;
        }
        PorteOuverte?.Invoke();
        animPorte.ResetTrigger(triggerFermer);
        //Debug.Log("ouverture de la porte");
        animPorte.SetTrigger(triggerOuvrir);
        
    }

}
