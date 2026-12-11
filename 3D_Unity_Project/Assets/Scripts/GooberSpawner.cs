using UnityEngine;

public class GooberSpawner : MonoBehaviour
{
    [SerializeField] GameObject spawnee;
    [SerializeField] float sizeX = 1f;
    [SerializeField] float sizeZ = 1f;
    [SerializeField] float spawnCooldown = 3f;

    private float spawnTime;
    void Start()
    {
        spawnTime = spawnCooldown;
    }

    // Update is called once per frame
    void Update()
    {
        if (spawnTime > 0) spawnTime -= Time.deltaTime;
        if (spawnTime <= 0)
        {
            SpawnGoober();
            spawnTime = spawnCooldown;
        } 
    }

    void SpawnGoober()
    {
        float xPos = (Random.value - 0.5f)*2 * sizeX + gameObject.transform.position.x;
        float zPos = (Random.value - 0.5f)*2 * sizeZ + gameObject.transform.position.z;

        var spawn = Instantiate(spawnee);

        spawn.transform.position = new Vector3(xPos, 0, zPos);
    }
}
