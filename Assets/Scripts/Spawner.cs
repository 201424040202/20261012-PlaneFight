using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{

    [System.Serializable]
    private class SpawnConfig
    {
        public GameObject prefab;
        public float firstDelay;
        public float interval;
    }

    [SerializeField] private SpawnConfig[] spawnConfigs;

    // Start is called before the first frame update
    void Start()
    {

        if(spawnConfigs == null)
        {
            Debug.LogError("请在 Inspector 中设置生成配置。");
            return;
        }

        foreach(SpawnConfig config in spawnConfigs)
        {
            if(config == null || config.prefab == null)
            {
                Debug.LogError("生成配置或预制体为空。");
                continue;
            }
            if(config.firstDelay < 0f || config.interval <= 0f)
            {
                Debug.LogError("首次等待时间不能小于0，生成间隔必须大于0。", config.prefab);
                continue;
            }
            StartCoroutine(SpawnRepeatedly(config));
        }

    }

    IEnumerator SpawnRepeatedly(SpawnConfig config)
    {
        yield return new WaitForSeconds(config.firstDelay);
        while (true)
        {
            SpawnObject(config.prefab);
            yield return new WaitForSeconds(config.interval);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnObject(GameObject objectPrefab)
    {
        if(objectPrefab == null)
        {
            Debug.LogError("生成预制体为空！");
            return;
        }
        if(GameObjectPool.Instance == null)
        {
            Debug.LogError("场景中没有找到 GameObjectPool! ");
            return;
        }
        if(!TryGetSpawnPosition(objectPrefab, out Vector3 spawnPosition))
        {
            return;
        }
        GameObjectPool.Instance.Spawn(objectPrefab, spawnPosition, transform.rotation);
    }

    bool TryGetSpawnPosition(GameObject objectPrefab, out Vector3 spawnPosition)
    {
        spawnPosition = Vector3.zero;
        if(!TryGetCameraEdges(out Vector3 leftEdge, out Vector3 rightEdge, out Vector3 topEdge))
        {
            return false;
        }
        if(!TryGetSpriteHalfSize(objectPrefab, out float halfWidth, out float halfHeight))
        {
            return false;
        }
        float minX = leftEdge.x + halfWidth;
        float maxX = rightEdge.x - halfWidth;
        if(minX > maxX)
        {
            Debug.LogError("预制体宽度大于摄像机可见区域。", objectPrefab);
            return false;
        }
        float x = Random.Range(minX, maxX);
        float y = topEdge.y + halfHeight;
        spawnPosition = new Vector3(x, y, topEdge.z);
        return true;
    }

    bool TryGetCameraEdges(out Vector3 leftEdge, out Vector3 rightEdge, out Vector3 topEdge)
    {
        leftEdge = Vector3.zero;
        rightEdge = Vector3.zero;
        topEdge = Vector3.zero;
        Camera mainCamera = Camera.main;
        if(mainCamera == null)
        {
            Debug.LogError("没有找到主摄像机，请确认摄像机 Tag 是 MainCamera。");
            return false;
        }
        float cameraDistance = Vector3.Dot(transform.position - mainCamera.transform.position, mainCamera.transform.forward);
        leftEdge = mainCamera.ViewportToWorldPoint(new Vector3(0f, 0.5f, cameraDistance));
        rightEdge = mainCamera.ViewportToWorldPoint(new Vector3(1f, 0.5f, cameraDistance));
        topEdge = mainCamera.ViewportToWorldPoint(new Vector3(0.5f, 1f, cameraDistance));
        return true;
    }
    bool TryGetSpriteHalfSize(GameObject objectPrefab, out float halfWidth, out float halfHeight)
    {
        halfWidth = 0f;
        halfHeight = 0f;
        SpriteRenderer spriteRenderer = objectPrefab.GetComponentInChildren<SpriteRenderer>();
        if(spriteRenderer == null || spriteRenderer.sprite == null)
        {
            Debug.LogError("预制体上没有可用的 SpriteRenderer。", objectPrefab);
            return false;
        }
        Vector3 spriteSize = spriteRenderer.sprite.bounds.extents;
        Vector3 spriteScale = spriteRenderer.transform.lossyScale;
        halfWidth = spriteSize.x * Mathf.Abs(spriteScale.x);
        halfHeight = spriteSize.y * Mathf.Abs(spriteScale.y);
        return true;
    }

}


