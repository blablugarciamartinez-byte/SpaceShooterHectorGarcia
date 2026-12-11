using UnityEngine;

public class EnemyShot : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float lifetime;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player" || collision.gameObject.tag == "PlayerShot")
        {
            Destroy(gameObject);
        }
    }
}
