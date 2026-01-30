using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class ChunkLoader : MonoBehaviour
{
    public float JumpGap = 4f;
    public int AheadCount = 3;
    public float reactionTime = 1f;
    public float safeGap = 5f;
    public float obsZone = 40;

    public GameObject[] ChunkPrefab;
    public GameObject[] ObstaclePrefab;
    public Transform Player;
    public Transform ObstacleP;

    int Ac;
    float distance;
    int ObsChance = 10;

    List<Chunk> chunks = new();
    List<Transform> obstacles = new();

    private void Start()
    {
        foreach (Transform t in transform)
        {
            Chunk c = t.GetComponent<Chunk>();
            if (c != null)
            {
                chunks.Add(c);
            }
        }

        foreach(Transform t in ObstacleP)
        {
            if(t != null)
            {
                obstacles.Add(t);
            }
        }

        chunks.Sort((a, b) => a.StartPoint.CompareTo(b.StartPoint));
        obstacles.Sort((a, b) => a.position.x.CompareTo(b.position.x));

        Ac = GetAheadCount();
    }

    private void Update()
    {
        if (chunks.Count == 0 || Player == null || ChunkPrefab == null || ChunkPrefab.Length == 0)
        {
            return;
        }

        Ac = GetAheadCount();

        while (Ac < AheadCount)
        {
            Loading();
            Ac = GetAheadCount();
        }

        if (Player.position.x > chunks[0].EndPoint)
        {
            Despawn();
        }
    }

    int GetAheadCount()
    {
        int count = 0;

        float px = Player.position.x;

        for (int i = 0; i < chunks.Count; i++)
        {
            if (chunks[i] != null && chunks[i].StartPoint > px)
            {
                count++;
            }
        }

        return count;
    }

    void Loading()
    {
        GameObject prefab = ChunkPrefab[Random.Range(0, ChunkPrefab.Length)];
        int chance = 1;//Random.Range(1, ObsChance);
        Chunk last = chunks[^1];

        float newST = last.EndPoint + JumpGap;
        float x = newST + prefab.transform.localScale.x / 2;

        Vector2 pos = new(x, last.transform.position.y);

        GameObject g = Instantiate(prefab, pos, Quaternion.identity, transform);

        Chunk c = g.GetComponent<Chunk>();
        if (c == null)
        {
            Destroy(g);
            return;
        }

        if(chance == 1)
        {
            ObstacleLoading(g.transform);
        }

        c.RefreshPoints();
        chunks.Add(c);
    }

    void ObstacleLoading(Transform t)
    {
        GameObject Prefab = ObstaclePrefab[Random.Range(0, ObstaclePrefab.Length)];

        float u = t.localScale.x * obsZone / 100;       // marking area according to obszone
        float v = t.position.x - u / 2;                 // setting starting point from the zone
        float x = Random.Range(v, v + u);               // setting spawning point x
        float y = t.position.y + t.localScale.y / 2 + Prefab.transform.localScale.y / 2;

        Vector2 Pos = new(x, y);
        GameObject obs = Instantiate(Prefab, Pos, Quaternion.identity, ObstacleP);

        obstacles.Add(obs.transform);
    }

    void Despawn()
    {
        if (chunks.Count == 0)
        {
            return;
        }

        Chunk first = chunks[0];

        if (first != null)
        {
            first.Remove();
        }

        chunks.RemoveAt(0);
        StartCoroutine(obsDespawnRoutine());
    }

    IEnumerator obsDespawnRoutine()
    {
        WaitForSeconds wait = new(3);
        Transform t = obstacles[0];
        obstacles.RemoveAt(0);

        yield return wait;

        Destroy(t.gameObject);
    }
}
