using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
   public static ObjectPool Instance;

   public List<GameObject> pool = new List<GameObject>();

    private void Awake()
   {
       // This allows any script to find this specific ObjectPool
       Instance = this;
   }

   public void AddToPool(GameObject obj)
    {
        obj.SetActive(false);
        obj.transform.position = new Vector3(22,1,38);
        pool.Add(obj);
    }

    // public GameObject GetFromPool(GameObject prefab)
    // {
    //     for (int i = 0; i < pool.Count; i++)
    //     {
    //         // Check if the pooled object is inactive and matches the prefab name
    //         if (!pool[i].activeInHierarchy && pool[i].name.StartsWith(prefab.name))
    //         {
    //             return pool[i];
    //         }
    //     }
    //     return null; // No available object found
    // }

    public CarMover GetCarFromPool(CarMover prefab)
    {
        for (int i = 0; i < pool.Count; i++)
        {
            if (!pool[i].activeInHierarchy && pool[i].name.Contains(prefab.name))
            {
                return pool[i].GetComponent<CarMover>();
            }
        }
        return null;
    }

    public Passenger GetPassengerFromPool(Passenger passenger)
    {
        for(int i=0; i<pool.Count; i++)
        {
            if(!pool[i].activeInHierarchy && pool[i].name.Contains(passenger.name))
            {
                return pool[i].GetComponent<Passenger>();
            }
        }
        return null;
    }
}
