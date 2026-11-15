using System.Collections;
using System.Collections.Generic;
using DungeonMaster.Scripts;
using UnityEngine;

public class RoomBehaviour : MonoBehaviour
{
    public GameObject[] walls;
    public GameObject[] doors;
    public GameObject[] obstacles;
    public bool visitedByPlayer = false;
    public HashSet<Enemy> enemies = new();
    public bool roomCleared = false;
    public bool isTreasureRoom = false;
    public int treasureRoomsCount = 0;
    public float nextTimeToCheck = 10f;
    public float zeroTimer = 0;
    public bool canSpawn = false;


    public virtual void UpdateRoom(bool[] openedEntrances)
    {
        for (int i = 0; i < openedEntrances.Length; i++)
        {
            doors[i].SetActive(openedEntrances[i]);
            walls[i].SetActive(!openedEntrances[i]);
        }
    }

    void Start()
    {
        StartCoroutine(Timer());
    }


    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            visitedByPlayer = true;
        }


        if (other.GetComponent<Enemy>() == true)
        {
            enemies.Add(other.gameObject.GetComponent<Enemy>());
            Debug.Log(gameObject.name + enemies.Count);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<Enemy>(out var enemy))
        {
            enemies.Remove(enemy);
        }
    }


    public bool HasEnemies()
    {
        enemies.RemoveWhere(enemy => enemy == null || !enemy.gameObject.activeInHierarchy);
        return enemies.Count > 0;
    }

    void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (!HasEnemies() && canSpawn)
        {
            roomCleared = true;
        }

        CheckRoomStatus();
    }


    void CheckRoomStatus()
    {
        switch (visitedByPlayer)
        {
            case true when !roomCleared:
            {
                foreach (var d in obstacles)
                {
                    d.GetComponent<BoxCollider>().enabled = true;
                }

                break;
            }
            case true when roomCleared:
            {
                foreach (var d in obstacles)
                {
                    d.GetComponent<BoxCollider>().enabled = false;
                }

                break;
            }
        }


        foreach (Enemy e in enemies)
        {
            e.playerEnteredRoom = visitedByPlayer;
        }
    }

    public IEnumerator Timer()
    {
        canSpawn = false;
        yield return new WaitForSeconds(2f);
        canSpawn = true;
    }

    void ResetRoomStatus()
    {
        canSpawn = false;
        roomCleared = false;
        visitedByPlayer = false;
    }

    void OnEnable() => Portal.NewLevel += ResetRoomStatus;

    void OnDisable() => Portal.NewLevel -= ResetRoomStatus;
}