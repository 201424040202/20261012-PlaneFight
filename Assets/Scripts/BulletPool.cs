using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPool : MonoBehaviour
{

    public static BulletPool Instance;

    private readonly Dictionary<GameObject, Queue<GameObject>> bulletPools = new Dictionary<GameObject, Queue<GameObject>>();

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public GameObject SpawnBullet(GameObject bulletPrefab, Vector3 position, Quaternion rotation)
    {
        if(bulletPrefab == null)
        {
            Debug.LogError("BulletPool: 子弹预制体为空!");
            return null;
        }

        Queue<GameObject> pool = GetPool(bulletPrefab);

        GameObject bullet = GetBullet(bulletPrefab, pool);

        PrepareBullet(bullet, bulletPrefab, position, rotation);

        return bullet;

    }

    private Queue<GameObject> GetPool(GameObject bulletPrefab){
        if(!bulletPools.TryGetValue(bulletPrefab, out Queue<GameObject> pool)){
            pool = new Queue<GameObject>();
            bulletPools.Add(bulletPrefab, pool);
        }
        return pool;
    }

    private GameObject GetBullet(GameObject bulletPrefab, Queue<GameObject> pool){
        while(pool.Count > 0)
        {
            GameObject bullet = pool.Dequeue();
            if(bullet != null)
            {
                return bullet;
            }
        }
        return Instantiate(bulletPrefab);
    }

    private void PrepareBullet(GameObject bullet, GameObject bulletPrefab, Vector3 position, Quaternion rotation)
    {
        PooledBullet pooledBullet = bullet.GetComponent<PooledBullet>();
        if(pooledBullet == null)
        {
            pooledBullet = bullet.AddComponent<PooledBullet>();
        }
        pooledBullet.Prefab = bulletPrefab;
        pooledBullet.IsInPool = false;
        bullet.transform.SetPositionAndRotation(position, rotation);
        bullet.SetActive(true);
    }

    public void DespawnBullet(GameObject bullet)
    {
        if(bullet == null)
        {
            return;
        }
        PooledBullet pooledBullet = bullet.GetComponent<PooledBullet>();
        if(pooledBullet == null)
        {
            Debug.LogWarning("BulletPool: 这个子弹没有 PooledBullet 标记，直接销毁。", bullet);

            Destroy(bullet);
            return;
        }
        if(pooledBullet.IsInPool){
            return;
        }
        pooledBullet.IsInPool = true;
        bullet.SetActive(false);
        Queue<GameObject> pool = GetPool(pooledBullet.Prefab);

        pool.Enqueue(bullet);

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
