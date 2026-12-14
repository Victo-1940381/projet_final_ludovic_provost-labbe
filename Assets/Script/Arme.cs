using UnityEngine;

public class Arme : MonoBehaviour
{
    private bool attaque;
    private float DMG;
    private bool dejaToucher;
    private void Start()
    {
        attaque = false;
        dejaToucher = false;
    }
    private void OnTriggerEnter(Collider other)
    {
       if(!attaque || dejaToucher) { return; }

        if (other.tag == "Personnage" && this.tag == "ArmeEnnemi")
        {
           dejaToucher =true;
           
            ControleurJeu.Instance.Personnage.RecevoirDegat(DMG);
                
            
            
        }
        if (other.tag == "Ennemi" && this.tag == "ArmePersonnage")
        {
           dejaToucher =true;
           other.GetComponent<Ennemi>().RecevoirDegat(DMG);
                
            

        }
    }
    
    public void SetArme(bool attaquer,float dmg)
    {
        attaque = attaquer;
        DMG = dmg;

        if (attaquer)
        {
            dejaToucher = false;
        }
    }
}
