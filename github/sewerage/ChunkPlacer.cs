using System.Collections.Generic;
using UnityEngine;

public class ChunkPlacer : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private List<Chunk> chunks;
    [SerializeField] private List<Chunk> spawnedChunks;
    [SerializeField] private Chunk firstChunk;
    public List<Chunk> Spawned => spawnedChunks;

    void Start()
    {
        if (spawnedChunks.Count == 0)
            spawnedChunks.Add(firstChunk);
    }

    void Update()
    {
        if (player.position.x + 50f > spawnedChunks[spawnedChunks.Count - 1].end.position.x) 
            SpawnChunk();
    }

    private void SpawnChunk()
    {
        Chunk newChunk = Instantiate(chunks[Random.Range(0, chunks.Count - 1)]);
        newChunk.transform.position = spawnedChunks[spawnedChunks.Count - 1].end.position - newChunk.begin.localPosition;
        spawnedChunks.Add(newChunk);

        if (spawnedChunks.Count > 15)
        {
            spawnedChunks.RemoveAt(0);
            Destroy(spawnedChunks[0].gameObject);
        }
    }

}
