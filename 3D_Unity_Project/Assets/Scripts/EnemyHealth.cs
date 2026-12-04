using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float Health;
    Goober_Spawner spawner;
    public void TakeDamage (float damage)
    {
        Health -= damage;
        Debug.Log(Health);
    }
    private void Die()
    {
        if (spawner != null) spawner.currentGoober.Remove(this.gameObject);
        Destroy(gameObject);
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
