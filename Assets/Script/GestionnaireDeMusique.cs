using UnityEngine;

public class GestionnaireDeMusique : MonoBehaviour
{
    [SerializeField, Tooltip("liste de musique:0:musique du jeu")]
    private AudioClip[] listeMusique;
    [SerializeField,Tooltip("audio souce des musique")]
    private AudioSource Source;

    public void JouerMusique(int numMusique)
    {
        Source.clip = listeMusique[numMusique];
        Source.loop = true;
        Source.Play();
    }
    public void ArreterMusique()
    {
        Source.Stop();
    }
}
