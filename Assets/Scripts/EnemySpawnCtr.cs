using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnCtr : MonoBehaviour
{
    public GameObject[] enemyGameObject;
    public GameObject[] spanwEmemyState;
    public Transform[] spawnTransform;
    public Transform bossSpawnTransform;
    public bool[] spawnCheck; 

    public float spawnTime;
    float spawndeltaTime;

    public int killCount;
    // Start is called before the first frame update
    void Start()
    {
        spawnCheck = new bool[spawnTransform.Length];
        spanwEmemyState = new GameObject[spawnTransform.Length];
        for (int i = 0; i < spawnTransform.Length; i++)
        {
            spawnCheck[i] = false;
        }
        spawnTime = 5.0f;
        spawndeltaTime = 0.0f;
        killCount = 0;
    }

    // Update is called once per frame
    void Update()
    {
        spawndeltaTime += Time.deltaTime;
        if (spawndeltaTime >= spawnTime)
        {
            List<int> index = new List<int>();  //flase인 부분에 인덱스를 읽어서 순서대로 만들고 거기 길이에 맞춰서 랜덤한 위치에 를 다시 받아올 수있도록. 매번 랜덤으로 배치하면 시간 기대값이 얼마인지 예측불가
            for (int i = 0; i < spawnCheck.Length; i++)
            {
                if (spanwEmemyState[i] == null)
                {
                    //Debug.Log(i + " : 인덱스 이거야");
                    spawnCheck[i] = false;
                }
                if (!spawnCheck[i])
                { index.Add(i);}
            }
            if (index.Count > 0)
            {
                int spawnNumber = index[Random.Range(0, index.Count)];
                spawnCheck[spawnNumber] = true;
                spanwEmemyState[spawnNumber] = GameObject.Instantiate(enemyGameObject[0], spawnTransform[spawnNumber].position,spawnTransform[spawnNumber].rotation);
                spawndeltaTime = 0.0f;
            }
        }
        if (killCount >= 10)
        {
            GameObject.Instantiate(enemyGameObject[1], bossSpawnTransform);
            killCount = 0;
        }
    }
}
