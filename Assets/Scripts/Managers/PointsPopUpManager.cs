using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PointsPopUpManager : MonoBehaviour
{
    List<GameObject> SpawnedObjects = new List<GameObject>();
    public GameObject PopUpPrefab;
    public ObjectPoolingClass ObjectPool;
    public static PointsPopUpManager Instance;
    public int SpawnAmount;

    #region Base Functions
    private void Awake()
    {

        if (Instance == null)
        {
            Instance = this;
        }

    }
    private void Start()
    {
        InitialisePool();
    }
    #endregion

    #region Class Functions

    public void DespawnObject(GameObject obj) 
    { 
        obj.SetActive(false);
        SpawnedObjects.Remove(obj); 
    } 
    public void SpawnPopUp(string score, Vector3 position)
    {
        position.x += 1f;
        position.y += 1f;
        var newObj = ObjectPool.GetActiveObject(0);
        if (newObj != null)
        {
            newObj.GetComponent<TMP_Text>().text = $"+{score}";
            newObj.transform.position = position;
            newObj.SetActive(true);
            SpawnedObjects.Add(newObj);
        }
    }
    void InitialisePool()
    {
        ObjectPool.SetupObjectPool(0, PopUpPrefab,SpawnAmount);
    }

    #endregion
}
