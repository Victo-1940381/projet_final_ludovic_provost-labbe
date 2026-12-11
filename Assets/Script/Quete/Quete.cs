using UnityEngine;

[CreateAssetMenu(fileName = "Quete", menuName = "Quetes/Quete")]
public class Quete : ScriptableObject
{
    [field:SerializeField,Tooltip("le texte de l'objectif")]
    public string TexteObjectif { get; private set; }
    [field:SerializeField, Tooltip("le nombre requis pour terminer la quete (0 si pas requis)")]

    public int nombreRequis {  get; private set; }
    [field:SerializeField, Tooltip("la prochaine quete")]
    public Quete ProchaineQuete {  get; private set; }
}
