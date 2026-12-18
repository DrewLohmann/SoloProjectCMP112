using System;
using UnityEngine;

public enum enemyType
{ 
    zombie,
    skeleton
}

public class EnemyScript : MonoBehaviour
{
    [Serializable] public class enemyStats
    {
        public int currentHealth;
        public int maxHealth;
        private enemyType myEnemyType;
        enemyStats(enemyType myType)
        {
            myEnemyType = myType;
            switch (myType)
            {
                case enemyType.zombie:
                    maxHealth = 10;
                    break;
                case enemyType.skeleton:
                    maxHealth = 10;
                    break;
            }
            currentHealth = maxHealth;
        }
        
    };

    public enemyStats myStats;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public bool takeDamage(int damage)
    {
        myStats.currentHealth -= damage;
        if (myStats.currentHealth <= 0)
        {
            return true;
        }
        return false;
    }
}
