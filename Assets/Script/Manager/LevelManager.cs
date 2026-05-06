using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

[System.Serializable]

public class EnemyData
{
   public  int id;
   public  int percent;
}

[System.Serializable]
public class WaveData
{
    public int countEnemy;
    public List<EnemyData> idEnemy;
    public int countPath;
}
public class LevelManager : MonoBehaviour
{

    public int countWave=0;
    public int waveForLevel;
    public List<WaveData> EnemyForWave; // so enemy moi wave
    public static LevelManager instance;
    public void Awake()
    {
      
            instance = this;
        waveForLevel = EnemyForWave.Count;
        //Debug.Log("coutWave " + countWave);
      //  Debug.Log("waveForLevel " + waveForLevel);
    }
    public List<EnemyData> calEnemy(WaveData dataWave)
    {
        List<EnemyData> EnemyToSpawn;
        EnemyToSpawn = new List<EnemyData>();
        foreach(var data in dataWave.idEnemy)
        {
            int count=(int)(dataWave.countEnemy* (data.percent/100f));
            int squad=1; // so dot cua loai quai
            if(count>=50)
            {
                squad = 2; 
            }
            else if(count>10)
            {
                squad = 3;
            }
            else if (count>5)
            {
                squad = 2;
            }
            else
            {
                squad = 1;
            }
                for (int i = 0; i < squad; i++)
                {
                    EnemyData enemyData = new EnemyData();
                    if (i == squad - 1)
                    {
                        enemyData.id = data.id;
                        enemyData.percent = count - (int)(count / squad) * (squad - 1);
                    }
                    else
                    {
                        enemyData.id = data.id;
                        enemyData.percent = count / squad;
                    }
                    EnemyToSpawn.Add(enemyData);
                }
        }
        EnemyData temp=EnemyToSpawn[0];
        EnemyToSpawn.RemoveAt(0);
        //EnemyToSpawn[EnemyToSpawn.Count - 1] = EnemyToSpawn[0];
        //EnemyToSpawn[0] = temp;
        Shuffle(EnemyToSpawn);
        EnemyToSpawn.Add(temp);
        return EnemyToSpawn;
    }
    public void Shuffle(List<EnemyData>enemyDatas)
    {
        int n= enemyDatas.Count;
        for(int i = 0; i < n; i++)
        {
            int index = UnityEngine.Random.Range(i, n);
            EnemyData temp = enemyDatas[i];
            enemyDatas[i] = enemyDatas[index];
            enemyDatas[index] = temp;
        }
    }
}
