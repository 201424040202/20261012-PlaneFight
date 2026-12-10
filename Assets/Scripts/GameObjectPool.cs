using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameObjectPool : MonoBehaviour
{

    public static GameObjectPool Instance;

    private readonly Dictionary<GameObject, Queue<GameObject>> objectPools = new Dictionary<GameObject, Queue<GameObject>>();

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public GameObject Spawn(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if(prefab == null)
        {
            Debug.LogError("GameObjectPool: 预制体为空，无法生成对象！");
            return null;
        }

        Queue<GameObject> pool = GetPool(prefab);

        GameObject pooledObject = GetOrCreateObject(prefab, pool);

        PrepareObject(pooledObject, prefab, position, rotation);

        return pooledObject;

    }

    private Queue<GameObject> GetPool(GameObject prefab){
        if(!objectPools.TryGetValue(prefab, out Queue<GameObject> pool)){
            pool = new Queue<GameObject>();
            objectPools.Add(prefab, pool);
        }
        return pool;
    }

    private GameObject GetOrCreateObject(GameObject prefab, Queue<GameObject> pool){
        while(pool.Count > 0)
        {
            GameObject pooledObject = pool.Dequeue();
            if(pooledObject != null)
            {
                return pooledObject;
            }
        }
        return Instantiate(prefab);
    }

    private void PrepareObject(GameObject pooledObject, GameObject prefab, Vector3 position, Quaternion rotation)
    {
        PooledObject pooled = pooledObject.GetComponent<PooledObject>();
        if(pooled == null)
        {
            pooled = pooledObject.AddComponent<PooledObject>();
        }
        pooled.Prefab = prefab;
        pooled.IsInPool = false;
        pooledObject.transform.SetPositionAndRotation(position, rotation);
        pooledObject.SetActive(true);
    }

    public void Despawn(GameObject pooledObject)
    {
        if(pooledObject == null)
        {
            return;
        }
        PooledObject pooled = pooledObject.GetComponent<PooledObject>();
        if(pooled == null)
        {
            Debug.LogWarning("GameObjectPool: 该对象没有 PooledObject 标记，直接销毁。", pooledObject);

            Destroy(pooledObject);
            return;
        }
        if(pooled.IsInPool){
            return;
        }
        pooled.IsInPool = true;
        pooledObject.SetActive(false);
        Queue<GameObject> pool = GetPool(pooled.Prefab);

        pool.Enqueue(pooledObject);

    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
