using UnityEngine;

public class Missile : MonoBehaviour
{
    [SerializeField] private float speed = 0.1f;
    [SerializeField] private float lifetime = 5f;
    [SerializeField] private float speedIncrement = 0.1f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * speed;
        speed += speedIncrement;
    }
}
