using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine.UI;
using Photon.Pun;

public class Navegacion : MonoBehaviour
{
    public string nombreArchivo = "JuegoGuardado";
    public string nombreDirectorio = "Partidas";
    public GameData datosJuego;

    // DATOS JUGADOR
    public static string nombreJugador = "";
    public InputField entradaNombre;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (PhotonNetwork.IsConnected)
        {
            PhotonNetwork.LeaveRoom();
            PhotonNetwork.Disconnect();
        }
    }

    private void Start()
    {
        // gUARDADO
        if (!Directory.Exists(nombreDirectorio))
        {
            Directory.CreateDirectory(nombreDirectorio);
            BinaryFormatter formatter = new BinaryFormatter();
            FileStream saveFile = File.Create(nombreDirectorio + "/" + nombreArchivo + ".bin");
            formatter.Serialize(saveFile, datosJuego);
            saveFile.Close();
        }
    }

    private void RegistrarNombre()
    {
        // NOMBRE
        if (entradaNombre != null)
        {
            nombreJugador = entradaNombre.text;
        }
        else
        {
            GameObject inputObj = GameObject.Find("txtNombre");
            if (inputObj != null) nombreJugador = inputObj.GetComponent<InputField>().text;
        }

        if (string.IsNullOrEmpty(nombreJugador))
        {
            nombreJugador = "Soldado_" + Random.Range(100, 999); // SIN NOMBRE
        }
    }

    public void IrJuegoSinglePlayer()
    {
        // MODO SINGLE PLAYER
        RegistrarNombre();

        if (PhotonNetwork.IsConnected)
        {
            PhotonNetwork.Disconnect();
        }

        SceneManager.LoadScene("Scene_A");
    }

    public void IrJuegoMultijugador()
    {
        // MODO ONLINE
        RegistrarNombre();
        PhotonNetwork.NickName = nombreJugador;

        NetworkManager nm = FindObjectOfType<NetworkManager>();
        if (nm != null)
        {
            nm.EncuentraPartida();
        }
    }
}