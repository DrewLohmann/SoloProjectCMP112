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
    mouse,
    enemyHit
}

[Serializable] public class MagicData
{
    public int timeToLive;
    
    public bool keyHold;
    public String keyToHold;
    
    public List<SpellEffects> spellEffects;
    public List<Triggers> triggers;
    public List<TriggerEffects> triggerEffects;
    public List<bool> specificTrigger;
    public List<int[]> specificTriggerAccepted;
    public List<bool> triggerStaysWhenTriggered;
    public List<targettingType> triggerTargettingEnemy;
    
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
    public bool projectileStopAtTarget;

    public bool constantTargetBeam;
    public targettingType beamTargetType;
    public int beamDamage;

    public int regenHealAmount;
    public bool regenHealConstant;
    public float regenCooldownTime;

};

public class PlayerDataScript : MonoBehaviour
{
    [Serializable] public class PlayerStats
    {
        public int currentHealth = 20;
        public int maxHealth = 20;
        public float moveSpeed = 0.25f;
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

    private List<InventoryData> Inventory;
    private List<MagicData> Spells;
    public PlayerStats playerStats; 
    private void Awake()
    {
        Inventory = new List<InventoryData>();
        Spells = new List<MagicData>();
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
    public void setHealth(int health)
    { 
        playerStats.currentHealth = health;
    }
    public int getCurrentHealth()
    {
        return playerStats.currentHealth;
    }
    public int getMaxHealth()
    {
        return playerStats.maxHealth;
    }
    public float getMoveSpeed()
    { 
        return playerStats.moveSpeed;    
    }

}
