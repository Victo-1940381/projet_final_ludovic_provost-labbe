using UnityEngine;

public class ControleurJeu : MonoBehaviour
{
    public static ControleurJeu Instance { get; private set; }
    public string NomJoueur {  get; private set; }
    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }else
        {
            Destroy(gameObject);
        }
     
    }
    private void Start()
    {
        NomJoueur = DonneeDeJeu.InstanceData.NomJoueur;
        //Debug.Log($"nom du joueur (controleurJeu) {NomJoueur}");
    }

}
