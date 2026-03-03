using UnityEngine;

public class EnemyDropPowerup : MonoBehaviour
{
    [Header("Drop Settings")]
    [Range(0f, 1f)] public float dropChance = 0.3f;

    [Header("Powerup Prefabs")]
    public GameObject healthSpawn;
    public GameObject speedSpawn;
    public GameObject gunPowerupSpawn;

    public void DropPowerup()
    {
        if (Random.value <= dropChance)
        {
            int roll = Random.Range(0, 3); // 0 to 2
            GameObject powerup = null;

            switch (roll)
            {
                case 0: powerup = healthSpawn; break;
                case 1: powerup = speedSpawn; break;
                case 2: powerup = gunPowerupSpawn; break;
            }

            if (powerup != null)
            {
                Instantiate(powerup, transform.position, Quaternion.identity);
            }
        }
    }
}