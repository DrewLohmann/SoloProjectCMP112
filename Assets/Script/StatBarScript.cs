using Unity.VisualScripting;
using UnityEngine;

public class StatBarScript : MonoBehaviour
{
    public bool isHp;
    private PlayerDataScript playerData;
    private Vector3 startingScale;
    private void Start()
    {
        playerData = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerDataScript>();
        startingScale = transform.localScale;
    }
    private void FixedUpdate()
    {
        //finds which bar it is, then sets its scale to the health / max health
        if (isHp)
        {
            transform.localScale = new Vector3 ((playerData.getCurrentHealth().ConvertTo<float>() / playerData.getMaxHealth()) * startingScale.x, startingScale.y,0);
        }
        else
        {      
            float currentScale = startingScale.x * (playerData.getCurrentMana().ConvertTo<float>() / playerData.getMaxMana());
            transform.localScale = new Vector3(currentScale, startingScale.y, 0);
        }
    }
}
