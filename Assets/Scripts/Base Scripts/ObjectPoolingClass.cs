using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolingClass : MonoBehaviour
{
    #region Private Variables

    Dictionary<int, List<GameObject>> ObjectPool = new Dictionary<int, List<GameObject>>();

    #endregion

    #region Class Functions
   public void SetupObjectPool(int ID , GameObject Object, int Amount=10)
    {
       List<GameObject> objList = new List<GameObject>();
        bool flag = ObjectPool.ContainsKey(ID);
        for (int i = 0; i < Amount; i++)
        {
            GameObject newObj = Instantiate(Object,this.transform);
            newObj.SetActive(false);

            objList.Add(newObj);
        }

        if (flag)
            ObjectPool[ID].AddRange(objList);
        
        else
            ObjectPool.Add(ID, objList);
               
    }

    public GameObject GetActiveObject(int ID)
    {
        if(!ObjectPool.ContainsKey(ID))
            return null;

        foreach(var obj in ObjectPool[ID])
        {
            if (!obj.activeInHierarchy)
                return obj;
        }
        return null;
    }
    #endregion

    #region Base Functions
    
    #endregion
}
