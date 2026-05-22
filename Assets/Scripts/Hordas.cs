using UnityEngine;
using Photon.Pun;
using System.Collections;

public class Hordas : MonoBehaviour
{
    public string nombrePrefabEnemigo = "ZombieMale";
    public Transform[] puntosDeSpawn;
    public int enemigosVivos = 0;
    public int numRonda = 0;
    public PhotonView pv;

    // ESTADO
    private bool hordaActiva = false;
    private bool preparandoRonda = false;

    void Start()
    {
        // inicio
        if (pv == null) pv = GetComponent<PhotonView>();

        // puntos de emision
        GameObject contenedorPuntos = GameObject.Find("Puntos Emision");

        if (contenedorPuntos != null)
        {
            puntosDeSpawn = new Transform[contenedorPuntos.transform.childCount];
            for (int i = 0; i < contenedorPuntos.transform.childCount; i++)
            {
                puntosDeSpawn[i] = contenedorPuntos.transform.GetChild(i);
            }
        }
    }

    void Update()
    {
        if (!PhotonNetwork.InRoom) return;

        if (!PhotonNetwork.OfflineMode && !PhotonNetwork.IsMasterClient) return;

        // numero de rondas
        if (numRonda == 0 && !preparandoRonda)
        {
            StartCoroutine(PrepararSiguienteRonda());
        }
        else if (numRonda > 0 && hordaActiva && enemigosVivos <= 0 && !preparandoRonda)
        {
            StartCoroutine(PrepararSiguienteRonda());
        }
    }

    IEnumerator PrepararSiguienteRonda()
    {
        preparandoRonda = true;
        hordaActiva = false;

        yield return new WaitForSeconds(3f);

        numRonda++;
        int cantidadASpawnear = numRonda * 2;

        Debug.Log("--- INICIANDO RONDA " + numRonda + " | " + cantidadASpawnear + " zombis ---");

        for (int i = 0; i < cantidadASpawnear; i++)
        {
            SpawnearEnemigo();
            yield return new WaitForSeconds(0.5f);
        }

        hordaActiva = true;
        preparandoRonda = false;
    }

    void SpawnearEnemigo()
    {
        if (puntosDeSpawn == null || puntosDeSpawn.Length == 0) return;

        int indiceAleatorio = Random.Range(0, puntosDeSpawn.Length);
        Transform puntoElegido = puntosDeSpawn[indiceAleatorio];

        if (puntoElegido == null) return;

        GameObject nuevoZombi = PhotonNetwork.Instantiate(nombrePrefabEnemigo, puntoElegido.position, puntoElegido.rotation);

        if (nuevoZombi != null)
        {
            IAEnemigo scriptIA = nuevoZombi.GetComponent<IAEnemigo>();
            if (scriptIA != null) scriptIA.hordas = this;
            enemigosVivos++;
        }
    }
}