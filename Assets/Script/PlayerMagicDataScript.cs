using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMagicDataScript : MonoBehaviour
{
   public List<MagicData> preMadeSpell;
    private void Start()
    {
        PlayerDataScript playerDataScript = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerDataScript>();
        //loads spells into the list
        for (int i = 0; i < preMadeSpell.Count; i++)
        {
            playerDataScript.addSpell(preMadeSpell[i]);
        }
    }
}
