
using System;
using UnityEngine;
[Serializable]
public class Wave
{
    public GameObject[] enemyPrefabs;
    public int enemyCount;
    public float spawninterval = 1f;
    public float waveInterval = 5f;
}