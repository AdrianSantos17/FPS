using UnityEngine;
using Photon.Pun;
using Photon.Realtime;
using System.Collections; 
public class ManagerSinglePlayer : MonoBehaviourPunCallbacks
{
    [Header("Referencias de Escena")]
    public GameObject objetoHordas;

    void Start()
    {
        StartCoroutine(IniciarOfflineSeguro());
    }

    IEnumerator IniciarOfflineSeguro()
    {
        if (PhotonNetwork.IsConnected && !PhotonNetwork.OfflineMode)
        {
            Debug.Log("Desconectando de servidores multijugador...");
            PhotonNetwork.Disconnect();

            while (PhotonNetwork.IsConnected)
            {
                yield return null;
            }
        }

        //  OFFLINE
        Debug.Log("Red limpia. Iniciando Modo Offline...");
        PhotonNetwork.OfflineMode = true;
    }

    public override void OnConnectedToMaster()
    {
        // CREACIÓN SALA
        PhotonNetwork.CreateRoom("SoloRoom", new RoomOptions { MaxPlayers = 1 });
    }

    public override void OnJoinedRoom()
    {
        // CONFIGURACIÓN 
        Debug.Log("--- RED OFFLINE LISTA ---");

        // HORDAS
        if (objetoHordas != null)
        {
            objetoHordas.SetActive(true);
            Hordas scriptH = objetoHordas.GetComponent<Hordas>();
            if (scriptH != null) scriptH.enabled = true;
        }
    }
}