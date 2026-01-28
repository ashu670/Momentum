using System.Collections;
using UnityEngine;

public class Chunk : MonoBehaviour
{
    public float StartPoint;
    public float EndPoint;

    private void Awake()
    {
        RefreshPoints();
    }

    public void RefreshPoints()
    {
        StartPoint = transform.position.x - transform.localScale.x / 2;
        EndPoint = transform.position.x + transform.localScale.x / 2;
    }

    private void Start()
    {
        LoadObstacles();
    }

    void LoadObstacles()
    {
        //Pending
    }

    IEnumerator RemoveRoutine()
    {
        WaitForSeconds wait = new(3);

        yield return wait;
        Destroy(gameObject);
    }

    public void Remove()
    {
        StartCoroutine(RemoveRoutine());
    }
}
