using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class MagicObjectScript : MonoBehaviour
{
    [SerializeField] MagicData myData;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private PolygonCollider2D collider;
    private GameObject playerObject;
    private PlayerDataScript playerInventory;
    private PlayerActiveScript activePlayer;
    private float timeCreated;

    private bool dying = false;

    private bool enemyHit = false;
    private bool enemyKilled = false;
    private bool playerHit = false;
    private bool playerDead;

    private List<bool> triggeredTriggers;

    private Vector2 projectileTargetPosition;
    private Vector3 projectileMovementVector;
    private bool projectileTargetSet = false;
    private int projectilePierces = 0;

    private bool beamTargetSet = false;

    private bool regenHealed = false;
    private float timeLastHealed;

    private void Awake()
    { 
        timeCreated = Time.time;
        collider = GetComponent<PolygonCollider2D>();    
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerObject = GameObject.FindGameObjectWithTag("Player");
        playerInventory = playerObject.GetComponent<PlayerDataScript>();
        activePlayer = playerObject.GetComponent<PlayerActiveScript>();

        setData(activePlayer.spellMaking);

        for (int i = 0; i < myData.triggers.Count; i++)
        {
            triggeredTriggers.Add(false);
        }
    }
    private void setData(MagicData dataIn)
    {
        myData = dataIn;

        collider.isTrigger = !myData.colliderIsTrigger;
        spriteRenderer.sprite = myData.idleSprite;

        collider.CreateFromSprite(myData.idleSprite);
        
    }
    private void FixedUpdate()
    {
        if (!dying)
        {
            for (int currentEffect = 0; currentEffect < myData.spellEffects.Count; currentEffect++)
            {
                switch (myData.spellEffects[currentEffect])
                {
                    case SpellEffects.projectile:
                        {                                          
                            if (myData.projectilePiercing)
                            {
                                if (myData.projectilePierceCount != -1 && myData.projectilePierceCount <= projectilePierces)
                                {
                                    dying = true;
                                    break;
                                }
                            }
                            if (myData.projectileConstantTarget || !projectileTargetSet)
                            {
                                projectileTargetSet = true;
                                projectileTargetPosition = findTarget(myData.projectileTargetType);
                                Vector3 VectorAdded = Vector3.MoveTowards(transform.position, projectileTargetPosition, myData.projectileMoveSpeed);
                                projectileMovementVector = VectorAdded - transform.position;
                            }
                            transform.position += projectileMovementVector;
                        }
                        break;
                    case SpellEffects.beam:
                        {
                            if (myData.constantTargetBeam)
                            {
                                //make it gradual later
                                Vector3 axis = new Vector3(0, 0, 1);
                                transform.Rotate(axis, Vector2.Dot(transform.position, findTarget(myData.projectileTargetType)));
                            }
                            else if (!beamTargetSet)
                            {
                                Vector3 axis = new Vector3(0, 0, 1);
                                transform.Rotate(axis, Vector2.Dot(transform.position, findTarget(myData.projectileTargetType)));                              
                            }
                        }
                        break;
                    case SpellEffects.regen:
                        if ((myData.regenHealConstant && Time.time - timeLastHealed >= myData.regenCooldownTime) || !regenHealed)
                        {
                            regenHealed = true;
                            timeLastHealed = Time.time;
                            playerInventory.playerHeal(myData.regenHealAmount);
                        }
                        break;
                    case SpellEffects.trigger:
                        for (int currentTrigger = 0; currentTrigger < myData.triggerEffects.Count; currentTrigger++)
                        {
                            if (true) // make function to check if triggered
                            {
                                switch (myData.triggerEffects[currentTrigger])
                                {
                                    case TriggerEffects.deleteEnemy:
                                        {
                                            GameObject enemy = findTargetObject(myData.triggerTargettingEnemy[currentTrigger]);
                                            if (enemy.CompareTag("Enemy"))
                                            {
                                                Destroy(enemy);
                                            }
                                        }
                                        break;
                                    case TriggerEffects.revivePlayer:
                                        {
                                            activePlayer.revive();
                                        }
                                        break;
                                }
                            }
                        }
                        break;
                }
            }
            if (!dying)
            {
                checkTriggers();
                if (myData.keyHold && !Input.GetButton(myData.keyToHold))
                {
                    dying = true;
                }
                else if (Time.time - timeCreated >= myData.timeToLive)
                {
                    dying = true;
                }
                else if (Vector2.Distance(transform.position,playerObject.transform.position) > 300)
                {
                    dying = true;
                }
                enemyHit = false;
                enemyKilled = false;
       
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private Vector2 findTarget(targettingType targetType)
    {
        Vector2 targ = Vector2.zero;
        bool targSet = false;
        GameObject[] gameObjects = GameObject.FindGameObjectsWithTag("Enemy");
        switch (targetType)
        {
            case targettingType.nearestEnemy:
                {
                    float lowestDistance = math.INFINITY;
                    int returnIndex = -1;
                    for (int i = 0; i < gameObjects.Length; i++)
                    {
                        float distance = Vector2.Distance(transform.position, gameObjects[i].GetComponent<Transform>().position);
                        if (lowestDistance > distance)
                        {
                            lowestDistance = distance;
                            returnIndex = i;
                        }
                    }
                    if (gameObjects.Length != 0)
                    {
                        targ = gameObjects[returnIndex].transform.position;
                        targSet = true;
                    }
                }
                break;
            case targettingType.furthestEnemy:
                {
                    float greatestDistance = math.INFINITY;
                    int returnIndex = -1;
                    for (int i = 0; i < gameObjects.Length; i++)
                    {
                        float distance = Vector2.Distance(transform.position, gameObjects[i].GetComponent<Transform>().position);
                        if (greatestDistance < distance)
                        {
                            greatestDistance = distance;
                            returnIndex = i;
                        }
                    }
                    if (gameObjects.Length != 0)
                    {
                        targ = gameObjects[returnIndex].transform.position;
                        targSet = true;
                    }
                }
                break;
            case targettingType.mouse:
                {
                    targ = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                    targSet = true;
                }
                break;
        }
        if (targSet == true)
        {
            return targ;
        }
        else
        {
            Destroy(gameObject);
            return Vector2.zero;
        }
    }
    private GameObject findTargetObject(targettingType targetType)
    {
        GameObject targ = null;
        GameObject[] gameObjects = GameObject.FindGameObjectsWithTag("Enemy");
        if (gameObjects.Length == 0)
        {
            Destroy(gameObject);
            return null;
        }
        switch (targetType)
        {
            case targettingType.nearestEnemy:
                {               
                    float lowestDistance = math.INFINITY;
                    int returnIndex = -1;
                    for (int i = 0; i < gameObjects.Length; i++)
                    {
                        float distance = Vector2.Distance(transform.position, gameObjects[i].GetComponent<Transform>().position);
                        if (lowestDistance > distance)
                        {
                            lowestDistance = distance;
                            returnIndex = i;
                        }
                    }
                    targ = gameObjects[returnIndex];
                }
                break;
            case targettingType.furthestEnemy:
                {
                    float greatestDistance = math.INFINITY;
                    int returnIndex = -1;
                    for (int i = 0; i < gameObjects.Length; i++)
                    {
                        float distance = Vector2.Distance(transform.position, gameObjects[i].GetComponent<Transform>().position);
                        if (greatestDistance < distance)
                        {
                            greatestDistance = distance;
                            returnIndex = i;
                        }
                    }
                    targ = gameObjects[returnIndex];
                }
                break;
            case targettingType.mouse:
                {          
                    Vector2 checkPos = Input.mousePosition;
                    checkPos = Camera.main.ScreenToWorldPoint(checkPos);
                    RaycastHit2D hitObject = Physics2D.Raycast(checkPos, checkPos);
                    targ = hitObject.collider.gameObject;

                }
                break;
        }
        return targ;
    }

    private void collisionCode(GameObject hitObject)
    {
        if (!dying)
        {
            for (int currentEffect = 0; currentEffect < myData.spellEffects.Count; currentEffect++)
            {
                switch (myData.spellEffects[currentEffect])
                {
                    case SpellEffects.projectile:
                        {
                            projectilePierces++;
                            if (myData.projectileDieOnHit)
                            {
                                dying = true;
                            }
                            enemyKilled = hitObject.GetComponent<EnemyScript>().takeDamage(myData.projectileDamage) || enemyKilled;                       
                        }
                        break;
                    case SpellEffects.beam:
                        {
                            enemyKilled = hitObject.GetComponent<EnemyScript>().takeDamage(myData.projectileDamage) || enemyKilled;
                        }
                        break;
                    case SpellEffects.trigger:
                        {
                            checkTriggers();
                        }
                        break;
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        collisionCode(collision.gameObject);
        
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        collisionCode(collision.gameObject);
    }

    private void checkTriggers()
    {
        for (int triggerToCheck = 0; triggerToCheck < myData.triggers.Count; triggerToCheck++)
        {
            switch (myData.triggers[triggerToCheck])
            {
                case Triggers.enemyHit:
                    {
                        if (enemyHit)
                        {
                            triggeredTriggers[triggerToCheck] = true;
                        }
                    }
                    break;
                case Triggers.enemyKilled:
                    {
                        if (enemyKilled)
                        {
                            triggeredTriggers[triggerToCheck] = true;
                        }
                    }
                    break;
                case Triggers.playerHit:
                    {
                        if (playerHit)
                        {
                            triggeredTriggers[triggerToCheck] = true;
                        }
                    }
                    break;
                case Triggers.playerKilled:
                    {
                        if (playerDead)
                        {
                            triggeredTriggers[triggerToCheck] = true;
                        }
                    }
                    break;
            }
        }
    }
    private void resetTriggers()
    {
        for (int triggerToCheck = 0; triggerToCheck < myData.triggers.Count; triggerToCheck++)
        {
            if (!myData.triggerStaysWhenTriggered[triggerToCheck])
            {
                triggeredTriggers[triggerToCheck] = false;
            }
        }
    }
}
