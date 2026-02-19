using UnityEngine;

public class WaveSpawnManager : MonoBehaviour
{

    public Wave[] waveConfigs;
    public WaveController waveController;

    private int currentWaveIndex = 0;
    private float waveEndTime = 0f;

    
    void Start()
    {
        waveController.ChangeWave(waveConfigs[0]);
        waveEndTime = Time.time + waveConfigs[currentWaveIndex].waveInterval;
    }

    void Update()
    {
        if (currentWaveIndex >= waveConfigs.Length)
            return; 
        if(Time.time >= waveEndTime && waveController.IsCompleted())
        {
            currentWaveIndex++;
            if (currentWaveIndex >= waveConfigs.Length)
            {
                Debug.Log("All done"); 
            }
            else
            {
                waveController.ChangeWave(waveConfigs[currentWaveIndex]);
                waveEndTime = Time.time + waveConfigs[currentWaveIndex].waveInterval;
                Debug.Log($"Wave {currentWaveIndex + 1} started!");
            }
        }
    }
}