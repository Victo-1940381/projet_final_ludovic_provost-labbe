using UnityEngine;

public class GestionnaireDeMusique : MonoBehaviour
{
    [SerializeField, Tooltip("liste de musique:0:musique du jeu")]
    private AudioClip[] listeMusique;
    [SerializeField,Tooltip("audio souce des musique")]
    private AudioSource source;

    public void JouerMusique(int numMusique)
    {
        source.clip = listeMusique[numMusique];
        source.loop = true;
        source.Play();
    }
    public void ArreterMusique()
    {
        source.Stop();
    }
}
