using UnityEngine;
using UnityEngine.AI;
using Photon.Pun;

public class IAEnemigo : MonoBehaviour
{
    [Header("COMPONENTES")]
    public NavMeshAgent agente;
    public Transform objetivo;
    public Hordas hordas;
    public PhotonView pvEnemigo;
    public Animator anim;

    [Header("ESTADÍSTICAS")]
    public int vidaEnemigo = 100;
    private bool yaMurio = false;

    [Header("ATAQUE")]
    public float distanciaAtaque = 2.0f;
    public float tiempoEntreAtaques = 1.5f;
    public int dañoZombi = 10;
    private float tiempoUltimoAtaque;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        if (pvEnemigo == null) pvEnemigo = GetComponent<PhotonView>();
        anim = GetComponent<Animator>();

        if (hordas == null) hordas = FindAnyObjectByType<Hordas>();

        BuscarObjetivo();
    }

    void Update()
    {
        if (PhotonNetwork.InRoom && !PhotonNetwork.IsMasterClient) return;
        if (yaMurio) return;

        if (objetivo == null)
        {
            BuscarObjetivo();
            if (anim != null) anim.SetBool("corriendo", false);
        }
        else
        {
            float distanciaAlJugador = Vector3.Distance(transform.position, objetivo.position);

            // NAVEGACIÓN Y ATAQUE
            if (agente.isOnNavMesh && agente.isActiveAndEnabled)
            {
                if (distanciaAlJugador <= distanciaAtaque)
                {
                    // ATAQUE
                    agente.isStopped = true;

                    if (anim != null)
                    {
                        anim.SetBool("corriendo", false);
                        anim.SetBool("atacando", true);
                    }

                    if (Time.time >= tiempoUltimoAtaque + tiempoEntreAtaques)
                    {
                        AtacarJugador();
                        tiempoUltimoAtaque = Time.time;
                    }
                }
                else
                {
                    // PERSECUCIÓN
                    agente.isStopped = false;
                    agente.SetDestination(objetivo.position);

                    if (anim != null)
                    {
                        anim.SetBool("atacando", false);
                        anim.SetBool("corriendo", true);
                    }
                }
            }
        }
    }

    void AtacarJugador()
    {
        transform.LookAt(new Vector3(objetivo.position.x, transform.position.y, objetivo.position.z));

        PhotonView pvJugador = objetivo.GetComponent<PhotonView>();
        if (pvJugador != null)
        {
            pvJugador.RPC("TomarDaño", RpcTarget.All, dañoZombi);
        }
    }

    void BuscarObjetivo()
    {
        GameObject[] jugadores = GameObject.FindGameObjectsWithTag("Player");

        if (jugadores.Length > 0)
        {
            float distanciaMasCorta = Mathf.Infinity;
            Transform jugadorMasCercano = null;

            foreach (GameObject jugador in jugadores)
            {
                float distancia = Vector3.Distance(transform.position, jugador.transform.position);
                if (distancia < distanciaMasCorta)
                {
                    distanciaMasCorta = distancia;
                    jugadorMasCercano = jugador.transform;
                }
            }
            objetivo = jugadorMasCercano;
        }
    }

    public void TomarDaño(int daño)
    {
        if (yaMurio) return;
        pvEnemigo.RPC("AplicarDano", RpcTarget.All, daño, pvEnemigo.ViewID);
    }

    [PunRPC]
    public void AplicarDano(int daño, int viewID)
    {
        // MUERTE
        if (pvEnemigo.ViewID == viewID && !yaMurio)
        {
            vidaEnemigo -= daño;

            if (vidaEnemigo <= 0)
            {
                yaMurio = true;

                if (PhotonNetwork.IsMasterClient)
                {
                    if (hordas == null) hordas = FindAnyObjectByType<Hordas>();
                    if (hordas != null) hordas.enemigosVivos--;
                }

                Destroy(gameObject);
            }
        }
    }
}