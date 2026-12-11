using System.Collections;
using UnityEngine;

public class EnemyInstantiator : MonoBehaviour
{
    [SerializeField] GameObject[] enemyPrefabs;

    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;
    [SerializeField] public float minSpawnTime = 1f;
    [SerializeField] public float maxSpawnTime = 5f;
    [SerializeField] public int maxSpawnAmount = 1;
    [SerializeField] public int minSpawnAmount = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(InstantiateCorroutine());
        minSpawnTime = GameInstance.Instance.GetMinSpawnTime();
        maxSpawnTime = GameInstance.Instance.GetMaxSpawnTime();
        maxSpawnAmount = GameInstance.Instance.GetMaxSpawnAmount();
        maxSpawnAmount = GameInstance.Instance.GetMaxSpawnAmount();
    }

    IEnumerator InstantiateCorroutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minSpawnTime, maxSpawnTime));

            float randx = Random.Range(topLeft.position.x, bottomRight.position.x);
            float randy = Random.Range(topLeft.position.y, bottomRight.position.y);

            int randEnemy = Random.Range(0, enemyPrefabs.Length-1);
            int spawnAmount = Random.Range(1, maxSpawnAmount);
            for (int i = 1; i < spawnAmount; i++)
            {
                Vector3 instantiationPosition = new Vector3(randx, randy, 0f);
                Instantiate(enemyPrefabs[randEnemy], instantiationPosition, Quaternion.identity);
                yield return new WaitForSeconds(1.5f);
            }
        }
    }
}
