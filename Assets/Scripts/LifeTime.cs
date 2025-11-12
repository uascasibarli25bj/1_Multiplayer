using UnityEngine;

public class LifeTime : MonoBehaviour
{
    [SerializeField] private float lifetime = 1f;
    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}