using System;
using TMPro;
using UnityEngine;

public class ScoreCounterScript : MonoBehaviour
{
    private TextMeshProUGUI textMeshProUGUI;
    private PlayerDataScript playerDataScript;
    private void Start()
    {
        textMeshProUGUI = GetComponent<TextMeshProUGUI>();
        playerDataScript = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerDataScript>();
    }
    private void FixedUpdate()
    {
        //sets text to Score: and 5 x the enemies killed
        textMeshProUGUI.text = "Score: " + playerDataScript.enemiesKilled * 5; 
    }
}
