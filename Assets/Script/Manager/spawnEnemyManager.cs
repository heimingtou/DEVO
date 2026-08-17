using FluffyUnderware.Curvy;
using FluffyUnderware.Curvy.Controllers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class spawnEnemyManager : MonoBehaviour
{
    // Start is called before the first frame update\\

    public List<GameObject> enemyPrefab;
    public List<GameObject> warmingWalk;
    public List<GameObject> warmingFly;
    public List<GameObject> warmingSwim;
    public List <EnemyData> enemyData;
    EnemyData temp;
    public int countEnemyLive;
    //public GameObject enemyPrefab;
    //public GameObject PositionSpawn;
    public bool isSpawn;
    float timer = 0;
    float timeSpaw=0.3f;
    public static spawnEnemyManager instance;
    public int countEnemy;
    public int count;
    public bool endGame=false;
    private void Awake()
    {
    
            instance = this;
    }
    void Start()
    {
        //countEnemy = 50;
        isSpawn = false;
        count = 0;
        countEnemyLive = 0;
        SpawnWarming();
    }

    // Update is called once per frame
    void Update()
    {
        if (endGame)
        {
            return;
        }
       
        if (count == countEnemy)
        {
            isSpawn = false;
            NextWave.instance.NextWaves("Next wave" );
            SpawnWarming();
            //  Debug.Log("endWave");
            if(LevelManager.instance.countWave ==( LevelManager.instance.waveForLevel-1))
            {

                NextWave.instance.NextWaves("End Wave");
            }
        }
        if (!isSpawn)
            return;
        timer += Time.deltaTime;
        if(timer>timeSpaw)
        {
            timer = 0;
            spawn();
            //Debug.Log(timeSpaw);
            //count++;
        }
    }
    void SpawnWarming()
    {
        if (LevelManager.instance.countWave == LevelManager.instance.waveForLevel)
        {
            return;
        }
        for(int i=0;i< LevelManager.instance.EnemyForWave[LevelManager.instance.countWave].idEnemy.Count;i++)
        {
            int index = LevelManager.instance.EnemyForWave[LevelManager.instance.countWave].idEnemy[i].id;
            EnemyContaint enemy = poolManager.instance.pooledObject[index];
            int select = LevelManager.instance.EnemyForWave[LevelManager.instance.countWave ].countPath;
            if (select > (CurvySplineManager.instance.allSplines[enemy.type].Count / 3f))
            {
                select = (int)CurvySplineManager.instance.allSplines[enemy.type].Count / 3;
            }
            for (int j = 0; j < select;j++)
            {
                if(enemy.type==enemyType.walk)
                {
                    warmingWalk[j].SetActive(true);
                }
                else if(enemy.type==enemyType.fly)
                {
                    warmingFly[j].SetActive(true);
                }
                else if(enemy.type==enemyType.swim)
                {
                    warmingSwim[j].SetActive(true);
                }
            }

        }
        //int select;
        //select = 4;

        //if (select > (gameManager.instance.countWave+1))
        //{
        //    select = gameManager.instance.countWave+1;
        //}
        //for (int i=0;i<select;i++)
        //{
        //    warming[i].SetActive(true);
        //}
    }
    void OffWarming()
    {
        
            for (int i = 0; i < LevelManager.instance.EnemyForWave[LevelManager.instance.countWave-1 ].idEnemy.Count; i++)
            {
                int index = LevelManager.instance.EnemyForWave[LevelManager.instance.countWave-1].idEnemy[i].id;
                EnemyContaint enemy = poolManager.instance.pooledObject[index];
            int select = LevelManager.instance.EnemyForWave[LevelManager.instance.countWave - 1].countPath;
            if (select > (CurvySplineManager.instance.allSplines[enemy.type].Count / 3f))
            {
                select = (int)CurvySplineManager.instance.allSplines[enemy.type].Count / 3;
            }
                for (int j = 0; j < select; j++)
                {
                    if (enemy.type == enemyType.walk)
                    {
                        warmingWalk[j].SetActive(false);
                    }
                    else if (enemy.type == enemyType.fly)
                    {
                        warmingFly[j].SetActive(false);
                    }
                    else if (enemy.type == enemyType.swim)
                    {
                        warmingSwim[j].SetActive(false);
                    }
            }

            }
            //int select;
            //select = 4;

            //if (select > (gameManager.instance.countWave+1))
            //{
            //    select = gameManager.instance.countWave+1;
            //}
            //for (int i=0;i<select;i++)
            //{
            //    warming[i].SetActive(true);
            //}
        
        //int select;
        //select = 4;

        //if (select > (gameManager.instance.countWave ))
        //{
        //    select = gameManager.instance.countWave ;
        //}
        //for (int i = 0; i < select; i++)
        //{
        //   // warming[i].SetActive(false);
        //}
    }
    void spawn()
    {
        EnemyContaint enemy=poolManager.instance.GetEnemy(temp.id);
        if (enemy.levelOf == 0)
        {
            timeSpaw = 0.1f;
        }
        else if (enemy.levelOf == 1 ){
            timeSpaw = 0.4f;
        }
        else
        {
            timeSpaw = 0.5f;
        }
            countEnemyLive++;
        temp.percent--;
        count++;
        int select = LevelManager.instance.EnemyForWave[LevelManager.instance.countWave - 1].countPath;
        if (select > (CurvySplineManager.instance.allSplines[enemy.type].Count/3f))
        {
            select = (int)CurvySplineManager.instance.allSplines[enemy.type].Count/3;
        }
        int index = UnityEngine.Random.Range(0, select* 3); 
        CurvySpline path = CurvySplineManager.instance.GetCurvySpline(index,enemy.type);
        SplineController controler= enemy.GetComponent<SplineController>();
        controler.Spline = path;
        controler.RelativePosition = 0;
        controler.MoveMode = CurvyController.MoveModeEnum.AbsolutePrecise;
        controler.Speed=enemy.speed;
        controler.Play();


        if (temp.percent <= 0)
        {
            if(enemyData.Count>0)
          {  temp = enemyData[enemyData.Count - 1];
                enemyData.RemoveAt(enemyData.Count - 1);
                timer = -1f;
            }
        }
    }
    public void clickToSpawn()
    {
        
        if(!isSpawn && LevelManager.instance.countWave<LevelManager.instance.waveForLevel)
       { count = 0;
        
        //gameManager.instance.countWave++;
            LevelManager.instance.countWave++;
            countEnemy = LevelManager.instance.EnemyForWave[LevelManager.instance.countWave-1].countEnemy;
            isSpawn = true;
            enemyData = LevelManager.instance.calEnemy(LevelManager.instance.EnemyForWave[LevelManager.instance.countWave - 1]);
            temp = enemyData[enemyData.Count - 1];
            enemyData.RemoveAt(enemyData.Count - 1);
            gameManager.instance.showWave();
            //Debug.Log("start Wave");
            if(LevelManager.instance.countWave == LevelManager.instance.waveForLevel)
            {
                NextWave.instance.ChangeWave("End Wave");
            }
            else
                NextWave.instance.ChangeWave($"Wave {LevelManager.instance.countWave}/{LevelManager.instance.waveForLevel}");
        }
        OffWarming();
    }
    public void RemoveEnemy()
    {
        //countEnemyLive--;
        Enemy[] activeEnemies = GameObject.FindObjectsOfType<Enemy>();
        if (count==countEnemy&& LevelManager.instance.countWave == LevelManager.instance.waveForLevel && activeEnemies.Length <= 0)
        {
            gameManager.instance.win();
            //Debug.Log(countEnemyLive);
            endGame = true;
        }
    }
}
