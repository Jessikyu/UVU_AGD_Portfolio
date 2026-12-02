using UnityEngine;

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
    float spawnRange = 10;
    public int goobersKilled;

    void Start()
    {
       SpawnGoobers();
    }

    void Update()
    {
        if(goobersKilled >= waves[currentWave].GetGooberSpawnList().Length)
        {
            currentWave++;
            goobersKilled = 0;
            SpawnGoobers();
        }
    }

    void SpawnGoobers()
    {
        for(int i=0; i<waves[currentWave].GetGooberSpawnList().Length; i++)
        {

            Instantiate(waves[currentWave].GetGooberSpawnList()[i],FindGooberSpawnPosition(),Quaternion.identity);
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
