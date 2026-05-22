using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine.UI;

public class NetworkManager : MonoBehaviourPunCallbacks
{
    public Button btnMultiPlayer;

    void Start()
    {
        // CONEXIÓN
        Debug.Log("Conectando al servidor...");
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("Master Server: OK. Uniéndose al Lobby...");
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        // INTERFAZ
        Debug.Log("Lobby: OK. Botón Multijugador activo.");
        if (btnMultiPlayer != null) btnMultiPlayer.interactable = true;
    }

    public void EncuentraPartida()
    {
        // BÚSQUEDA SALA
        Debug.Log("Buscando sala...");
        PhotonNetwork.JoinRandomRoom();
    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        // GESTIÓN DE SALAS
        Debug.Log("No hay salas. Creando nueva...");
        CreaCuarto();
    }

    private void CreaCuarto()
    {
        // CONFIGURACIÓN CUARTO
        int numCuarto = Random.Range(0, 99);
        RoomOptions opcionesSala = new RoomOptions()
        {
            IsVisible = true,
            IsOpen = true,
            MaxPlayers = 5,
            PublishUserId = true
        };

        PhotonNetwork.CreateRoom($"Cuarto_{numCuarto}", opcionesSala);
    }

    public override void OnJoinedRoom()
    {
        // CARGA DE NIVEL
        Debug.Log("Sala unida. Cargando nivel multijugador...");

        PhotonNetwork.LoadLevel("JuegoEnLinea");
    }
}