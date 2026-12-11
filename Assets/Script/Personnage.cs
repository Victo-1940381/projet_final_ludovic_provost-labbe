using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
public class Personnage : MonoBehaviour
{
    [SerializeField,Tooltip(" le Controle  de Interaction")]
    private ControleInteraction controleInteraction;
    private Rigidbody rb;
    [SerializeField, Tooltip("l'arme du personnage")]
    private Arme arme;
    [SerializeField,Tooltip("la barre de vie du personnage")]
    private BarreVie barreVie;
    private Animator personnageAnim;
    private Vector2 controleDeplacement;
    private float controleRotation;
    [SerializeField, Tooltip("la vitesse de rotation du personnage")]
    private float vitesseRotation;
    [SerializeField, Tooltip("la vitesse de déplacement du personnage")]
    private float vitesse;
    [SerializeField,Tooltip("delai de l'attaque")]
    private float TempsAttaque;
    [SerializeField, Tooltip("le nombre de degat du personnage")]
    private float degat;
    public bool AttaqueEnCours {  get; private set; }

    private bool enMarche;
    private bool enRotation;
    
    public bool EnDeplacement => enMarche || enRotation;

    public bool InteractionEnCours { get; private set; }
    private float tempsActivationObjet;
    /// <summary>
    /// code emprunter du projet demo-rpg
    /// https://github.com/Cours-Alexandre-Ouellet/demo-rpg
    /// </summary>
    private ZoneInteraction zoneInteraction;


    public ZoneInteraction ZoneInteraction
    {
        get => zoneInteraction;
        set
        {
            if (value != zoneInteraction)
            {
                zoneInteraction = value;
                ResetInteraction();
                controleInteraction.SetVisible(zoneInteraction != null);
            }
        }
    }
    /// <summary>
    /// fin du code emprunter
    /// </summary>
    private EtatPersonnage etatPrecedent;
    private EtatPersonnage etatSuivant;
    [SerializeField,Tooltip("le nombre de vie du personnage")]
    private float VieMax;
    private float vie;
    [SerializeField,Tooltip("mort du joueur")]
    private UnityEvent mort;
    private void Awake()
    {
        etatSuivant = new EtatAttente();
        personnageAnim = GetComponent<Animator>();
        vie = VieMax;
        barreVie.SetProgression(vie / VieMax);
        rb = GetComponent<Rigidbody>();
    }
    /// <summary>
    /// code provenant du projet Demo-rpg de Automne 2025
    /// https://github.com/Cours-Alexandre-Ouellet/demo-rpg
    /// </summary>
    public void OnDeplacement(InputAction.CallbackContext context)
    {
        controleDeplacement = context.ReadValue<Vector2>();
        
        enMarche = controleDeplacement.sqrMagnitude > 0.01f;

    }
    public void DemarrerDeplacement()
    {
        personnageAnim.SetBool("Marcher", true);
    }
    public void ArreterDeplacement()
    {
        personnageAnim.SetBool("Marcher", false);
    }
    /// <summary>
    /// code provenant du projet Demo-rpg de Automne 2025
    /// https://github.com/Cours-Alexandre-Ouellet/demo-rpg
    /// </summary>
    public void OnRotation(InputAction.CallbackContext context)
    {
        controleRotation = context.ReadValue<float>();

        enRotation = !Mathf.Approximately(controleRotation, 0.0f);
    }
    void FixedUpdate()
    {
        if (etatPrecedent != etatSuivant)
        {
            etatSuivant.EntrerEtat(this);
        }
        etatPrecedent = etatSuivant;
        etatSuivant = etatSuivant.ExecuterEtat(this);

        if (etatPrecedent != etatSuivant)
        {
            etatPrecedent.SortirEtat(this);
        }
    }
    //private void OnCollisionEnter(Collision other)
    //{
    //    if(other.gameObject.tag != "sol")
    //    {
    //        Debug.Log("Collision avec : " + other.gameObject.name);
    //    }
       
    //}
    public void OnAttaque(InputAction.CallbackContext context)
    {
        //Debug.Log("entrer de la methode on attaque");
        if (context.performed)
        {
            AttaqueEnCours = true;
        }
    }
    public void OnInteraction(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            InteractionEnCours = true;
        }
        if(context.canceled && InteractionEnCours)
        {
            InteractionEnCours = false;
        }
    }
    public void Attaquer()
    {
        //Debug.Log("entrer dans la methode attaquer");
        StartCoroutine(CoroutineDeAttaque());
    }

    public IEnumerator CoroutineDeAttaque()
    {
        arme.SetArme(AttaqueEnCours, degat);
        //Debug.Log("entrer dans la coroutine d'attaque");
        personnageAnim.SetTrigger("Attaquer");

        yield return new WaitForSeconds(TempsAttaque);
        AttaqueEnCours = false;
    }
    public void ResetInteraction()
    {
        tempsActivationObjet = 0.0f;
        controleInteraction.AfficherValeur(tempsActivationObjet);
    }
   public void RecevoirDegat(float NombreDegat)
    {
        if (vie <= 0) return;
        vie -= NombreDegat;
        barreVie.SetProgression(vie / VieMax);
        if(vie<= 0)
        {
            mort.Invoke();
        }
    }
    public void Deplacer()
    {
        Vector3 direction = rb.rotation * new Vector3(controleDeplacement.x, 0.0f, controleDeplacement.y);


        if (direction.sqrMagnitude > 0.001f)
        {
            Vector3 nouvellePos = rb.position + direction.normalized * vitesse * Time.fixedDeltaTime;
            rb.MovePosition(nouvellePos);
        }

        if (!Mathf.Approximately(controleRotation, 0.0f))
        {
            Quaternion deltaRot = Quaternion.Euler(0.0f, controleRotation * vitesseRotation * Time.fixedDeltaTime, 0.0f);
            rb.MoveRotation(rb.rotation * deltaRot);
        }
    }
    public void IncrementerInteraction()
    {
        if(ZoneInteraction != null)
        {
            tempsActivationObjet += Time.deltaTime;
            controleInteraction.AfficherValeur(tempsActivationObjet / ZoneInteraction.DureeInteraction);
            if(tempsActivationObjet > ZoneInteraction.DureeInteraction)
            {
                ZoneInteraction.Objet.CompleterInteraction();
                ZoneInteraction = null;
                InteractionEnCours = false;
            }
        }
    }
}
