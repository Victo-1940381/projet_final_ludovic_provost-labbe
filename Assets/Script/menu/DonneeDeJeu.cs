using UnityEngine;

public class DonneeDeJeu : MonoBehaviour
{
    public static DonneeDeJeu InstanceData { get; private set; }

    public string NomJoueur { get; private set; }
    public void changerNom(string nom)
    {
        NomJoueur = nom;
        //Debug.Log($"nom du joueur(donneeDeJeu) {NomJoueur}");
    }
    private void Awake()
    {
        if(InstanceData !=null && InstanceData != this)
        {
            Destroy(gameObject);
            return;
        }
        InstanceData = this;
        DontDestroyOnLoad(gameObject);
    }
}
