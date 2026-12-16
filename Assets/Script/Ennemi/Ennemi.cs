using System.Collections;
using System.Reflection.Metadata.Ecma335;
using UnityEngine;
using UnityEngine.AI;
[RequireComponent(typeof(NavMeshAgent))]
public class Ennemi : MonoBehaviour
{
    [SerializeField,Tooltip("les donnee de l'ennemi")]
    private DonneeEnnemi donneeEnnemi;
    [SerializeField,Tooltip("la zone des ennemi")]
    private ZoneEnnemi zoneEnnemi;
    [SerializeField,Tooltip("la position du joueur")]
    private Transform Joueur;
    
    [SerializeField,Tooltip("le systeme de quetes")]
    private GestionQuete quetes;
    
    [SerializeField,Tooltip("le temps avant de faire disparaire lennemi")]
    private float tempsMort;
    private NavMeshAgent agent;
    private Animator anim;

    public Vector3 Destination {  get; private set; }

    public bool attaqueEnCours { get; private set; }
    [SerializeField, Tooltip("arme de l'ennemi")]
    private Arme arme;

    private float TempsAttendu;

    private float vie;
    [SerializeField,Tooltip("la barre de vie de l'ennemi")]
    private BarreVie barreVie;
    [SerializeField,Tooltip("la position initial de l'ennemi")]

    private Vector3 positionDepart;
    private bool attent;
    private bool mort;
    private float delaiAttente;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        attaqueEnCours = false;
        vie = donneeEnnemi.vieMax;
    }
    private void Start()
    {
        positionDepart = transform.position;
        DestinationRandom();
    }
    private void Update()
    {
        if (mort || vie <= 0) return;
        if (Joueur != null)
        {
            float distanceDuJoueur = Vector3.Distance(transform.position, Joueur.position);

            if(distanceDuJoueur <= donneeEnnemi.rayonPoursuite)
            {
                attent = false;
                AttquerOuPoursuitte(distanceDuJoueur);
                return;
            }
            else
            {
                patrouiller();
            }

        }
        
    }
    private void patrouiller()
    {
        if (attent)
        {
            agent.isStopped = true;
            Marcher(false);
            TempsAttendu += Time.deltaTime;

            if(TempsAttendu>= delaiAttente)
            {
                attent = false;
                DestinationRandom();
            }
            return;

        }
        agent.isStopped = false;
        Marcher(agent.velocity.sqrMagnitude > 0.05f || !agent.pathPending);
        if(!agent.pathPending && agent.remainingDistance <= Mathf.Max(agent.stoppingDistance, 1.0f))
        {
            attent = true;
            TempsAttendu = 0f;
            delaiAttente = Random.Range(donneeEnnemi.tempsAttenteMin, donneeEnnemi.tempsAttenteMax);
            Marcher(false);
        }
    }

    private void AttquerOuPoursuitte(float distanceDuJoueur)
    {
        if(distanceDuJoueur> donneeEnnemi.rayonAttaque)
        {
            if (attaqueEnCours) return;
            agent.isStopped = false;
            AjouterDestination(Joueur.position);
            Marcher(true);
        }
        else
        {
            agent.isStopped = true;
            Marcher(false);
            FaceACible(Joueur.position);
            if (!attaqueEnCours)
            {
                StartCoroutine(Attaquer());
            }
            
        }
    }
    private IEnumerator Attaquer()
    {
        attaqueEnCours = true;
        arme.SetArme(attaqueEnCours,donneeEnnemi.damage);
        anim.SetTrigger("Attaquer");
        yield return new WaitForSeconds(donneeEnnemi.delaiAttaque);
        arme.SetArme(false, 0f);
        attaqueEnCours = false;
    }
    private IEnumerator Mourir()
    {
        anim.SetTrigger("Mourir");
        quetes.AjouterProgres();
        zoneEnnemi.AjouterEnnemi();

        yield return new WaitForSeconds(tempsMort);
        Destroy(gameObject);
    }
    private void DestinationRandom()
    {
        Vector3 pointRandom = positionDepart + Random.insideUnitSphere * donneeEnnemi.rayonPatrouille;
        AjouterDestination(pointRandom);
        Marcher(true);
    }
    private void AjouterDestination(Vector3 cible)
    {
        if(NavMesh.SamplePosition(cible, out NavMeshHit hit, 100f, NavMesh.AllAreas))
        {
            Destination = hit.position;
            agent.SetDestination(Destination);
        }
    }
    private void FaceACible(Vector3 PositionCible)
    {
        Vector3 direction = (PositionCible - transform.position).normalized;
        direction.y = 0f;
        if(direction.sqrMagnitude > 0.001f)
        {
            Quaternion Rotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, Rotation, Time.deltaTime * 10f);
        }
    }
    private void Marcher(bool marcher)
    {
        anim.SetBool("Marcher", marcher);
    }
    public void RecevoirDegat(float nombreDegat)
    {
        if (mort || vie <= 0) return;
        vie -= nombreDegat;
        barreVie.SetProgression(vie / donneeEnnemi.vieMax);
        if (vie <= 0)
        {
            StartCoroutine(Mourir());
        }
    }
    private void OnDrawGizmosSelected()
    {
        //rayon patrouille
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, donneeEnnemi.rayonPatrouille);
        //rayon poursuite
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, donneeEnnemi.rayonPoursuite);
        //rayon attaque
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, donneeEnnemi.rayonAttaque);
    }


}
