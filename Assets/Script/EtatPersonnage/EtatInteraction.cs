using UnityEngine;
/// <summary>
/// code emprunter du projet demo-rpg
/// https://github.com/Cours-Alexandre-Ouellet/demo-rpg
/// </summary>
public class EtatInteraction : EtatPersonnage
{
    public override EtatPersonnage ExecuterEtat(Personnage personnage)
    {
        if (personnage.InteractionEnCours)
        {
            personnage.IncrementerInteraction();
            return this;
        }
        return new EtatAttente();
    }
    public override void SortirEtat(Personnage personnage)
    {
        base.SortirEtat(personnage);
        personnage.ResetInteraction();
    }
}

