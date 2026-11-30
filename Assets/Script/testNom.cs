using TMPro;
using UnityEngine;

public class testNom : MonoBehaviour
{
    [SerializeField,Tooltip("le texte du joueur a tester")]
    private TextMeshProUGUI nomJoueurUi;
    private void Start()
    {
        nomJoueurUi.text = ControleurJeu.Instance.NomJoueur;

    }
}
