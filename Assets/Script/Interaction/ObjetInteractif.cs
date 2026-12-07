using UnityEngine;
using UnityEngine.Events;

public class ObjetInteractif : MonoBehaviour
{
    [SerializeField,Tooltip("interaction que va produite le controle")]
    private UnityEvent interaction;
    
    public bool interactionDejaFini {  get; private set; }

    private void Awake()
    {
        interactionDejaFini = false;
    }
    public void CompleterInteraction()
    {
        if (interactionDejaFini)
        {
            return;
        }
        interaction?.Invoke();
        interactionDejaFini=true;

    }
}
