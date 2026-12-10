using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class ControleSon : MonoBehaviour
{

    [SerializeField,Tooltip("audiomixer de la scene")]
    private AudioMixer audioMixer;
    [SerializeField,Tooltip("le slider du volume")]
    private Slider sliderSon;
    private void Start()
    {
        audioMixer.GetFloat("VolumeMaster", out float valeur);
        sliderSon.value = Mathf.Pow(10f, valeur/20f);
    }
    public void changementSon()
    {
        float val = sliderSon.value > 0.0001f ? Mathf.Log10(sliderSon.value) * 20f : -80f;
        audioMixer.SetFloat("VolumeMaster", val);
    }
}
