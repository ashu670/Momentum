using UnityEngine;
using System.Collections.Generic;

public class ChunkLoader : MonoBehaviour
{
    public float JumpGap = 4f;
    public int AheadCount = 3;

    public GameObject[] ChunkPrefab;
    public Transform Player;

    int Ac;

    List<Chunk> chunks = new();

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

        chunks.Sort((a, b) => a.StartPoint.CompareTo(b.StartPoint));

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

        c.RefreshPoints();
        chunks.Add(c);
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
    }
}
