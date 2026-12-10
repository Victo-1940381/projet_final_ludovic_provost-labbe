using UnityEngine;

public class FenetreMenuSon : MonoBehaviour
{
    [SerializeField,Tooltip("animator de la fenetre")]
    private Animator anim;
    public void Ouvrir()
    {
        anim.SetBool("EstOuvert", true);
        ControleurJeu.Instance.controle.actions.FindActionMap("player").Disable();
        ControleurJeu.Instance.PauserJeu();

    }
    public void Fermer()
    {
        anim.SetBool("EstOuvert", false);
        ControleurJeu.Instance.controle.actions.FindActionMap("player").Enable();
        ControleurJeu.Instance.ReprendreJeu();
    }
}
