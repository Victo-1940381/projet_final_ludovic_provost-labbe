using UnityEngine;

public class Arme : MonoBehaviour
{
    private bool attaque;
    private float DMG;
    private void Start()
    {
        attaque = false;
    }
    private void OnTriggerEnter(Collider other)
    {

        if (other.tag == "Personnage" && this.tag == "Ennemi")
        {
            if (attaque)
            {
                other.GetComponent<Personnage>().RecevoirDegat(DMG);
                attaque =false;
            }
            
        }
        if (other.tag == "Ennemi" && this.tag == "Personnage")
        {
            if (attaque)
            {
                other.GetComponent<Ennemi>().RecevoirDegat(DMG);
                attaque = false;
            }

        }
    }
    public void SetArme(bool attaquer,float dmg)
    {
        attaque = attaquer;
        DMG = dmg;
    }
}
