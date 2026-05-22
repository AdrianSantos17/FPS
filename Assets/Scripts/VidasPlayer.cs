using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Photon.Pun;

public class VidasPlayer : MonoBehaviour
{
    [Header("INTERFAZ")]
    public Image vidaPlayer;
    private float anchoVidasPlayer;
    public GameObject gameOver;
    public Text txtPuntos;
    public Text txtRecord;
    public Text nombreR;

    [Header("ESTADÍSTICAS")]
    public static int vida;
    private bool haMuerto;
    private const int vidasINI = 5;
    public static int puedePerderVida = 1;

    [Header("REFERENCIAS")]
    public GameObject fm;
    public PhotonView pv;

    void Start()
    {
        if (pv == null) pv = GetComponent<PhotonView>();

        if (!PhotonNetwork.IsConnected || pv.IsMine)
        {
            // UI
            GameObject canvasObj = GameObject.Find("Canvas");
            if (canvasObj != null)
            {
                Transform miCanvas = canvasObj.transform;
                vidaPlayer = miCanvas.Find("vidasplayer").GetComponent<Image>();
                gameOver = miCanvas.Find("gameOver").gameObject;
                txtPuntos = miCanvas.Find("Image/txtPuntos").GetComponent<Text>();
                txtRecord = miCanvas.Find("Image/txtRecord").GetComponent<Text>();
                nombreR = miCanvas.Find("Image/txtNombre").GetComponent<Text>();
            }

            fm = GameObject.Find("FileManager");

            if (vidaPlayer != null)
            {
                anchoVidasPlayer = vidaPlayer.GetComponent<RectTransform>().sizeDelta.x;
            }

            // REINICIO ESTADO
            haMuerto = false;
            vida = vidasINI;
            puedePerderVida = 1;

            if (gameOver != null) gameOver.SetActive(false);

            if (txtRecord != null) txtRecord.text = "Récord " + FileManager.record.ToString();
            if (nombreR != null) nombreR.text = FileManager.nombreR;
        }
    }

    private void Update()
    {
        // RECORD
        if ((!PhotonNetwork.IsConnected || pv.IsMine) && txtPuntos != null)
        {
            txtPuntos.text = "Puntos: " + ManagerDisparo.puntosPlayer.ToString();
        }
    }

    [PunRPC]
    public void TomarDaño(int daño)
    {
        if (PhotonNetwork.IsConnected && !pv.IsMine) return;

        // DAÑO JUGADOR
        if (vida > 0 && puedePerderVida == 1)
        {
            puedePerderVida = 0;
            vida -= daño;
            DibujaVida(vida);
            StartCoroutine(RecuperarVulnerabilidad());
        }

        // DISPARADOR
        if (vida <= 0 && !haMuerto)
        {
            haMuerto = true;

            if (ManagerDisparo.puntosPlayer > FileManager.record && fm != null)
            {
                fm.GetComponent<FileManager>().SaveToFile();
            }

            StartCoroutine(EjecutaMuerte());
        }
    }

    IEnumerator RecuperarVulnerabilidad()
    {
        // INVENSIBLE
        yield return new WaitForSeconds(1.5f);
        puedePerderVida = 1;
    }

    private void DibujaVida(int vida)
    {
        // BARRA VIDA
        if (vidaPlayer != null)
        {
            RectTransform transformaImagen = vidaPlayer.GetComponent<RectTransform>();
            float nuevoAncho = anchoVidasPlayer * (float)vida / (float)vidasINI;
            transformaImagen.sizeDelta = new Vector2(nuevoAncho, transformaImagen.sizeDelta.y);
        }
    }

    IEnumerator EjecutaMuerte()
    {
        // CAÍDA
        yield return new WaitForSeconds(2.0f);

        // GAME OVER
        if (gameOver != null) gameOver.SetActive(true);

        yield return new WaitForSeconds(5.0f);

        if (PhotonNetwork.IsConnected)
        {
            PhotonNetwork.LeaveRoom();
            PhotonNetwork.OfflineMode = false;
        }

        // ELIMINACIÓN JUGADOR
        Destroy(this.gameObject);

        // REGRESO MENÚ
        SceneManager.LoadScene("Menu");
    }
}