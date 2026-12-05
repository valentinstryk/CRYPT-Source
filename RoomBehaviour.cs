using System;
using System.Collections;
using System.Collections.Generic;
using DungeonMaster.Scripts;
using JetBrains.Annotations;
using UnityEngine;

public class RoomBehaviour : MonoBehaviour
{
    [SerializeField] protected GameObject[] walls;
    [SerializeField] protected GameObject[] doors;
    [SerializeField] protected GameObject[] obstacles;
    private readonly HashSet<Enemy> _enemies = new();
    public bool visitedByPlayer = false;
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

    private void Start()
    {
        StartCoroutine(Timer());
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            visitedByPlayer = true;
            //PlayerEnteredRoom?.Invoke(visitedByPlayer);
        }


        if (other.GetComponent<Enemy>() == true)
        {
            _enemies.Add(other.gameObject.GetComponent<Enemy>());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            visitedByPlayer = false;
            // PlayerEnteredRoom?.Invoke(visitedByPlayer);
        }


        if (other.TryGetComponent<Enemy>(out var enemy))
        {
            _enemies.Remove(enemy);
        }
    }


    private bool HasEnemies()
    {
        _enemies.RemoveWhere(enemy => enemy == null || !enemy.gameObject.activeInHierarchy);
        return _enemies.Count > 0;
    }

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (!HasEnemies() && canSpawn)
        {
            roomCleared = true;
        }

        CheckRoomStatus();
    }


    private void CheckRoomStatus()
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


        foreach (Enemy e in _enemies)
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


    private void OnEnable() => Portal.NewLevel += ResetRoomStatus;

    private void OnDisable() => Portal.NewLevel -= ResetRoomStatus;
}