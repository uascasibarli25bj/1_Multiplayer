using Unity.Netcode;
using UnityEngine;

public class PlayerLook : NetworkBehaviour
{
    [SerializeField] private Transform head; // referencia a Burua
    [SerializeField] private float sensitivity = 2f;

    private float xRotation = 0f;

    void Update()
    {
        if (!IsOwner) return;
        
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        // Rotación lateral del cuerpo (en Y)
        transform.Rotate(Vector3.up * mouseX);

        // Rotación vertical de la cabeza (en X)
        xRotation += mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f); // limita el ángulo
        head.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }
}
