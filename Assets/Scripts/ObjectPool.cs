using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class PrefabEntry
{
    public string prefabID;
    public GameObject prefab;
}

public class ObjectPool : MonoBehaviour
{
    #region Singleton
    public static ObjectPool instance;
    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogWarning("More than one instance of Object Pool found!");
            return;
        }

        instance = this;
    }
    #endregion

    public PrefabEntry[] prefabRegistry;
    List<GameObject> pooledObjects = new List<GameObject>();

    public GameObject Create(GameObject objectName, Vector3 spawnPoint, Quaternion rotation)
    {
        string objName = objectName.name;

        if (pooledObjects.Find(x => x.name == objName))
        {
            int selectedPooledObj = pooledObjects.FindIndex(x => x.name == objName);
            GameObject newObj = pooledObjects[selectedPooledObj];
            newObj.transform.position = spawnPoint;
            newObj.transform.rotation = rotation;
            newObj.SetActive(true);
            pooledObjects.RemoveAt(selectedPooledObj);
            return newObj;
        }
        else
        {
            GameObject newObj = Instantiate(objectName, spawnPoint, rotation);
            newObj.name = objName;
            return newObj;
        }
    }

    public GameObject LoadObject(SaveData data)
    {
        foreach (PrefabEntry entry in prefabRegistry)
        {
            if (entry.prefabID.ToUpper().Equals(data.id))
            {
                if  (data.scale.magnitude > Vector2.one.magnitude)
                {
                    Ship tankShip = new ShipBuilder()
                    .SetPrefab(entry.prefab)
                    .AssignSpeed(1f)
                    .AssignSize(2)
                    .AssignPoints(10)
                    .AssignHealth(4)
                    .Build(data.position, data.rotation);
                    tankShip.Move();
                    return tankShip.gameObject;
                }
                else
                {
                    Ship fastShip = new ShipBuilder()
                    .SetPrefab(entry.prefab)
                    .AssignSpeed(2.5f)
                    .AssignSize(1)
                    .AssignPoints(3)
                    .AssignHealth(1)
                    .Build(data.position, data.rotation);
                    fastShip.Move();
                    return fastShip.gameObject;
                }
            }
        }

        return null;
    }

    public GameObject Remove(GameObject gameObj)
    {
        if (gameObj != null)
        {
            gameObj.transform.position = Vector3.zero;
            pooledObjects.Add(gameObj);
            gameObj.SetActive(false);
        }

        return gameObj;
    }
}
