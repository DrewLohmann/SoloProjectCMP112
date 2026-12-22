using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Drawing;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem.Processors;

public enum SpellEffects
{
    projectile,
    beam,
    trigger,
    regen,
    follow
}
public enum Triggers
{
    playerHit,
    playerKilled,
    enemyHit,
    enemyKilled,
    keyPressed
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
    enemyHit,
    player
}
public enum AwakeEffects
{ 
    determineEnemyTarget
}
[Serializable] public class specificTriggerClass
{ 
    public List<int> list;
}
[Serializable] public class MagicData
{
    public int timeToLive;
    public int manaCost;
    public bool keyHold;
    public String keyToHold;
    public bool keyToHoldIsKeyPressed;
    public bool continuousCost;
    public int continuousCostManaCost;
    public float timeBetweenContinousCost;
    
    public List<SpellEffects> spellEffects;
    public List<Triggers> triggers;
    public List<TriggerEffects> triggerEffects;
    public List<specificTriggerClass> specificTriggerAccepted;
    public List<bool> triggerStaysWhenTriggered;
    public List<bool> triggerUsesSetTarget;
    public List<targettingType> triggerTargettingEnemy;
    public List<bool> dieOnTrigger;
    public String triggerKeyToPress;
    public List<AwakeEffects> awakeEffects;
    public List<bool> awakeEffectUsesSetTarget;
    public targettingType awakeEnemyTargetType;
    public bool collisionNeeded;
    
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
    public bool ProjectileUsesSetTarget;
    public float projectileITimeGiven;

    public bool constantTargetBeam;
    public targettingType beamTargetType;
    public int beamDamage;
    public bool beamUsesSetTarget;
    public float beamITimeGiven;

    public int regenHealAmount;
    public bool regenHealConstant;
    public float regenCooldownTime;
    
    public bool followUsesSetTarget;
    public bool followTargetContinuous;
    public targettingType followTargettingType;

};

public class PlayerDataScript : MonoBehaviour
{
    [Serializable] public class PlayerStats
    {
        public int currentHealth = 20;
        public int maxHealth = 20;
        public float moveSpeed = 0.25f;
        public int currentMana = 20;
        public int maxMana = 20;
    }

    public List<GameObject> enemysInScene;
    public int enemiesKilled;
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
        enemysInScene = new List<GameObject>();
        for (int i = 0; i < 32; i++)
        {
            Inventory.Add(new InventoryData());
        }
    }
    public void removeEnemy(GameObject enemy)
    {
        enemysInScene.RemoveAt(enemysInScene.IndexOf(enemy));
        enemiesKilled++;
    }
    public void addEnemy(GameObject enemy)
    { 
        enemysInScene.Add(enemy);
    }
    public List<GameObject> getEnemys()
    {
        return enemysInScene;
    }
    public void spendMana(int spentMana)
    {
        playerStats.currentMana -= spentMana;
        if (playerStats.currentMana < 0)
        {
            playerStats.currentMana = 0;
        }
    }
    public void addMana(int gainedMana)
    {
        playerStats.currentMana += gainedMana;
    }
    public int getCurrentMana()
    {
        return playerStats.currentMana;
    }
    public int getMaxMana()
    {
        return playerStats.maxMana;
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
        if (playerStats.currentHealth < 0)
        {
            playerStats.currentHealth = 0;
        }
    }
    public void playerHeal(int heal)
    {
        playerStats.currentHealth += heal;
        if (playerStats.currentHealth > playerStats.maxHealth)
        { 
            playerStats.currentHealth = playerStats.maxHealth;
        }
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
