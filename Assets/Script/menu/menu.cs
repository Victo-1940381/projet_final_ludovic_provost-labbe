using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
public class menu : MonoBehaviour
{
    [SerializeField,Tooltip("input field du nom ")]
    private TMP_InputField Nom;
    
    public void CommencerJeux()
    {
        string nomJoueurEntree = Nom != null ? Nom.text.Trim() : "";
        if (!string.IsNullOrEmpty(nomJoueurEntree))
        {
            DonneeDeJeu.InstanceData.changerNom(nomJoueurEntree);
        }
        else
        {
            DonneeDeJeu.InstanceData.changerNom("Joueur");
        }
       // Debug.Log($"nom du joueur(menu) {nomJoueurEntree}");
        SceneManager.LoadScene("Jeux");
    }
}
