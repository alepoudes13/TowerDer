using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Scriptable Objects/GameConfig")]
public class GameConfig : ScriptableObject
{
    public int levelDuration = 60;
    public float spawnFrequency = 1;
    public float spawnDelay = 3;
    public int initialBalance;
    public List<GameObject> enemyPattern;
}
