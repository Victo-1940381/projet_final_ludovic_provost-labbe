using UnityEngine;

public class Arme : MonoBehaviour
{
    private bool attaque;
    private float damage;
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
           
            ControleurJeu.Instance.Personnage.RecevoirDegat(damage);
                
            
            
        }
        if (other.tag == "Ennemi" && this.tag == "ArmePersonnage")
        {
           dejaToucher =true;
           other.GetComponent<Ennemi>().RecevoirDegat(damage);
                
            

        }
    }
    
    public void SetArme(bool attaquer,float dmg)
    {
        attaque = attaquer;
        damage = dmg;

        if (attaquer)
        {
            dejaToucher = false;
        }
    }
}
