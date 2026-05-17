using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class SpawnPassengers : MonoBehaviour
{
    public ParkingGameManager parkingGameManagerSCripts;
    public List<CarMover> TotalCarsSpawn;

    public GameObject BluePassenger;
    public GameObject RedPassenger;
    public GameObject GreenPassenger;
    public GameObject WhitePassenger;
    public GameObject OrangePassenger;    

    void Start()
    {
        // foreach(CarMover car in TotalCarsSpawn)
        // {
        //     GameObject prefabToSpawn = null;
        //     if(car.carType == Color.Red)
        //     {
        //         prefabToSpawn = RedPassenger;
        //     }
        //     else if(car.carType == Color.Blue)
        //     {
        //         prefabToSpawn = BluePassenger;
        //     }
        //     else if(car.carType == Color.Green)
        //     {
        //         prefabToSpawn = GreenPassenger;
        //     }
        //     else if(car.carType == Color.white)
        //     {
        //         prefabToSpawn = WhitePassenger;
        //     }
        //     else if(car.carType == Color.oranage)
        //     {
        //         prefabToSpawn = OrangePassenger;
        //     }

        //     if(prefabToSpawn != null)
        //     {
        //         Debug.Log("Spawning");
        //         for(int i=0; i<car.CapacityOfPassengers; i++)
        //         {
        //             GameObject passengers = Instantiate(prefabToSpawn);

        //             Passenger passenger = passengers.GetComponent<Passenger>();

        //             parkingGameManagerSCripts.waitingPassengers.Add(passenger);
        //         }
        //     }
        // }
        PassengerToSpawnBasedOnCarSpawn();
    }

    public void PassengerToSpawnBasedOnCarSpawn()
    {
         foreach(CarMover car in TotalCarsSpawn)
        {
            GameObject prefabToSpawn = null;
            if(car.carType == ColorOfCarAndPassengers.Red)
            {
                prefabToSpawn = RedPassenger;
            }
            else if(car.carType == ColorOfCarAndPassengers.Blue)
            {
                prefabToSpawn = BluePassenger;
            }
            else if(car.carType == ColorOfCarAndPassengers.Green)
            {
                prefabToSpawn = GreenPassenger;
            }
            else if(car.carType == ColorOfCarAndPassengers.white)
            {
                prefabToSpawn = WhitePassenger;
            }
            else if(car.carType == ColorOfCarAndPassengers.oranage)
            {
                prefabToSpawn = OrangePassenger;
            }

            if(prefabToSpawn != null)
            {
                Debug.Log("Spawning");
                for(int i=0; i<car.CapacityOfPassengers; i++)
                {
                    Passenger passengerPool = ObjectPool.Instance.GetPassengerFromPool(prefabToSpawn.GetComponent<Passenger>());
                    Passenger currentPassenger;

                    // if(passengerPool == null)
                    // {
                    //     GameObject passengers = Instantiate(prefabToSpawn, new Vector3(22,1,38),Quaternion.identity);
                    //     Passenger passenger = passengers.GetComponent<Passenger>();
                    //     parkingGameManagerSCripts.waitingPassengers.Add(passenger);
                        
                    // }
                    // else
                    // {
                    //     passengerPool.gameObject.SetActive(true);
                    //     parkingGameManagerSCripts.waitingPassengers.Add(passengerPool);
                    // }
                    if (passengerPool == null)
                    {
                        GameObject obj = Instantiate(prefabToSpawn, new Vector3(22, 1, 38), Quaternion.identity);
                        currentPassenger = obj.GetComponent<Passenger>();
                    }
                    else
                    {
                        currentPassenger = passengerPool;
                        currentPassenger.gameObject.SetActive(true);
                    }

                    parkingGameManagerSCripts.waitingPassengers.Add(currentPassenger);
                }
            }
        }
        // --- SHUFFLE LOGIC ---
        // ShuffleWaitingList(parkingGameManagerSCripts.waitingPassengers);
    }

    // private void ShuffleWaitingList(List<Passenger> list)
    // {
    //     for (int i = 0; i < list.Count; i++)
    //     {
    //         Passenger temp = list[i];
    //         int randomIndex = Random.Range(i, list.Count);
    //         list[i] = list[randomIndex];
    //         list[randomIndex] = temp;
    //     }
    // }
    private void ShuffleWaitingList(List<Passenger> list)
    {
        // Need at least 2 passengers to perform a swap
        if (list == null || list.Count < 2) return;

        // Pick two completely random, different spots in the list
        int indexA = UnityEngine.Random.Range(0, list.Count);
        int indexB = UnityEngine.Random.Range(0, list.Count);

        // Ensure we don't pick the exact same person
        while (indexA == indexB)
        {
            indexB = UnityEngine.Random.Range(0, list.Count);
        }

        // Perform exactly one single swap
        Passenger temp = list[indexA];
        list[indexA] = list[indexB];
        list[indexB] = temp;
    }
}


