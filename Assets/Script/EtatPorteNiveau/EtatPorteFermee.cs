using UnityEngine;

public class EtatPorteFermee : EtatPorte
{
    public override void EntrerEtat(Porte porte)
    {
        base.EntrerEtat(porte);
        porte.FermerPorte();
    }
    public override EtatPorte ExecuterEtat(Porte porte)
    {
        if(porte.EstOuvert && porte.EnnemisMort)
        {
            return new EtatPorteOuverte();
        }
        return this;
    }
}