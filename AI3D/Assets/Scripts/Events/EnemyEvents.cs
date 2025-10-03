using System;
using System.Collections.Generic;
using UnityEngine;

public class EnemyEvents
{
    public event Action<GameObject, Vector3, GameObject, int> onEnemySpawn;
    public void EnemySpawn(GameObject enemy, Vector3 spawnPosition, GameObject target, int wave)
    {
        onEnemySpawn?.Invoke(enemy, spawnPosition, target, wave);
    }

    public event Action<int> onEnemyStatsUpdate;
    public void EnemyStatsUpdate(int level)
    {
        onEnemyStatsUpdate?.Invoke(level);
    }

    public event Action<int> onEnemyDeath;
    public void EnemyDeath(int exp)
    {
        onEnemyDeath?.Invoke(exp);
    }

}
