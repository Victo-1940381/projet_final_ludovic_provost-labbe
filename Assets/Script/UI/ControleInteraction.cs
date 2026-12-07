using UnityEngine;
using UnityEngine.UI;
///code repris du projet demo-rpg
///https://github.com/Cours-Alexandre-Ouellet/demo-rpg.git
public class ControleInteraction : MonoBehaviour
{

    /// <summary>
    /// Le contrôle d'interaction
    /// </summary>
    private static ControleInteraction instance;

    /// <summary>
    /// Accesseur de l'instance unique du contrôle d'interaction
    /// </summary>
    public static ControleInteraction Instance => instance;

    [SerializeField, Tooltip("GameObject qui affiche le visuel du contrôle.")]
    private GameObject visuelControle;

    [SerializeField, Tooltip("L'image affichant la progression de l'interaction")]
    private Image progression;

    public void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }


    /// <summary>
    /// Affiche ou masque le contrôle d'interaction
    /// </summary>
    /// <param name="visible">Est-ce que le contrôle doit être visible</param>
    public void SetVisible(bool visible)
    {
        visuelControle.SetActive(visible);
    }

    /// <summary>
    /// Affiche la valeur de la progression
    /// </summary>
    /// <param name="valeur">La valeur de progression normalisée entre 0 et 1.</param>
    public void AfficherValeur(float valeur)
    {
        progression.fillAmount = Mathf.Clamp01(valeur);
    }

}
