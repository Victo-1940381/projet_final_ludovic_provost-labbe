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
    private Transform joueur;
    
    [SerializeField,Tooltip("le systeme de quetes")]
    private GestionQuete quetes;
    
    [SerializeField,Tooltip("le temps avant de faire disparaire lennemi")]
    private float tempsMort;
    private NavMeshAgent agent;
    private Animator anim;

    public Vector3 Destination {  get; private set; }

    public bool AttaqueEnCours { get; private set; }
    [SerializeField, Tooltip("arme de l'ennemi")]
    private Arme arme;

    private float tempsAttendu;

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
        AttaqueEnCours = false;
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
        if (joueur != null)
        {
            float distanceDuJoueur = Vector3.Distance(transform.position, joueur.position);

            if(distanceDuJoueur <= donneeEnnemi.rayonPoursuite)
            {
                attent = false;
                AttquerOuPoursuitte(distanceDuJoueur);
                return;
            }
            else
            {
                Patrouiller();
            }

        }
        
    }
    private void Patrouiller()
    {
        if (attent)
        {
            agent.isStopped = true;
            Marcher(false);
            tempsAttendu += Time.deltaTime;

            if(tempsAttendu>= delaiAttente)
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
            tempsAttendu = 0f;
            delaiAttente = Random.Range(donneeEnnemi.tempsAttenteMin, donneeEnnemi.tempsAttenteMax);
            Marcher(false);
        }
    }

    private void AttquerOuPoursuitte(float distanceDuJoueur)
    {
        if(distanceDuJoueur> donneeEnnemi.rayonAttaque)
        {
            if (AttaqueEnCours) return;
            agent.isStopped = false;
            AjouterDestination(joueur.position);
            Marcher(true);
        }
        else
        {
            agent.isStopped = true;
            Marcher(false);
            FaceACible(joueur.position);
            if (!AttaqueEnCours)
            {
                StartCoroutine(Attaquer());
            }
            
        }
    }
    private IEnumerator Attaquer()
    {
        AttaqueEnCours = true;
        arme.SetArme(AttaqueEnCours,donneeEnnemi.damage);
        anim.SetTrigger("Attaquer");
        yield return new WaitForSeconds(donneeEnnemi.delaiAttaque);
        arme.SetArme(false, 0f);
        AttaqueEnCours = false;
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
    private void FaceACible(Vector3 positionCible)
    {
        Vector3 direction = (positionCible - transform.position).normalized;
        direction.y = 0f;
        if(direction.sqrMagnitude > 0.001f)
        {
            Quaternion rotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * 10f);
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
