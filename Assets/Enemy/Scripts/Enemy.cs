using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed = -10f;
    [SerializeField] private float lifetime = 10f;
    private Vector3 movementDirection = new Vector3 (1f,1f,0f);
    [SerializeField] private float angleOffset = 90f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifetime);
        StartCoroutine(ChangeDirection());
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 velocity = movementDirection * speed;
        transform.position += velocity * Time.deltaTime;

        float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle + angleOffset);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "PlayerShot")
        {
            GameInstance.Instance.EnemyDestroyed();
            Destroy(gameObject);
        }   
    }

    IEnumerator ChangeDirection()
    {
        while (true)
        {
            yield return new WaitForSeconds(1);
            movementDirection.x *= -1;
        }
        
    }
}
