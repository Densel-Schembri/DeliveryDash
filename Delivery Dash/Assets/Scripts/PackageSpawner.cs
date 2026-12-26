using UnityEngine;
using System.Collections;

public class PackageSpawner : MonoBehaviour
{
    [SerializeField]
    GameObject packagePrefab;
    [SerializeField]
    Transform[] spawnPoints;
    [SerializeField]
    float spawnDelay = 10f;
    [SerializeField]
    int maxPackages = 3;
    int lastSpawnPoint = -1;
    void Start()
    {
        StartCoroutine(SpawnPackages());
    }

    IEnumerator SpawnPackages()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnDelay);

            GameObject[] packages = GameObject.FindGameObjectsWithTag("pickUp");

            if (packages.Length < maxPackages)
            {
                int randomPoint = Random.Range(0, spawnPoints.Length);

                bool occupied = false;

                foreach (GameObject package in packages)
                {
                    if (Vector2.Distance(package.transform.position,
                        spawnPoints[randomPoint].position) < 0.5f)
                    {
                        occupied = true;
                    }
                }

                if (!occupied && randomPoint != lastSpawnPoint)
                {
                    Instantiate(packagePrefab, spawnPoints[randomPoint].position, Quaternion.identity);

                    lastSpawnPoint = randomPoint;
                }
            }
        }
    }
}