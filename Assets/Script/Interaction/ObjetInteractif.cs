using UnityEngine;
using UnityEngine.Events;

public class ObjetInteractif : MonoBehaviour
{
    [SerializeField,Tooltip("interaction que va produite le controle")]
    private UnityEvent interaction;
    
    public bool InteractionDejaFini {  get; private set; }

    private void Awake()
    {
        InteractionDejaFini = false;
    }
    public void CompleterInteraction()
    {
        if (InteractionDejaFini)
        {
            return;
        }
        interaction?.Invoke();
        InteractionDejaFini=true;

    }
}
