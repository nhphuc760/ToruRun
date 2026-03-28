using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolManager : MonoBehaviour
{
    // Start is called before the first frame update
    public static ObjectPoolManager Ins;
    [System.Serializable]
    public class Pool
    {
        public string tag;
        public GameObject objPrefab;
        public int size;
    }
    public List<Pool> pools = new List<Pool>();
    Dictionary<string, Queue<GameObject>> poolDictionary = new Dictionary<string, Queue<GameObject>>();
    private void Awake()
    {
        if(Ins == null)
            Ins = this;
        else
            Destroy(gameObject);

        foreach(Pool pool in pools)
        {
            Queue<GameObject> poolQueue = new Queue<GameObject>();
            for(int i = 0; i < pool.size; i++)
            {
                GameObject obj = Instantiate(pool.objPrefab);
                obj.SetActive(false);
                poolQueue.Enqueue(obj);
            }
            poolDictionary[pool.tag] = poolQueue;
        }
    }

    // Update is called once per frame
    public GameObject SpawnFromPool(string tag, Vector3 position,  Quaternion rotation)
    {
        if (!poolDictionary.ContainsKey(tag))
            return null;
        GameObject obj = poolDictionary[tag].Dequeue();
        obj.transform.position = position;
        obj.transform.rotation = rotation;
        obj.SetActive(true);
        poolDictionary[tag].Enqueue(obj);
        return obj;
    }
    public void ReturnToPool(GameObject obj)
    {
        if (obj == null) return;
        obj.transform.position = Vector3.zero;
        obj.SetActive(false);
    }
}
