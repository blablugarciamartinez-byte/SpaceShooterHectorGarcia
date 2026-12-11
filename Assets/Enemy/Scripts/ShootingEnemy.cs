using UnityEngine;
using System.Collections;

public class ShootingEnemy : MonoBehaviour
{
    [SerializeField] private float speed = -10f;
    [SerializeField] private float lifetime = 10f;
    [SerializeField] private float shootingTime = 1.5f;
    [SerializeField] GameObject shotPrefab;
    [SerializeField] Transform shootPosition;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifetime);
        StartCoroutine(Shoot());
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "PlayerShot")
        {
            GameInstance.Instance.EnemyDestroyed();
            Destroy(gameObject);
        }
    }

    IEnumerator Shoot()
    {
        while (true)
        {
            yield return new WaitForSeconds(shootingTime);
            Instantiate(shotPrefab,shootPosition.position, Quaternion.identity);
        }
    }

    
}

