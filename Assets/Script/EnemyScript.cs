using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

//the type of enemy
public enum enemyType
{ 
    zombie,
    skeleton,
    enemyTypeCount
}

public class EnemyScript : MonoBehaviour
{
    //the stats of the enemy
    [Serializable] public class enemyStats
    {
        public int currentHealth;
        public int maxHealth;
        private enemyType myEnemyType;
        public int searchRadius;
        public int numberOfRays;
        public float range;
        //length of raycast
        public float sightRange;
        public float timeToLoseInterest;
        public float searchSpeed;
        public float runSpeed;
        public int damage;

        public void setUp (enemyType myType)
        {
            myEnemyType = myType;
            switch (myType)
            {
                case enemyType.zombie:
                    maxHealth = 25;
                    searchRadius = 20;
                    numberOfRays = 24;
                    sightRange = 10;
                    timeToLoseInterest = 3;
                    searchSpeed = 0.12f;
                    runSpeed = 0.22f;
                    damage = 15;
                    break;
                case enemyType.skeleton:
                    maxHealth = 25;
                    searchRadius = 25;
                    numberOfRays = 24;
                    range = 5;
                    sightRange = 10;
                    timeToLoseInterest = 1;
                    searchSpeed = 0.12f;
                    runSpeed = 0.20f;
                    damage = 15;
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
    private PlayerDataScript playerDataScript;
    public Transform rayPoint;
    public LayerMask enemyLayerMask;
    private Vector2 myDestination;
    private bool positionKnown = false;
    private Rigidbody2D rb;
    private bool dying = false;
    private float timeLastSeen;
    private float itime;
    public Sprite zombieSprite;
    public Sprite skeletonSprite;
    private PlayerActiveScript playerActiveScript;

    void Start()
    {
        //initalsies variables and sprites
        player = GameObject.FindGameObjectWithTag("Player");
        playerActiveScript = player.GetComponent<PlayerActiveScript>();
        playerDataScript = player.GetComponent<PlayerDataScript>();
        playerDataScript.addEnemy(gameObject);
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>(); 
        enemyLayerMask = gameObject.layer;
        rb = GetComponent<Rigidbody2D>();
        myDestination = transform.position;
        myStats.setUp(Camera.main.GetComponent<EnemyWaveManagerScript>().enemyToSpawn);
        if (myStats.getMyType() == enemyType.zombie)
        {
            spriteRenderer.sprite = zombieSprite;
        }
        else if (myStats.getMyType() == enemyType.skeleton)
        {
            spriteRenderer.sprite = skeletonSprite;
        }
    }
    private void FixedUpdate()
    {
        //executes behaviours based on type
        switch(myStats.getMyType())
        {
            case enemyType.zombie:
                zombieBehaviour();
                break;
            case enemyType.skeleton:
                zombieBehaviour();
                //skeletonBehaviour();
                break;
        }
        if (dying)
        {
            //removes from list and plays sound before destruction
            playerDataScript.removeEnemy(gameObject);
            playerActiveScript.playEnemyDeathSound();
            Destroy(gameObject);
        }
    }

    public bool takeDamage(int damage,float itimeGiven = 0)
    {
        //checks if immune to damage
        if (itime <= Time.time)
        {
            //takes damage and pushes away from player
            Vector2 direction = -5 * (player.transform.position - transform.position);
            direction = new Vector2(Mathf.Clamp(direction.x,-3,3), Mathf.Clamp(direction.y, -3, 3));
            rb.AddForce(direction, ForceMode2D.Impulse);
            myStats.currentHealth -= damage;
            itime = itimeGiven;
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
            //sets destination to a point the loop will have to run from
            myDestination = player.transform.position;
            int loops = 0;
            while (Vector3.Distance(player.transform.position, myDestination) < 5)
            {
                loops++;
                //looks for suitable position
                myDestination = Random.insideUnitCircle * Random.Range(7, maxRange + 1) + player.transform.position.ConvertTo<Vector2>();
                if (loops > 1000)
                {
                    //quits out if runs too long
                    Debug.LogWarning("its jover");
                    break;
                }
            }
        }
    }
    private void zombieBehaviour()
    {
        rayCastSearch(myStats.numberOfRays);
        if (!positionKnown)
        {         
            //begins search for player if at target position
            if (Vector3.Distance(transform.position,myDestination) < 0.5f)
            { 
                searchForPlayer(myStats.searchRadius); 
            }
            transform.position = Vector2.MoveTowards(transform.position, myDestination, myStats.searchSpeed);

            //rotates the sprite to face destination
            Vector2 direction = myDestination - transform.position.ConvertTo<Vector2>();
            direction.Normalize();
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
        else
        {
            //sets destination to player as it is known
            myDestination = player.transform.position;
            transform.position = Vector2.MoveTowards(transform.position, myDestination, myStats.runSpeed);
            
            //faces destination
            Vector2 direction = myDestination - transform.position.ConvertTo<Vector2>();
            direction.Normalize();
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
            
            //if not seen in too long lose player
            if (Time.time - timeLastSeen > myStats.timeToLoseInterest)
            {
                positionKnown = false;     
            }
        }
    }
    //decided that skeletons will use zombie behaviour instead
    /*private void skeletonBehaviour()
    {
        rayCastSearch(myStats.numberOfRays);
        if (!positionKnown)
        {
            if (Vector3.Distance(transform.position, myDestination) < 0.5f)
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
            float distance = Vector2.Distance(myDestination, player.transform.position);
            if (distance >= 6.5 && distance <= 10)
            {
                Debug.Log("1");
                myDestination = player.transform.position.ConvertTo<Vector2>() + Random.onUnitCircle * 7;
            }
            else if (distance >= 6.5)
            {
                Debug.Log("2");
                myDestination = player.transform.position;
            }
            else if (distance < 6.5)
            {
                Debug.Log("3");
                myDestination = player.transform.position.ConvertTo<Vector2>() + Random.onUnitCircle * 7;
            }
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
    }*/
    private bool rayCastSearch(int numberOfRays)
    {
        //increment angle of ray
        float angle = 7.5f;
        RaycastHit2D ray;
        if (numberOfRays % 2 != 0)
        {
            numberOfRays++;
        }
        //loops for each ray to be made checks if it hits the player if it does player is found returns true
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
        //player not found returns false
        return false;
    }
}
