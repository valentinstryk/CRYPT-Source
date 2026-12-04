using System;
using System.Collections;
using System.Collections.Generic;
using DungeonMaster.Scripts;
using JetBrains.Annotations;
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
    public bool canSpawn = false;

    public static event Action<bool> PlayerEnteredRoom;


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
           // PlayerEnteredRoom?.Invoke(visitedByPlayer);
        }


        if (other.GetComponent<Enemy>() == true)
        {
            enemies.Add(other.gameObject.GetComponent<Enemy>());
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            visitedByPlayer = false;
           // PlayerEnteredRoom?.Invoke(visitedByPlayer);
        }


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

    private IEnumerator Timer()
    {
        canSpawn = false;
        yield return new WaitForSeconds(2f);
        canSpawn = true;
    }

    private void ResetRoomStatus()
    {
        canSpawn = false;
        roomCleared = false;
        visitedByPlayer = false;
    }


    void OnEnable() => Portal.NewLevel += ResetRoomStatus;

    void OnDisable() => Portal.NewLevel -= ResetRoomStatus;
}