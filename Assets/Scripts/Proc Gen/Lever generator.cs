using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class LevelGenerator : MonoBehaviour
{
[Header("References")]
[SerializeField] CameraController cameraController; 
[SerializeField] GameObject[] chunkPrefabs;
[SerializeField] GameObject checkpointChunkPrefab;
[SerializeField] ScoreManager scoreManager;
[Header("Level Settings")]
[Tooltip("Amount of chunks to spawn at the start of the game")]
[SerializeField] int startingChunksAmount = 12;
[SerializeField] int checkpointChunkInterval = 8;
[SerializeField] Transform chunkParent;
[Tooltip("Do not change chunk legnth value unless chunk prefab size reflets change")]
[SerializeField] float ChunkLength = 10f;
[Tooltip("Do not change chunk legnth value unless chunk prefab size reflets change")]
[SerializeField] float moveSpeed = 8f;
[SerializeField] float minMoveSpeed = 2f;
[SerializeField] float maxMoveSpeed = 20f;
[SerializeField] float minGravityZ = -22f;
[SerializeField] float maxGravityZ = -2f;

List<GameObject> chunks = new List<GameObject>();
int chunksSpawned = 0;
void Start()
    {
        SpawnstartingChunks();
    }
    void Update()
    {
        MoveChunks();
    }

    public void ChangeChunkMoveSpeed(float speedAmount)
    {
        float newMoveSpeed = moveSpeed + speedAmount;
        newMoveSpeed = Mathf.Clamp(newMoveSpeed, minMoveSpeed, maxMoveSpeed);

        if (newMoveSpeed != moveSpeed)
        {
            moveSpeed = newMoveSpeed;
            float newGravityZ = Physics.gravity.z - speedAmount;
            newGravityZ = Mathf.Clamp(newGravityZ, minGravityZ, maxGravityZ);

            Physics.gravity = new Vector3(Physics.gravity.x, Physics.gravity.y, newGravityZ);
            cameraController.ChangeCameraFov(speedAmount);
        }

        
    }

    
     void SpawnstartingChunks()
    {
        for (int i = 0; i < startingChunksAmount; i++)
        {
            SpawnChunk();
        }
    }

    private void SpawnChunk()
    {
        float spawnPositionZ = CalculateSpawnPositionz();

        
        Vector3 chunkSpawnPos = new Vector3(transform.position.x, transform.position.y, spawnPositionZ);

        GameObject chunkToSpawn = ChooseChunkToSpawn();  
        GameObject newChunkGO = Instantiate(chunkToSpawn, chunkSpawnPos, Quaternion.identity, chunkParent);
        chunks.Add(newChunkGO);
        Chunk newChunk = newChunkGO.GetComponent<Chunk>();
        newChunk.Init(this, scoreManager);
        chunksSpawned++;
    }
        private GameObject ChooseChunkToSpawn()
    {
        GameObject chunkToSpawn;

        if (chunksSpawned % checkpointChunkInterval == 0)
        {
            chunkToSpawn = checkpointChunkPrefab;
        }
        else
        {
        chunkToSpawn = chunkPrefabs[UnityEngine.Random.Range(0, chunkPrefabs.Length)];
        }

        return chunkToSpawn;
        

        chunksSpawned++;
    }     

    float CalculateSpawnPositionz()
    {
        float spawnPositionZ;
        if (chunks.Count == 0)
        {
            spawnPositionZ = transform.position.z;
        }
        else
        {
            spawnPositionZ = chunks[chunks.Count - 1].transform.position.z + ChunkLength;
        }

        return spawnPositionZ;
    }
    void MoveChunks()
    {
        for (int i = 0; i < chunks.Count; i++)
        {
            GameObject chunk = chunks[i];
            chunks[i].transform.Translate(-transform.forward * (moveSpeed * Time.deltaTime));   

            if (chunk.transform.position.z <= Camera.main.transform.position.z - ChunkLength)
            {
                chunks.Remove(chunk);
                Destroy(chunk);
                SpawnChunk();
            }
        }
    }
}

