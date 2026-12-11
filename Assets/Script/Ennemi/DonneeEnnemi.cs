using UnityEngine;

[CreateAssetMenu(fileName = "DonneeEnnemi", menuName = "Ennemis/DonneeEnnemi")]
public class DonneeEnnemi : ScriptableObject
{
    [field:SerializeField, Tooltip("la vie max de lennemi")]
    public int vieMax { get; private set; }
    [field:SerializeField, Tooltip("la vitesse de l'ennemi")]
    public float vitesse {  get; private set; }

    [field:SerializeField,Tooltip("le rayon de poursuite")]
    public float rayonPoursuite { get; private set; }
    [field:SerializeField,Tooltip("le rayon d'attaque")]
    public float rayonAttaque { get; private set; }
    [field:SerializeField, Tooltip("le nombre de dommage ")]
    public float damage { get; private set; }
    [field:SerializeField,Tooltip("delai attaque")]
    public float delaiAttaque { get; private set; }
    [field:SerializeField,Tooltip("le rayon de patrouille")]
    public float rayonPatrouille { get; private set; }
    [field:SerializeField,Tooltip("le temps dattente minimum")]
    public float tempsAttenteMin { get; private set; }
    [field: SerializeField, Tooltip("le temps dattente maximum")]
    public float tempsAttenteMax { get; private set; }
}
