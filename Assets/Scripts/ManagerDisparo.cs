using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

[RequireComponent(typeof(LineRenderer))]
public class ManagerDisparo : MonoBehaviour
{
    public Camera playerCamera;
    public Transform origenRayo;

    public GameObject objAK74u;
    public GameObject objAK74u_Assault;
    public GameObject objAK74u_Kobra;

    private Arma ak74u;
    private Arma ak74u_Assault;
    private Arma ak74u_Kobra;

    [SerializeField] private float rango;
    [SerializeField] private float frecuenciaDisparo;
    [SerializeField] private int dañoCausado;
    [SerializeField] private int capacidadArma;

    // Animaciones
    public float duracion = 0.1f;
    private float tiempoDisparo;
    private LineRenderer rayoLaser;
    public LayerMask lMask;
    public LayerMask otro;
    public ParticleSystem particulasDisparo;
    public GameObject impacto;

    // RECORD
    public static int puntosPlayer;
    public PhotonView pv;

    private void Awake()
    {
        rayoLaser = GetComponent<LineRenderer>();
        rayoLaser.enabled = false;
        puntosPlayer = 0;

        // estadisticas ARMAS
        ak74u = new Arma(25.0f, 0.3f, 25, 30);
        ak74u_Assault = new Arma(45.0f, 0.1f, 40, 45);
        ak74u_Kobra = new Arma(35.0f, 0.15f, 35, 25);
    }

    void Start()
    {
        if (pv == null) pv = GetComponent<PhotonView>();

        if (pv.ViewID == 0 || pv.IsMine)
        {
            if (playerCamera != null)
            {
                playerCamera.gameObject.SetActive(true);
                AudioListener listener = playerCamera.GetComponent<AudioListener>();
                if (listener != null) listener.enabled = true; // ¡Adiós error rojo!
            }
        }
        else
        {
            if (playerCamera != null)
            {
                playerCamera.gameObject.SetActive(false);
                AudioListener listener = playerCamera.GetComponent<AudioListener>();
                if (listener != null) listener.enabled = false;
            }
        }

        tiempoDisparo = frecuenciaDisparo;
        SeleccionarArma(1);
    }

    void Update()
    {
        if (pv.ViewID != 0 && !pv.IsMine) return;

        // SEGURIDAD MIRA
        if (!CharController_Motor.cursorBloqueado) return;

        // CAMBIO ARMA
        if (Input.GetKeyDown(KeyCode.Alpha1)) SeleccionarArma(1);
        else if (Input.GetKeyDown(KeyCode.Alpha2)) SeleccionarArma(2);
        else if (Input.GetKeyDown(KeyCode.Alpha3)) SeleccionarArma(3);

        // DISPARO
        if (Input.GetButton("Fire1") && Time.time > tiempoDisparo)
        {
            tiempoDisparo = Time.time + frecuenciaDisparo;
            Disparar();
        }
    }

    private void Disparar()
    {
        // EFECTOS DISPARO
        if (particulasDisparo != null) particulasDisparo.Play();
        rayoLaser.enabled = true;
        Vector3 origen = origenRayo.position;
        rayoLaser.SetPosition(0, origen);

        RaycastHit hit;

        // COLISIÓN
        if (Physics.Raycast(origen, playerCamera.transform.forward, out hit, rango, lMask))
        {
            rayoLaser.SetPosition(1, hit.point);

            if (impacto != null)
            {
                GameObject objImpacto = Instantiate(impacto, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(objImpacto, 1.2f);
            }

            // DETECCIÓN ENEMIGO
            IAEnemigo enemigo = hit.transform.GetComponent<IAEnemigo>();
            if (enemigo == null) enemigo = hit.transform.GetComponentInParent<IAEnemigo>();

            if (enemigo != null)
            {
                // RECORD
                if (enemigo.vidaEnemigo > 0 && enemigo.vidaEnemigo <= dañoCausado)
                {
                    puntosPlayer++;
                }

                enemigo.TomarDaño(dañoCausado);
            }
            // DESTRUIBLES
            else if (hit.transform.CompareTag("Destruible"))
            {
                Destroy(hit.transform.gameObject);
            }
        }
        else if (Physics.Raycast(origen, playerCamera.transform.forward, out hit, rango, otro))
        {
            // IMPACTO 
            rayoLaser.SetPosition(1, hit.point);
            if (impacto != null)
            {
                GameObject objImpacto = Instantiate(impacto, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(objImpacto, 1.2f);
            }

            if (hit.rigidbody != null) hit.rigidbody.AddForce(-hit.normal * 70.0f, ForceMode.Impulse);
        }
        else
        {
            rayoLaser.SetPosition(1, origen + (playerCamera.transform.forward * rango));
        }

        StartCoroutine(DisparoEfecto());
    }

    IEnumerator DisparoEfecto()
    {
        yield return new WaitForSeconds(duracion);
        rayoLaser.enabled = false;
    }

    public void SeleccionarArma(int tipo)
    {
        // VISUAL ARMA
        objAK74u.SetActive(false);
        objAK74u_Assault.SetActive(false);
        objAK74u_Kobra.SetActive(false);

        switch (tipo)
        {
            case 1:
                objAK74u.SetActive(true);
                ActualizarStats(ak74u);
                break;
            case 2:
                objAK74u_Assault.SetActive(true);
                ActualizarStats(ak74u_Assault);
                break;
            case 3:
                objAK74u_Kobra.SetActive(true);
                ActualizarStats(ak74u_Kobra);
                break;
        }
    }

    private void ActualizarStats(Arma a)
    {
        // ACTUALIZACIÓN ARMA
        rango = a.alcance;
        frecuenciaDisparo = a.frecuenciaDisparo;
        dañoCausado = a.dañoCausado;
        capacidadArma = a.capacidad;
    }
}