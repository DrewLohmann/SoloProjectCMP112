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
    private List<GameObject> collidedObjects;
    private float lastContinuousCostTime = 0;

    private bool dying = false;

    private bool enemyHit = false;
    private bool enemyKilled = false;
    private bool playerHit = false;
    private bool playerDead = false;

    private List<bool> triggeredTriggers;

    private Vector2 projectileTargetPosition;
    private Vector3 projectileMovementVector;
    private bool projectileTargetSet = false;
    private int projectilePierces = 0;

    private bool beamTargetSet = false;

    private bool regenHealed = false;
    private float timeLastHealed;

    private bool followTargetFound = false;
    private GameObject followTarget;

    private GameObject setTarget;

    private void Awake()
    { 
        timeCreated = Time.time;
        collider = GetComponent<PolygonCollider2D>();    
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerObject = GameObject.FindGameObjectWithTag("Player");
        playerInventory = playerObject.GetComponent<PlayerDataScript>();
        activePlayer = playerObject.GetComponent<PlayerActiveScript>();
        collidedObjects = new List<GameObject>();

        setData(activePlayer.spellMaking);

        if (!myData.collisionNeeded)
        {
            collider.enabled = false;
        }

        triggeredTriggers = new List<bool>();
        for (int i = 0; i < myData.triggers.Count; i++)
        {
            triggeredTriggers.Add(false);
        }

        for (int currentEffect = 0; currentEffect < myData.awakeEffects.Count; currentEffect++)
        {
            switch (myData.awakeEffects[currentEffect])
            { 
                case AwakeEffects.determineEnemyTarget:
                    setTarget = findTargetObject(myData.awakeEnemyTargetType, myData.awakeEffectUsesSetTarget[currentEffect]);
                    break;
            }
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
            for (int currentCollision = 0; currentCollision < collidedObjects.Count; currentCollision++)
            {
                collisionCode(collidedObjects[currentCollision]);  
            }
            for (int currentEffect = 0; currentEffect < myData.spellEffects.Count; currentEffect++)
            {
                switch (myData.spellEffects[currentEffect])
                {
                    case SpellEffects.projectile:
                        {
                            if (enemyHit && myData.projectileHitSprite != null)
                            {
                                spriteRenderer.sprite = myData.projectileHitSprite;
                                if (myData.projectileDieOnHit)
                                {
                                    dying = true;
                                    break;
                                }
                            }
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
                                projectileTargetPosition = findTarget(myData.projectileTargetType, myData.ProjectileUsesSetTarget);
                                Vector3 VectorAdded = Vector3.MoveTowards(transform.position, projectileTargetPosition, myData.projectileMoveSpeed);
                                projectileMovementVector = VectorAdded - transform.position;
                            }

                            if (!myData.projectileStopAtTarget)
                            {
                                transform.position += projectileMovementVector;
                            }
                            else if (transform.position.ConvertTo<Vector2>() != projectileTargetPosition)
                            {
                                bool xNeg = transform.position.x < projectileTargetPosition.x;
                                bool yNeg = transform.position.y < projectileTargetPosition.y;
                                Vector2 newPosOnGrid = transform.position + projectileMovementVector;
                                bool newXNeg = newPosOnGrid.x < projectileTargetPosition.x;
                                bool newYNeg = newPosOnGrid.y < projectileTargetPosition.y;
                                if (xNeg != newXNeg || yNeg != newYNeg)
                                {
                                    transform.position = projectileTargetPosition;
                                }    
                                else 
                                {
                                    transform.position += projectileMovementVector;
                                }
                            }
                        }
                        break;
                    case SpellEffects.beam:
                        {
                            if (myData.constantTargetBeam)
                            {
                                Vector2 direction = findTarget(myData.beamTargetType,myData.beamUsesSetTarget) - transform.position.ConvertTo<Vector2>();
                                direction.Normalize();
                                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                                transform.rotation = Quaternion.Euler(0, 0, angle);
                            }
                            else if (!beamTargetSet)
                            {
                                Vector2 direction = findTarget(myData.beamTargetType, myData.beamUsesSetTarget) - transform.position.ConvertTo<Vector2>();
                                direction.Normalize();
                                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                                transform.rotation = Quaternion.Euler(0, 0, angle);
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
                        checkTriggers();
                        for (int currentTrigger = 0; currentTrigger < myData.triggerEffects.Count; currentTrigger++)
                        {
                            if (triggerMeetsConditions(currentTrigger)) // make function to check if triggered
                            {
                                switch (myData.triggerEffects[currentTrigger])
                                {
                                    case TriggerEffects.deleteEnemy:
                                        {
                                            GameObject enemy = findTargetObject(myData.triggerTargettingEnemy[currentTrigger], myData.triggerUsesSetTarget[currentTrigger]);
                                            if (playerInventory.getEnemys().IndexOf(enemy) != -1)
                                            {
                                               EnemyScript script = enemy.GetComponent<EnemyScript>();
                                               script.takeDamage(script.myStats.maxHealth);
                                            }
                                        }
                                        break;
                                    case TriggerEffects.revivePlayer:
                                        {
                                            activePlayer.revive();
                                        }
                                        break;
                                }
                                if (myData.dieOnTrigger[currentTrigger])
                                {
                                    dying = true;
                                }
                            }
                        }
                        break;
                    case SpellEffects.follow:
                        if (!followTargetFound || myData.followTargetContinuous)
                        {
                            followTarget = findTargetObject(myData.followTargettingType, myData.followUsesSetTarget);
                            followTargetFound = true;
                        }
                        transform.position = followTarget.transform.position;
                        break;
                }
            }
            if (!dying)
            {
                resetTriggers();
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
                if (myData.continuousCost)
                {
                    if (myData.timeBetweenContinousCost + lastContinuousCostTime <= Time.time)
                    { 
                        lastContinuousCostTime = Time.time;
                        playerInventory.spendMana(myData.continuousCostManaCost);
                        if (playerInventory.getCurrentMana() <= 0)
                        {
                            dying = true;
                        }
                    }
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
    private bool triggerMeetsConditions(int triggerCheck)
    {
        for (int i = 0; i < myData.triggers.Count; i++)
        {
            for (int b = 0; b < myData.specificTriggerAccepted[triggerCheck].list.Count; b++)
            {
                if (triggeredTriggers[i] && myData.specificTriggerAccepted[triggerCheck].list[b] == i)
                {
                    return true;
                }
            }     
        }
        return false;
    }
    private Vector2 findTarget(targettingType targetType,bool usesSet)
    {
        Vector2 targ = Vector2.zero;
        bool targSet = false;
        if (usesSet)
        {
            if (setTarget == null)
            {
                Destroy(gameObject);
            }
            return setTarget.transform.position;
        }
        List<GameObject> gameObjects = playerInventory.getEnemys();
        switch (targetType)
        {
            case targettingType.nearestEnemy:
                {
                    float lowestDistance = math.INFINITY;
                    int returnIndex = -1;
                    for (int i = 0; i < gameObjects.Count; i++)
                    {
                        float distance = Vector2.Distance(transform.position, gameObjects[i].transform.position);
                        if (lowestDistance > distance)
                        {
                            lowestDistance = distance;
                            returnIndex = i;
                        }
                    }
                    if (gameObjects.Count != 0)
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
                    for (int i = 0; i < gameObjects.Count; i++)
                    {
                        float distance = Vector2.Distance(transform.position, gameObjects[i].transform.position);
                        if (greatestDistance < distance)
                        {
                            greatestDistance = distance;
                            returnIndex = i;
                        }
                    }
                    if (gameObjects.Count != 0)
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
            case targettingType.player:
                {
                    
                    targ = playerObject.transform.position;
                    Debug.Log(playerObject);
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
    private GameObject findTargetObject(targettingType targetType,bool usesSet)
    {
        GameObject targ = null;
        List<GameObject> gameObjects = playerInventory.getEnemys();
        if (usesSet)
        {
            if (setTarget == null)
            {
                Destroy(gameObject);
            }
            return setTarget;
        }
        if (gameObjects.Count == 0 && targetType != targettingType.player)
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
                    for (int i = 0; i < gameObjects.Count; i++)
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
                    for (int i = 0; i < gameObjects.Count; i++)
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
                    Collider2D mouseCheck = Physics2D.OverlapCircle(checkPos, 0.5f);
                    if (mouseCheck.gameObject != null)
                    {
                        targ = mouseCheck.gameObject;
                    }
                }
                break;
            case targettingType.player:
                {
                    targ = playerObject;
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
                            if (playerInventory.getEnemys().IndexOf(hitObject) != -1)
                            {
                                projectilePierces++;                          
                                if (myData.projectileDieOnHit)
                                {
                                    dying = true;
                                }
                                enemyHit = true;
                                enemyKilled = hitObject.GetComponent<EnemyScript>().takeDamage(myData.projectileDamage,myData.projectileITimeGiven) || enemyKilled;
                            }                       
                        }
                        break;
                    case SpellEffects.beam:
                        {
                            if (playerInventory.getEnemys().IndexOf(hitObject) != -1)
                            {
                                enemyHit = true;
                                enemyKilled = hitObject.GetComponent<EnemyScript>().takeDamage(myData.beamDamage,myData.beamITimeGiven) || enemyKilled;
                            }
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
        if (collision.gameObject != null && collidedObjects.IndexOf(collision.gameObject) == -1)
        {
            collidedObjects.Add(collision.gameObject);
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject != null && collidedObjects.IndexOf(collision.gameObject) == -1)
        {
            collidedObjects.Add(collision.gameObject);
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        collidedObjects.Remove(collision.gameObject);
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        collidedObjects.Remove(collision.gameObject);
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
                case Triggers.keyPressed:
                    {
                        if (Input.GetButton(myData.triggerKeyToPress))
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
