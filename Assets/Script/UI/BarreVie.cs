using UnityEngine;
using UnityEngine.UI;

public class BarreVie : MonoBehaviour
{
    [SerializeField,Tooltip("image de l'interieur de la barre")]
    private Image barre;
    public void SetProgression(float progression)
    {
        progression = Mathf.Clamp01(progression);
        barre.fillAmount = progression;
    }
}
