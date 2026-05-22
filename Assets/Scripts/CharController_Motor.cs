using UnityEngine;
using Photon.Pun;
using Unity.Cinemachine;

public class CharController_Motor : MonoBehaviour
{
    public float speed = 10.0f;
    public float sensitivity = 30.0f;
    public float jumpForce = 5.0f;
    public float WaterHeight = 15.5f;

    CharacterController character;
    public GameObject cam;
    [SerializeField] PhotonView pv;
    [SerializeField] CinemachineCamera vcam;

    float moveFB, moveLR;
    float rotX, rotY;
    float verticalVelocity;
    float gravity = -9.81f;

    // BLOQUEO DE MOUSE
    public static bool cursorBloqueado = true;

    void Start()
    {
        character = GetComponent<CharacterController>();
        if (pv == null) pv = GetComponent<PhotonView>();

        // REINICIO DE ESTADO
        cursorBloqueado = true;
        ActualizarEstadoMouse(true);

        // ANTICLONE
        if (PhotonNetwork.OfflineMode && !pv.IsMine)
        {
            Destroy(gameObject);
            return;
        }

        // CAMERA
        if (!PhotonNetwork.OfflineMode && PhotonNetwork.InRoom && !pv.IsMine)
        {
            if (cam != null) cam.SetActive(false);
        }
        else
        {
            if (cam != null) cam.SetActive(true);
            GameObject camObj = GameObject.Find("PlayerFollowCamera");
            if (camObj != null)
            {
                vcam = camObj.GetComponent<CinemachineCamera>();
                vcam.Target.TrackingTarget = transform;
            }
        }
    }

    void Update()
    {
        if (!PhotonNetwork.OfflineMode && PhotonNetwork.InRoom && !pv.IsMine) return;

        // CONTROL DE CURSOR (ESCAPE Y CLIC)
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            cursorBloqueado = !cursorBloqueado;
            ActualizarEstadoMouse(cursorBloqueado);
        }

        if (Input.GetMouseButtonDown(0) && !cursorBloqueado)
        {
            cursorBloqueado = true;
            ActualizarEstadoMouse(true);
            return;
        }

        if (!cursorBloqueado) return;

        // --- LÓGICA DE MOVIMIENTO RESTAURADA ---

        // INPUT MOVIMIENTO
        moveFB = Input.GetAxis("Horizontal") * speed;
        moveLR = Input.GetAxis("Vertical") * speed;
        rotX = Input.GetAxis("Mouse X") * sensitivity;
        rotY = Input.GetAxis("Mouse Y") * sensitivity;

        // SALTO Y GRAVEDAD
        if (character.isGrounded)
        {
            verticalVelocity = -0.5f;
            if (Input.GetKeyDown(KeyCode.Space)) verticalVelocity = jumpForce;
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        // MOVIMIENTO FINAL
        Vector3 movement = new Vector3(moveFB, 0, moveLR);
        movement = transform.rotation * movement;
        movement.y = verticalVelocity;

        character.Move(movement * Time.deltaTime);
    }

    private void LateUpdate()
    {
        if (!PhotonNetwork.OfflineMode && PhotonNetwork.InRoom && !pv.IsMine) return;

        // ROTACIÓN
        if (cursorBloqueado)
        {
            CameraRotation(cam, rotX, rotY);
        }

        if (vcam != null)
        {
            vcam.enabled = true;
            vcam.Priority = 21;
        }
    }

    void CameraRotation(GameObject camObj, float rotX, float rotY)
    {
        transform.Rotate(0, rotX * Time.deltaTime, 0);
        if (camObj != null) camObj.transform.Rotate(-rotY * Time.deltaTime, 0, 0);
    }

    // CURSOR
    void ActualizarEstadoMouse(bool bloqueado)
    {
        if (bloqueado)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}