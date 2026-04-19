using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleObjectPool : MonoBehaviour
{
    public static ObstacleObjectPool staticInstance;
    [SerializeField] public GameObject obstacleBarrelPrefab;
    [SerializeField] public GameObject obstacleBarrierPrefab;
    [SerializeField] public GameObject obstacleStoneWallPrefab;
    public int poolSize = 10;

    private readonly List<GameObject> obstacleBarrelPool = new();
    private readonly List<GameObject> obstacleBarrierPool = new();
    private readonly List<GameObject> obstacleStoneWallPool = new(); 

    void Awake()
    {
        staticInstance = this;
    }

    private IEnumerator Start()
    {
        for (int i = 0; i < poolSize; i++)
        {
            CreateNew(obstacleBarrelPool, obstacleBarrelPrefab);
            CreateNew(obstacleBarrierPool, obstacleBarrierPrefab);
            CreateNew(obstacleStoneWallPool, obstacleStoneWallPrefab);
            yield return null;
        }
    }

    private void CreateNew(List<GameObject> pool, GameObject prefab)
    {
        var go = Instantiate(prefab, transform);
        go.SetActive(false);
        pool.Add(go);
    }

    public GameObject Acquire(int obstacleType)
    {
        List<GameObject> pool = GetPool(obstacleType);
        GameObject prefab = GetPrefab(obstacleType);
        if (pool == null || prefab == null) 
        {
            return null;
        } 

        if (pool.Count == 0)
        {
            CreateNew(pool, prefab);
        }

        var go = pool[0];
        pool.RemoveAt(0);
        go.SetActive(true);
        return go;
    }

    public void Release(GameObject obstacle, int obstacleType)
    {
        if (obstacle == null)
        {
            return;
        }

        List<GameObject> pool = GetPool(obstacleType);
        if (pool == null)
        {
            return;
        }

        obstacle.SetActive(false);
        obstacle.transform.SetParent(transform);
        pool.Add(obstacle);
    }

    private List<GameObject> GetPool(int obstacleType) => obstacleType switch
    {
        0 => obstacleBarrelPool,
        1 => obstacleBarrierPool,
        2 => obstacleStoneWallPool,
        _ => null
    };

    private GameObject GetPrefab(int obstacleType) => obstacleType switch
    {
        0 => obstacleBarrelPrefab,
        1 => obstacleBarrierPrefab,
        2 => obstacleStoneWallPrefab,
        _ => null
    };
}
