using UnityEngine;

public class GestionJeu : MonoBehaviour
{
    [SerializeField,Tooltip("animator de la fenete gagner")]
    private Animator fenetreWin;
    [SerializeField,Tooltip("animator de la fenetre perdu")]
    private Animator fenetreLose;
    private string boolAnim = "EstOuvert";
    public void gagner()
    {
        fenetreWin.SetBool(boolAnim, true);
        ControleurJeu.Instance.PauserJeu();
        
    }
    public void Perdre()
    {
        fenetreLose.SetBool(boolAnim, true);
        ControleurJeu.Instance.PauserJeu();
        

    }
}
