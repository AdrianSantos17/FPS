using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;

public class ManagerCuarto : MonoBehaviour
{
    public static ManagerCuarto instanciaCompartida;

    private void Awake()
    {
        if (instanciaCompartida == null)
        {
            instanciaCompartida = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ESCENA
    private void OnEnable() { SceneManager.sceneLoaded += OnSceneLoaded; }
    private void OnDisable() { SceneManager.sceneLoaded -= OnSceneLoaded; }

    private void OnSceneLoaded(Scene escena, LoadSceneMode modo)
    {
        if (GameObject.FindGameObjectWithTag("Player") != null)
        {
            Debug.Log("Jugador manual detectado en la escena. Abortando creación fantasma.");
            return;
        }

        //  SINGLE PLAYER
        if (PhotonNetwork.OfflineMode) return;

        //  MULTIJUGADOR
        if (PhotonNetwork.InRoom)
        {
            Vector3 posicionAparicion = new Vector3(455.5f, 29f, 148f);
            GameObject instanciaPlayer = PhotonNetwork.Instantiate("PlayerOnline", posicionAparicion, Quaternion.identity);
            instanciaPlayer.name = "PlayerOnline_Net_" + PhotonNetwork.CurrentRoom.PlayerCount;
        }
    }
}