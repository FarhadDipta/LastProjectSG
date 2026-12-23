using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class WaveSpawnEntry
{
    public EnemyBase enemyPrefab;
    public int count = 5;
    public float spawnInterval = 0.8f;
}

[CreateAssetMenu(fileName = "NewWaveData", menuName = "CoreSurvival/Wave Data")]
public class WaveDataSO : ScriptableObject
{
    public string waveName = "Wave 1";
    public List<WaveSpawnEntry> spawns = new List<WaveSpawnEntry>();
    public bool isBossWave = false;
}