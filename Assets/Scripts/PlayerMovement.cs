using Unity.Netcode;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private InputReader inputReader;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private float playerLifes = 3;

    private Vector2 moveInput;
    private Rigidbody rb;

    private void OnEnable()
    {
        inputReader.MoveEvent += OnMove;
    }

    private void OnDisable()
    {
        inputReader.MoveEvent -= OnMove;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnMove(Vector2 direction)
    {
        moveInput = direction;
    }

    private void FixedUpdate()
    {
        Vector3 move =
            (transform.forward * -moveInput.y - transform.right * moveInput.x)
            * moveSpeed * Time.fixedDeltaTime;

        rb.MovePosition(rb.position + move);
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Bullet"))
        {
            playerLifes--;
            
            if (playerLifes == 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
