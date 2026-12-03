using UnityEngine;

public class Porte : MonoBehaviour
{
    [SerializeField,Tooltip("animator de la porte")]
    private Animator animPorte;
    [SerializeField,Tooltip("si la porte est ouverte au depart")]
    private bool estOuverteAuDepart;
    private string triggerOuvrir = "Ouvrir";
    private string triggerFermer = "Fermer";
    public bool EstOuvert { get; private set; }
    private EtatPorte etatPrecedent;
    private EtatPorte etatSuivant;

    private void Awake()
    {
        EstOuvert = estOuverteAuDepart;
        etatSuivant = EstOuvert ? new EtatPorteOuverte() : new EtatPorteFermee();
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
}
