using Unity.Netcode;
using UnityEngine;

public class PlayerCameraSetup : NetworkBehaviour
{
    [SerializeField] private GameObject playerCamera; // Tu CM Kamera

    private void Start()
    {
        // Solo activamos la cámara si este jugador es el "dueño" local
        playerCamera.SetActive(IsOwner);
    }
}