using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControleurJeu : MonoBehaviour
{
    public static ControleurJeu Instance { get; private set; }
    public string NomJoueur {  get; private set; }
    [field:SerializeField, Tooltip("le joueur")]
    public Personnage Personnage { get; private set; }
    [field:SerializeField, Tooltip("les controles")]
    public PlayerInput Controle {  get; private set; }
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
    public void PauserJeu()
    {
        Time.timeScale = 0.0f;
    }
    public void ReprendreJeu()
    {
        Time.timeScale = 1.0f;
    }

}
