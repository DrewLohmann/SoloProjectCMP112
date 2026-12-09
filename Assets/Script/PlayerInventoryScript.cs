using System;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.InputSystem.Processors;

public enum SpellEffects
{
    projectile,
    beam,
    trigger,
    regen
}
public enum Triggers
{
    playerHit,
    playerKilled,
    enemyHit,
    enemyKilled
}
public enum TriggerEffects
{ 
    revivePlayer,
    deleteEnemy
}
public enum targettingType
{ 
    nearestEnemy,
    furthestEnemy,
    mouse
}

[Serializable] public class MagicData
{
    public int timeToLive;
    public bool keyHold;
    public KeyCode keyToHold;
    public List<SpellEffects> spellEffects;
    public List<Triggers> triggers;
    public List<TriggerEffects> triggerEffects;
    public List<bool> specificTrigger;
    public List<int[]> specificTriggerAccepted;
    public Sprite idleSprite;

    public bool colliderIsTrigger;

    public Sprite projectileHitSprite;
    public int projectileDamage;
    public bool projectileDieOnHit;
    public bool projectilePiercing;
    public int projectilePierceCount;
    public bool projectileConstantTarget;
    public targettingType projectileTargetType;
    public float projectileMoveSpeed;

    public bool constantTargetBeam;
    public targettingType beamTargetType;
    public int beamDamage;

    public int regenHealAmount;
    public bool regenHealConstant;
    public float regenCooldownTime;

};

public class PlayerInventoryScript : MonoBehaviour
{
    [Serializable] public class PlayerStats
    {
        public int currentHealth = 20;
        public int maxHealth = 20;
    }
    
    class InventoryData
    {
        public int itemID = -1;
        public int stack = -1;
        public void setData(int itemIdIn)
        {
            itemID = itemIdIn;
        }
        public Sprite getSprite()
        {
            Sprite validSprite = null;

            return validSprite;
        }
    };

    List<InventoryData> Inventory;
    List<MagicData> Spells;
    public PlayerStats playerStats; 
    private void Awake()
    {
        Inventory = new List<InventoryData>();
        Spells = new List<MagicData>();
        playerStats = new PlayerStats();
        for (int i = 0; i < 32; i++)
        {
            Inventory.Add(new InventoryData());
        }
    }

    public int getItem(int pointInList)
    { 
        return Inventory[pointInList].itemID;
    }
    public void removeItem(int pointInList)
    {
        InventoryData emptyData = new InventoryData();
        Inventory[pointInList] = emptyData;
    }
    public void writeItem(int pointInList, int itemId,int stackSize)
    {
        Inventory[pointInList].itemID = itemId;
        Inventory[pointInList].stack = stackSize;
    }

    public void removeSpell(int pointInList)
    {
        Spells.RemoveAt(pointInList);
    }
    public void addSpell(MagicData data)
    { 
        Spells.Add(data);
    }
    public MagicData getSpell(int pointInList)
    { 
        return Spells[pointInList];
    }

    public void takeDamage(int damage)
    {
        playerStats.currentHealth -= damage;
    }
    public void playerHeal(int heal)
    {
        playerStats.currentHealth += heal;
    }
}
