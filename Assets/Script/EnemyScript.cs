using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

public enum enemyType
{ 
    zombie,
    skeleton
}

public class EnemyScript : MonoBehaviour
{
    [Serializable] public class enemyStats
    {
        public int currentHealth;
        public int maxHealth;
        private enemyType myEnemyType;
        public int searchRadius;
        public int numberOfRays;
        public float range;
        public float sightRange;
        public float timeToLoseInterest;
        public float searchSpeed;
        public float runSpeed;

        public void setUp (enemyType myType)
        {
            myEnemyType = myType;
            switch (myType)
            {
                case enemyType.zombie:
                    maxHealth = 10;
                    searchRadius = 15;
                    numberOfRays = 24;
                    sightRange = 6;
                    timeToLoseInterest = 3;
                    searchSpeed = 0.05f;
                    runSpeed = 0.18f;
                    break;
                case enemyType.skeleton:
                    maxHealth = 10;
                    searchRadius = 5;
                    numberOfRays = 24;
                    range = 5;
                    sightRange = 10;
                    timeToLoseInterest = 1;
                    searchSpeed = 0.08f;
                    runSpeed = 0.15f;
                    break;
            }
            currentHealth = maxHealth;
        }
        public enemyType getMyType()
        {
            return myEnemyType;
        }      
    };

    public enemyStats myStats;
    private GameObject player;
    public Transform rayPoint;
    public LayerMask enemyLayerMask;
    private Vector2 myDestination;
    private bool positionKnown = false;
    private Rigidbody2D rb;
    private bool dying = false;
    private float timeLastSeen;
    private float itime;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        player.GetComponent<PlayerDataScript>().addEnemy(gameObject);
        enemyLayerMask = gameObject.layer;
        rb = GetComponent<Rigidbody2D>();
        myDestination = transform.position;
        //myStats gets made here and set the myType to the type variable in whatever makes enemies;
        myStats.setUp(enemyType.zombie);
    }

    private void FixedUpdate()
    {
        switch(myStats.getMyType())
        {
            case enemyType.zombie:
                zombieBehaviour();
                break;
            case enemyType.skeleton:
                skeletonBehaviour();
                break;
        }
        if (dying)
        { 
            Destroy(gameObject);
        }
    }

    public bool takeDamage(int damage)
    {
        if (itime <= Time.time)
        {
            myStats.currentHealth -= damage;
        }
        if (myStats.currentHealth <= 0)
        {
            dying = true;
            return true;
        }
        return false;
    }
    private void searchForPlayer(int maxRange)
    {
        if (!positionKnown)
        {
            myDestination = player.transform.position;
            while (Vector3.Distance(player.transform.position, myDestination) < 5)
            {
                myDestination = Random.insideUnitCircle * Random.Range(5, maxRange + 1) + player.transform.position.ConvertTo<Vector2>();
            }
        }
    }
    private void zombieBehaviour()
    {
        rayCastSearch(myStats.numberOfRays);
        Debug.DrawLine(myDestination, myDestination + Vector2.right,Color.blue);
        if (!positionKnown)
        {         
            if (Vector3.Distance(transform.position,myDestination) < 0.5f)
            { 
                searchForPlayer(myStats.searchRadius); 
            }
            transform.position = Vector2.MoveTowards(transform.position, myDestination, myStats.searchSpeed);

            Vector2 direction = myDestination - transform.position.ConvertTo<Vector2>();
            direction.Normalize();
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
        else
        {
            myDestination = player.transform.position;
            transform.position = Vector2.MoveTowards(transform.position, myDestination, myStats.runSpeed);
            
            Vector2 direction = myDestination - transform.position.ConvertTo<Vector2>();
            direction.Normalize();
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
            
            if (Time.time - timeLastSeen > myStats.timeToLoseInterest)
            {
                positionKnown = false;     
            }
        }
    }
    private void skeletonBehaviour()
    {
        if (!positionKnown)
        {
            searchForPlayer(myStats.searchRadius);
        }
        else
        {
            myDestination = Random.onUnitCircle * myStats.range + transform.position.ConvertTo<Vector2>();
        }
    }
    private bool rayCastSearch(int numberOfRays)
    {
        float angle = 7.5f;
        RaycastHit2D ray;
        if (numberOfRays % 2 != 0)
        {
            numberOfRays++;
        }
        for (int i = -numberOfRays / 2; i < numberOfRays / 2; i++)
        {
            Vector2 direction = rayPoint.right;
            direction = Quaternion.Euler(0,0,angle * i) * direction;
            ray = Physics2D.Raycast(rayPoint.position, direction,myStats.sightRange);

            if (ray.collider != null)
            {
                if (ray.collider.gameObject == player)
                {
                    positionKnown = true;
                    timeLastSeen = Time.time;
                    return true;
                }
            }
        }
        return false;
    }
}
