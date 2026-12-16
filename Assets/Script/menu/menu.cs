using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
public class menu : MonoBehaviour
{
    [SerializeField,Tooltip("input field du nom ")]
    private TMP_InputField nom;
    
    public void CommencerJeux()
    {
        string nomJoueurEntree = nom != null ? nom.text.Trim() : "";
        if (!string.IsNullOrEmpty(nomJoueurEntree))
        {
            DonneeDeJeu.InstanceData.ChangerNom(nomJoueurEntree);
        }
        else
        {
            DonneeDeJeu.InstanceData.ChangerNom("Joueur");
        }
       // Debug.Log($"nom du joueur(menu) {nomJoueurEntree}");
        SceneManager.LoadScene("Jeux");
    }
}
