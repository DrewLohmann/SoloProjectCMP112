using UnityEngine;
using UnityEngine.Rendering.Universal;

public class PlayerActiveScript : MonoBehaviour
{
    public bool dying = false;
    private PlayerDataScript playerData;
    public GameObject magicObject;
    public MagicData spellMaking;

    private void Awake()
    {
        playerData = GetComponent<PlayerDataScript>();
    }
    private void Update()
    {
        if (!dying)
        {
            if (Input.GetButtonDown("Fire1"))
            {
                spellMaking = playerData.getSpell(0);
                spellMaking.keyToHold = "Fire1";
                Instantiate(magicObject, transform.position, Quaternion.identity);//.GetComponent<MagicObjectScript>().setData(spellMaking);
            }
        }
        else
        { 
            
        }
    }
    private void FixedUpdate()
    {   
        if (!dying)
        {
            movementWASD();      
            if (playerData.getCurrentHealth() <= 0)
            {
                dying = true;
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
        float moveSpeed = playerData.getMoveSpeed();
        transform.position += new Vector3 (Input.GetAxis("Horizontal") * moveSpeed, Input.GetAxis("Vertical") * moveSpeed ,0);
    }
}
