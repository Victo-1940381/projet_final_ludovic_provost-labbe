using TMPro;
using UnityEngine;

public class GestionQuete : MonoBehaviour
{
    [SerializeField,Tooltip("le texte de l'objectif")]
    private TextMeshProUGUI texteObjectif;
    [SerializeField,Tooltip("la quete actuel")]
    private Quete queteActuel;
    private int nombreRequisActuel;
    private void Start()
    {
        AjouterObjectif(queteActuel);
    }
    public void AjouterObjectif(Quete nouvelleQuete)
    {
        queteActuel = nouvelleQuete;
        nombreRequisActuel = 0;
        mettreAJourUI();
    }
    public void AjouterProgres()
    {
        if (queteActuel == null || queteActuel.nombreRequis <= 0) return;
        nombreRequisActuel ++;
        mettreAJourUI();

        if(nombreRequisActuel >= queteActuel.nombreRequis)
        {
            TerminerQueteActuel();
        }
    }
    public void TerminerQueteActuel()
    {
        if (queteActuel == null) return;
        Quete prochaineQuete = queteActuel.ProchaineQuete;
        AjouterObjectif(prochaineQuete);
        if(prochaineQuete == null && texteObjectif != null)
        {
            texteObjectif.text = "gagner";
        }
    }
    private void mettreAJourUI()
    {
        if (texteObjectif == null) return;
        if (queteActuel == null)
        {
            texteObjectif.text = "gagner";
            return;
        }
        texteObjectif.text = queteActuel.nombreRequis > 0 ?
             $"{queteActuel.TexteObjectif} ({nombreRequisActuel}/ {queteActuel.nombreRequis})" :
              queteActuel.TexteObjectif;
    }
}
