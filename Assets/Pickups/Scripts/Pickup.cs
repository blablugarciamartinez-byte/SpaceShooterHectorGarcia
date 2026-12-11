using UnityEngine;
using static TwinBee;

public class Pickup : MonoBehaviour
{
    [SerializeField] float speed = -3f;
    [SerializeField] public GameObject prefab;
    [SerializeField] public bombTypes type;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            Destroy(gameObject);
        }
        
    }
}
