using UnityEngine;


public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float Health;
    [SerializeField] private int Materials;

    public Material_Manager materialManager;

    Goober_Spawner spawner;
    public void TakeDamage (float damage)
    {
        Health -= damage;
        Debug.Log(Health);
    }
    
    public void Start()
    {
        materialManager = GameObject.Find("Material_Bar").GetComponent<Material_Manager>();
    }

    private void Die()
    {
        if (spawner != null) spawner.currentGoober.Remove(this.gameObject);
        Destroy(gameObject);
        materialManager.AddMaterials(Materials);
        Debug.Log("The pain... make it stop");
    }
    private void Update()
    {
        
        if (Health <= 0)
        {
            Die();
        }
    }
    public void SetSpawner(Goober_Spawner _spawner)
    {
        spawner = _spawner;
    }
}
