using System.Runtime.CompilerServices;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class MagicObjectScript : MonoBehaviour
{
    [SerializeField] MagicData myData;
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Collider2D collider;
    private GameObject playerObject;
    private PlayerInventoryScript playerInventory;
    private float timeCreated;

    private bool dying = false;

    private bool enemyHit = false;
    private bool enemyKilled = false;

    private Vector2 projectileTargetPosition;
    private bool projectileTargetSet = false;
    private int projectilePierces = 0;

    private bool beamTargetSet = false;

    private bool regenHealed = false;
    private float timeLastHealed;

    private void Awake()
    {
        timeCreated = Time.time;
        collider = GetComponent<Collider2D>();    
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerObject = GameObject.FindGameObjectWithTag("Player");
        playerInventory = playerObject.GetComponent<PlayerInventoryScript>();
  
        collider.isTrigger = !myData.colliderIsTrigger;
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
                            }
                            Vector2.MoveTowards(transform.position, projectileTargetPosition, myData.projectileMoveSpeed);
                        }
                        break;
                    case SpellEffects.beam:
                        {
                            if (myData.constantTargetBeam)
                            {
                                //make it gradual later
                                Vector3 axis = new Vector3(0, 0, 1);
                                transform.Rotate(axis, Vector2.Dot(transform.position, findTarget(myData.beamTargetType)));
                            }
                            else if (!beamTargetSet)
                            {
                                Vector3 axis = new Vector3(0, 0, 1);
                                transform.Rotate(axis,Vector2.Dot(transform.position,findTarget(myData.beamTargetType)));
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
                            switch (myData.triggerEffects[currentTrigger])
                            {
                                case TriggerEffects.deleteEnemy:
                                    { 
                                        
                                    }
                                    break;
                                case TriggerEffects.revivePlayer:
                                    {

                                    }
                                    break;
                            }
                        }
                        break;
                }
            }
            if (!dying)
            {
                for (int triggerToCheck = 0; triggerToCheck < myData.triggers.Count; triggerToCheck++)
                {
                    switch (myData.triggers[triggerToCheck])
                    {
                        case Triggers.enemyHit:
                            {
                                if (enemyHit)
                                { 
                                    //ok so add the shit here your making variables to check yk the drill
                                }
                            }
                            break;
                        case Triggers.enemyKilled:
                            {

                            }
                            break;
                        case Triggers.playerHit:
                            {

                            }
                            break;
                        case Triggers.playerKilled:
                            {

                            }
                            break;
                    }
                }
                if (myData.keyHold && !Input.GetKeyDown(myData.keyToHold))
                {
                    dying = true;
                }
                else if (Time.time - timeCreated >= myData.timeToLive)
                {
                    dying = true;
                }
            }
        }
        else
        { 
            
        }
    }
    private Vector2 findTarget(targettingType targetType)
    {
        Vector2 targ = Vector2.zero;
        switch (targetType)
        { 
            case targettingType.nearestEnemy:
            {
                GameObject[] gameObjects = GameObject.FindGameObjectsWithTag("Enemy");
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
                targ = gameObjects[returnIndex].transform.position;
            }
            break;
            case targettingType.furthestEnemy:
            {
                GameObject[] gameObjects = GameObject.FindGameObjectsWithTag("Enemy");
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
                targ = gameObjects[returnIndex].transform.position;
            }
            break;
            case targettingType.mouse:
            {
                targ = Input.mousePosition;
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
                            //damage enemy
                        }
                        break;
                    case SpellEffects.beam:
                        {
                            //damage enemy
                        }
                        break;
                    case SpellEffects.regen:
                        { 
                            
                        }
                        break;
                    case SpellEffects.trigger:
                        { 
                            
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
}
