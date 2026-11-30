using UnityEngine;
using TMPro;
public class FenetreVie : MonoBehaviour
{
    [SerializeField,Tooltip("textfield du nom du personnage")]
    private TextMeshProUGUI NomJoueur;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        NomJoueur.text = ControleurJeu.Instance.NomJoueur;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
