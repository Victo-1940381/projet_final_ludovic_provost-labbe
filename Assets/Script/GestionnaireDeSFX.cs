using UnityEngine;

public class GestionnaireDeSFX : MonoBehaviour
{
    [SerializeField, Tooltip("liste de sfx:0:ouvrir gate en metal" +
        "1:fermer gate en metal")]
    private AudioClip[] listeSfx;
    [SerializeField, Tooltip("audio souce des sfx")]
    private AudioSource Source;

    public void JouerSfx(int numSfx)
    {
        Source.clip = listeSfx[numSfx];
        Source.loop = false;
        Source.Play();
    }
    public void ArreterSfx()
    {
        Source.Stop();
    }
}
