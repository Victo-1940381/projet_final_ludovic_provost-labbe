using UnityEngine;

public class GestionnaireDeSFX : MonoBehaviour
{
    [SerializeField, Tooltip("liste de sfx:0:ouvrir gate en metal" +
        "1:fermer gate en metal")]
    private AudioClip[] listeSfx;
    [SerializeField, Tooltip("audio souce des sfx")]
    private AudioSource source;

    public void JouerSfx(int numSfx)
    {
        source.clip = listeSfx[numSfx];
        source.loop = false;
        source.Play();
    }
    public void ArreterSfx()
    {
        source.Stop();
    }
}
