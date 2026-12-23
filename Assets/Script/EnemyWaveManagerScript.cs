using NUnit.Framework.Constraints;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemyWaveManagerScript : MonoBehaviour
{
    public enemyType enemyToSpawn;
    private float timeOfLastSpawn = 0;
    private float timeBetweenSpawns = 3;
    public GameObject enemyObject;
    public GameObject playerObject;
    private PlayerDataScript playerData;
    public int maxSpawns;
    private void Awake()
    {
        playerData = playerObject.GetComponent<PlayerDataScript>();
    }
    private void FixedUpdate()
    { 
        //if time to spawn an enemy spawns one
        if (Time.time - timeOfLastSpawn >= timeBetweenSpawns && playerData.getEnemys().Count < maxSpawns)
        {
            switch (Random.Range(0, 2))
            {
                case 0:
                    enemyToSpawn = enemyType.zombie;
                    break;
                case 1:
                    enemyToSpawn = enemyType.skeleton;
                    break;
            }
            if (timeBetweenSpawns > 1)
            {
                timeBetweenSpawns -= 0.1f;
            }
            if (maxSpawns < 20)
            {
                maxSpawns++;
            }
            timeOfLastSpawn = Time.time;
            //picks a random point near the player
            Vector3 pos = Random.insideUnitCircle * Random.Range(10, 20) + playerObject.transform.position.ConvertTo<Vector2>();
            Instantiate(enemyObject,pos,quaternion.identity);
        }
    }
}
