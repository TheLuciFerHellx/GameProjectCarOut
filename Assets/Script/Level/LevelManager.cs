using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using TMPro;
using UnityEngine.Video;
using Unity.VisualScripting;

public class LevelManager : MonoBehaviour 
{
    public static LevelManager Instance;
    public List<LevelData> allLevels; // Drag all your level SOs here

    public SpawnCars carSpawner;
    public SpawnPassengers spawnPassengers;
    private int currentLevelIndex = 0;

    public List<ParkingSlotManger> parkingSlotMangers;

    public ParkingGameManager parkingGameManager;

    public TextMeshProUGUI LevelTxt;
    public TextMeshProUGUI LevelTxtOnmainScreen;

     void Awake() 
    {
        // Setup Singleton
        if (Instance == null) {
            Instance = this;
            // DontDestroyOnLoad(gameObject); // Optional: keep manager between scenes
        } else {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        LoadLevel();
    }
    public void CompleteLevel() 
    {
        currentLevelIndex++;
        // if (currentLevelIndex < allLevels.Count) {
        //     LoadLevel();
        // } else {
        //     Debug.Log("All Levels Completed!");
        // }
        LoadLevel();
    }

    // public void RestartLevel()
    // {
    //     Debug.Log("Restarting level: " + allLevels[currentLevelIndex].levelNumber);
    //     foreach (CarMover car in spawnPassengers.TotalCarsSpawn)
    //     {
    //         if (car != null)
    //         {
    //             // Reset any car-specific logic here (e.g., stop engines, clear paths)
    //             // Then send the physical GameObject to your pool
    //             ObjectPool.Instance.AddToPool(car.gameObject);
    //             // car.gameObject.transform.position = new Vector3(0,0,0);
    //         }
    //     }
    //     foreach (Passenger p in parkingGameManager.waitingPassengers)
    //     {
    //         if (p != null)
    //         {
    //             // Reset any car-specific logic here (e.g., stop engines, clear paths)
    //             // Then send the physical GameObject to your pool
    //             ObjectPool.Instance.AddToPool(p.gameObject);
    //             // p.gameObject.transform.position = new Vector3(0,0,0);
    //         }
    //     }
    //     foreach(var p in parkingSlotMangers)
    //     {
    //         p.isOccupied = false;
    //         p.isReserved = false;
    //         p.parkedCarType = ColorOfCarAndPassengers.None;
    //     }
        
    //     LoadLevel();
    // }

    #region ResetLevel
    public void RestartLevel()
    {
        // 1. Clear Cars (Loop backwards to avoid IndexOutOfRange)
        if (spawnPassengers.TotalCarsSpawn != null)
        {
            for (int i = spawnPassengers.TotalCarsSpawn.Count - 1; i >= 0; i--)
            {
                CarMover car = spawnPassengers.TotalCarsSpawn[i];
                if (car != null)
                {
                    ObjectPool.Instance.AddToPool(car.gameObject);
                }
            }
            spawnPassengers.TotalCarsSpawn.Clear();
        }

        // 2. Clear Waiting Passengers
        if (parkingGameManager.waitingPassengers != null)
        {
            for (int i = parkingGameManager.waitingPassengers.Count - 1; i >= 0; i--)
            {
                Passenger p = parkingGameManager.waitingPassengers[i];
                if (p != null)
                {
                    ObjectPool.Instance.AddToPool(p.gameObject);
                }
            }
            parkingGameManager.waitingPassengers.Clear();
        }

        // 3. Reset Slots
        foreach(var p in parkingSlotMangers)
        {
            p.isOccupied = false;
            p.isReserved = false;
            p.parkedCarType = ColorOfCarAndPassengers.None;
        }
        
        // 4. Reload Level (Index remains the same)
        LoadLevel();
    }
    #endregion

    // public void LoadLevel()
    // {
    //     LevelData currentLevel = allLevels[currentLevelIndex];

    //     // IMPORTANT: Push the new data into your Spawner script
    //     carSpawner.currentLevelData = currentLevel;

    //     Debug.Log("Now playing level: " + currentLevel.levelNumber);
        
    //     LevelTxt.text = "Level - "+currentLevel.levelNumber.ToString();
    //     LevelTxtOnmainScreen.text = "Level - "+currentLevel.levelNumber.ToString();

    //     ParkingGameManager.Instance.ResetForNewLevel();

    //     StartCoroutine(LevelLoadSequence());
        
    // }
    
    #region InfinityLevel
    public void LoadLevel()
    {
        LevelData currentLevel;

        // Use handmade levels first
        if (currentLevelIndex < allLevels.Count)
        {
            currentLevel = allLevels[currentLevelIndex];
        }
        else
        {
            // Generate random level
            currentLevel = CreateRandomLevel(currentLevelIndex + 1);
        }

        carSpawner.currentLevelData = currentLevel;

        Debug.Log("Now playing level: " + currentLevel.levelNumber);

        LevelTxt.text = "Level - " + currentLevel.levelNumber;
        LevelTxtOnmainScreen.text = "Level - " + currentLevel.levelNumber;

        //  currentLevelIndex++; 

        ParkingGameManager.Instance.ResetForNewLevel();

        StartCoroutine(LevelLoadSequence());
    }

    LevelData CreateRandomLevel(int levelNumber)
    {
        LevelData level = ScriptableObject.CreateInstance<LevelData>();

        level.levelNumber = levelNumber;

        // Random cars between 3 and 9
        level.carsToSpawn = Random.Range(3, 25);

        return level;
    }   
    #endregion

    IEnumerator LevelLoadSequence()
    {
        // 1. IMPORTANT: Reset the game state BEFORE starting spawning
        // ParkingGameManager.Instance.ResetForNewLevel();
        // Clear old data
        spawnPassengers.TotalCarsSpawn.Clear();
        
        yield return new WaitForSeconds(0.5f);

        // Spawn Cars
        carSpawner.SpawnCarAsPerLevelNeed();
        
        yield return new WaitForSeconds(0.2f);

        // Spawn Passengers
        spawnPassengers.PassengerToSpawnBasedOnCarSpawn();

        // 2. IMPORTANT: Wait one more frame to ensure the list is actually filled
        yield return new WaitForEndOfFrame();

        // 3. Now let the game check for the win condition
        ParkingGameManager.Instance.isLevelLoading = false;
    }
        
    // IEnumerator ClearSpawnCarData()
    // {
    //     spawnPassengers.TotalCarsSpawn.Clear();
    //     yield return new WaitForSeconds(1f);
    // }
    // IEnumerator FirstCarWillSpawn()
    // {
    //     carSpawner.SpawnCarAsPerLevelNeed();
    //     yield return new WaitForSeconds(1f);
    // }
    // IEnumerator SecondBasedOnCarPassengerWillSpawn()
    // {
    //     yield return new WaitForSeconds(1f);
    //     spawnPassengers.PassengerToSpawnBasedOnCarSpawn();
    // }
}
