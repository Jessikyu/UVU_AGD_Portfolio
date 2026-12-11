using UnityEngine;
using System.Collections.Generic;

public class Goober_Spawner : MonoBehaviour
{
    [System.Serializable]
    public class WaveContent
    {
        [SerializeField][NonReorderable] GameObject[] gooberSpawn;

        public GameObject[] GetGooberSpawnList()
        {
            return gooberSpawn;
        }
    }

    [SerializeField][NonReorderable]WaveContent[] waves;
    int currentWave = 0;
    float spawnRange = 5;
    public EnemyHealth enemyHealth;
    public List <GameObject> currentGoober;

    void Start()
    {
        enemyHealth = GameObject.Find("Goober").GetComponent<EnemyHealth>();
        SpawnGoobers();
    }

    void Update()
    {
        if(currentGoober.Count == 0)
        {
            currentWave++;
            //goobersKilled = 0;
            SpawnGoobers();
        }
    }

    void SpawnGoobers()
    {
        for(int i=0; i<waves[currentWave].GetGooberSpawnList().Length; i++)
        {
            GameObject newgoober = Instantiate(waves[currentWave].GetGooberSpawnList()[i], FindGooberSpawnPosition(), Quaternion.identity);
            currentGoober.Add(newgoober);

            Enemy enemy = newgoober.GetComponent<Enemy>();
            enemyHealth.SetSpawner(this);
        }
    }
    Vector3 FindGooberSpawnPosition()
    {
        Vector3 gooberSpawnPos;

        float xLoc = Random.Range(-spawnRange, spawnRange)+ transform.position.x;
        float zLoc = Random.Range(-spawnRange, spawnRange)+ transform.position.z;

        gooberSpawnPos = new Vector3(xLoc, transform.position.y, zLoc);

        if(Physics.Raycast(gooberSpawnPos, Vector3.down,5))
        {
            return gooberSpawnPos;
        }
        else
        {
            return FindGooberSpawnPosition();
        }
    }
}
