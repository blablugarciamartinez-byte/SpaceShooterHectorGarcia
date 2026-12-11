using System.Collections;
using UnityEngine;

public class PickUpsSpawner : MonoBehaviour
{
    [SerializeField] GameObject[] pickupPrefabs;

    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;
    [SerializeField] float minSpawnTime = 1f;
    [SerializeField] float maxSpawnTime = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(InstantiateCorroutine());
    }

    IEnumerator InstantiateCorroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minSpawnTime, maxSpawnTime));

            float randx = Random.Range(topLeft.position.x, bottomRight.position.x);
            float randy = Random.Range(topLeft.position.y, bottomRight.position.y);
            int randItem = Random.Range(0, pickupPrefabs.Length);

            Vector3 instantiationPosition = new Vector3(randx, randy, 0f);
            Instantiate(pickupPrefabs[randItem], instantiationPosition, Quaternion.identity);
        }
    }
}
