using System.Collections.Generic;
using UnityEngine;


public class Chunk : MonoBehaviour

{
    [SerializeField] GameObject fencePrefab;
    [SerializeField] GameObject applePrefab;
    [SerializeField] GameObject coinPrefab;
    [SerializeField] float appleSpawnChance = .7f;
    [SerializeField] float coinSpawnChance = .5f;
    [SerializeField] float coinSeperationLength = 2f;

    [SerializeField] float[] lanes = {-2.5f, 0f, 2.5f};

    LevelGenerator levelGenerator;
    ScoreManager scoreManager;

    List<int> availiabeLanes = new List<int> { 0, 1, 2};

    void Start()
    {
        SpawnFences();
        SpawnApple();
        SpawnCoins();
    } 
    
    public void Init(LevelGenerator levelGenerator, ScoreManager scoreManager)
    {
        this.levelGenerator = levelGenerator;
        this.scoreManager = scoreManager;
    }
    
    void SpawnFences()
    {
        int fencesToSpawn = Random.Range(0, lanes.Length);
    
        for (int i = 0; i < fencesToSpawn; i++)
        {
            if (availiabeLanes.Count <= 0) break;

            int selectedLane = SelectedLane();

            Vector3 spawnPosition = new Vector3(lanes[selectedLane], transform.position.y, transform.position.z);
            Instantiate(fencePrefab, spawnPosition, Quaternion.identity, this.transform);
            
        }
    }



    void SpawnApple()
    {
            if (Random.value > appleSpawnChance || availiabeLanes.Count <=0) return;
       

            int selectedLane = SelectedLane();

            Vector3 spawnPosition = new Vector3(lanes[selectedLane], transform.position.y, transform.position.z);
            Apple newApple = Instantiate(applePrefab, spawnPosition, Quaternion.identity, this.transform).GetComponent<Apple>();
            newApple.Init(levelGenerator);
    }

        void SpawnCoins()
    {
            if (Random.value > coinSpawnChance || availiabeLanes.Count <=0) return;
       

            int selectedLane = SelectedLane();

            int maxCoinsToSpawn = 6;
            int coinsToSpawn = Random.Range(1, maxCoinsToSpawn);

            float topOfChunkZPos = transform.position.z + (coinSeperationLength *2f);

            for (int i = 0; i < coinsToSpawn; i++)
            {
            float spawnPositionz = topOfChunkZPos - (i * coinSeperationLength);
            Vector3 spawnPosition = new Vector3(lanes[selectedLane], transform.position.y, spawnPositionz);
            Coin newCoin = Instantiate(coinPrefab, spawnPosition, Quaternion.identity, this.transform).GetComponent<Coin>();  
            newCoin.Init(scoreManager);
            }

    }


        int SelectedLane()
    {
        int randomLaneIndex = Random.Range(0, availiabeLanes.Count);
        int selectedLane = availiabeLanes[randomLaneIndex];
        availiabeLanes.RemoveAt(randomLaneIndex);
        return selectedLane;
    }
}