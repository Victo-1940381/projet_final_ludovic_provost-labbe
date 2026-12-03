using UnityEngine;

public abstract class EtatPorte
{
    public virtual void EntrerEtat(Porte porte)
    {
        Debug.Log($"Porte entre dans l'état {this.GetType().Name}");
    }
    public abstract EtatPorte ExecuterEtat(Porte porte);

    public virtual void SortirEtat(Porte porte)
    {
        Debug.Log($"Personnage sort de l'état {this.GetType().Name}");
    }

}
