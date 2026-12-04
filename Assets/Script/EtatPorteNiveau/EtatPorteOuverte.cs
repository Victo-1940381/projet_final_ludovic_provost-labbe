using UnityEngine;

public class EtatPorteOuverte : EtatPorte
{

    public override void EntrerEtat(Porte porte)
    {
        base.EntrerEtat(porte);
        //if(porte.gameObject.name == "porte zone 3")
        //{
        //    Debug.Log("entre dans etat de porte ouverte");
        //}
        
        porte.OuvrirPorte();
    }
    public override EtatPorte ExecuterEtat(Porte porte)
    {
        if (!porte.EstOuvert)
        {
            return new EtatPorteFermee();
        }
        //if (porte.gameObject.name == "porte zone 3")
        //{
        //    Debug.Log("executution de letat porte ouverte");
        //}
        
        return this;
    }
}
