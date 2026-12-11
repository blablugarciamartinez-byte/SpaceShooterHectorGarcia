using UnityEngine;

public class HorizontalEnemy : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float lifetime;
    private Vector3 direction;
    private SpriteRenderer sprite;


    private void Awake()
    {
        sprite = GetComponentInChildren<SpriteRenderer>();
    }

    void Start()
    {
        Destroy(gameObject, lifetime);
        if(transform.position.x > 0)
        {
            direction = new Vector3(-1, 0, 0);
            sprite.flipY = true;
        }
        else
        {
            direction = new Vector3(1, 0, 0);
            sprite.flipY = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += direction * Time.deltaTime * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "PlayerShot")
        {
            GameInstance.Instance.EnemyDestroyed();
            Destroy(gameObject);
        }
    }
}
