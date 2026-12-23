using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public class PlayerActiveScript : MonoBehaviour
{
    public bool dying = false;
    private PlayerDataScript playerData;
    public GameObject magicObject;
    public MagicData spellMaking;
    public Tilemap map;
    private Camera camera;
    public Tile tile;
    private float manaGainCooldown = 0.2f;
    private float lastManaGain = 0;
    private AudioSource audio;
    class immunity
    {
        public float timeEnd;
        public GameObject enemyObject;
    }
    private List<immunity> immuneFrom;

    private void Awake()
    {
        playerData = GetComponent<PlayerDataScript>();
        immuneFrom = new List<immunity>();
        audio = GetComponent<AudioSource>();
    }
    private void Update()
    {
        if (!dying)
        {
            //finds if spell was cast and if it could be cast then casts the spell
            if (Input.GetButtonDown("Fire1") && playerData.getCurrentMana() >= playerData.getSpell(0).manaCost)
            {
                playerData.spendMana(playerData.getSpell(0).manaCost);
                spellMaking = playerData.getSpell(0);
                if (spellMaking.keyToHoldIsKeyPressed)
                {
                    spellMaking.keyToHold = "Fire1";
                }
                Instantiate(magicObject, transform.position, Quaternion.identity);
            }
            if (Input.GetButtonDown("Fire2") && playerData.getCurrentMana() >= playerData.getSpell(1).manaCost)
            {
                playerData.spendMana(playerData.getSpell(1).manaCost);
                spellMaking = playerData.getSpell(1);
                if (spellMaking.keyToHoldIsKeyPressed)
                {
                    spellMaking.keyToHold = "Fire2";
                }
                Instantiate(magicObject, transform.position, Quaternion.identity);
            }
            if (Input.GetButtonDown("Fire3") && playerData.getCurrentMana() >= playerData.getSpell(2).manaCost)
            {
                playerData.spendMana(playerData.getSpell(2).manaCost);
                spellMaking = playerData.getSpell(2);
                if (spellMaking.keyToHoldIsKeyPressed)
                {
                    spellMaking.keyToHold = "Fire3";
                }
                Instantiate(magicObject, transform.position, Quaternion.identity);
            }
            if (Input.GetButtonDown("Fire4") && playerData.getCurrentMana() >= playerData.getSpell(3).manaCost)
            {
                playerData.spendMana(playerData.getSpell(3).manaCost);
                spellMaking = playerData.getSpell(3);
                if (spellMaking.keyToHoldIsKeyPressed)
                {
                    spellMaking.keyToHold = "Fire4";
                }
                Instantiate(magicObject, transform.position, Quaternion.identity);
            }
        }
        else
        {
            //when dead reload scene
            Scene scene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(scene.name);
        }
    }
    private void FixedUpdate()
    {   
        if (!dying)
        {
            //updates the tiles
            tiles();
            //runs movement
            movementWASD();
            //refills mana
            if (playerData.getCurrentMana() < playerData.getMaxMana() && Time.time - lastManaGain >= manaGainCooldown)
            {
                playerData.addMana(1);
                lastManaGain = Time.time;
            }
            if (playerData.getCurrentHealth() <= 0)
            {
                dying = true;
            }
            //checks if immunities are up
            for (int i = 0; i < immuneFrom.Count; i++)
            {
                if (immuneFrom[i].timeEnd <= Time.time)
                {
                    immuneFrom.Remove(immuneFrom[i]);
                }
            }
        }
        else 
        {

        }
    }

    public void revive()
    {
        dying = false;
        //anything else relevant to dying later add here
    }
    private void movementWASD()
    {
        //speed modifier used for easy access to increasing and decreasing speed
        float speedModifier = 1;
        if (Input.GetButton("sprint"))
        {
            speedModifier *= 1.5f;
        }
        float moveSpeed = playerData.getMoveSpeed() * speedModifier;
        transform.position += new Vector3 (Input.GetAxis("Horizontal") * moveSpeed, Input.GetAxis("Vertical") * moveSpeed ,0);
        //faces the mouse
        Vector2 direction = Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position;
        direction.Normalize();
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
    private void tiles()
    {
        //sets tiles around the player after clearing them allowing for infinite map with no prebuilt stuff
        Vector2 playerPos = transform.position;
        map.ClearAllTiles();   
        playerPos.x += 20;
        playerPos.y += 11;
        map.FloodFill(map.WorldToCell(playerPos), tile);
        playerPos.x -= 40;
        playerPos.y -= 25;
        map.FloodFill(map.WorldToCell(playerPos), tile);
    }
    private void OnCollisionStay2D(Collision2D collision)
    {
        //if not immune and it is an enemy takes damage and becomes immune
        if (playerData.getEnemys().IndexOf(collision.gameObject) != -1 && notImmune(collision.gameObject))
        {
            playerData.takeDamage(collision.gameObject.GetComponent<EnemyScript>().myStats.damage);
            immunity immune = new immunity();
            immune.enemyObject = collision.gameObject;
            immune.timeEnd = Time.time + 0.75f;
            immuneFrom.Add(immune);
        }
    }
    //checks if immune
    private bool notImmune(GameObject check)
    {
        for (int i = 0; i < immuneFrom.Count; i++)
        {
            if (check == immuneFrom[i].enemyObject)
            {
                return false;
            }
        }
        return true;
    }
    public void playEnemyDeathSound()
    {
        audio.Play();
    }
}
