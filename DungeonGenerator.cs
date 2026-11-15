using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DungeonMaster.Scripts
{
    public class DungeonGenerator : MonoBehaviour
    {
        public class Cell
        {
            public bool visited = false;
            public bool[] status = new bool[4];
        }

        public Vector2 size;
        public int startPos = 0;

        private List<Cell> board;

        [SerializeField] private List<GameObject> roomPrefab;
        [SerializeField] private Vector2 offset;
        [SerializeField] private BossFactory boss;
        [SerializeField] private EnemyFactory[] factories;
        [SerializeField] private int treasureRoomsCount;
        [SerializeField] private int commonRoomsCount;
        [SerializeField] private bool isBossRoom;
        [SerializeField] private Vector3 playerStartPos;
        [SerializeField] private PlayerMovement player;


        public int currentCell;

        public void Start()
        {
            MazeGenerator();
        }


        public void ReGenerateRoutine()
        {
            treasureRoomsCount = 0;
            commonRoomsCount = 0;

            isBossRoom = false;
            boss.DestroyMobs();

            foreach (var e in factories)
            {
                e.DestroyMobs();
            }


            foreach (Transform g in transform)
            {
                Destroy(g.gameObject);
            }

            player._characterController.enabled = false;
            player.transform.position = playerStartPos;
            player._characterController.enabled = true;
            Physics.SyncTransforms();


            MazeGenerator();
        }


        void Update()
        {
            if (Input.GetKeyDown(KeyCode.J)) ReGenerateRoutine();
        }

        void GenerateDungeon()
        {
            for (int i = 0; i < size.x; i++)
            {
                for (int j = 0; j < size.y; j++)
                {
                    Cell _currentCell = board[Mathf.FloorToInt(i + j * size.x)];
                    if (_currentCell.visited)
                    {
                        if (Mathf.Approximately(i, size.x - 1) && Mathf.Approximately(j, size.y - 1))
                        {
                            isBossRoom = true;
                        }

                        RoomBehaviour newRoom =
                            Instantiate(roomPrefab[GetRandomRoom()], new Vector3(i * offset.x, 0, -j * offset.y),
                                Quaternion.identity,
                                transform).GetComponent<RoomBehaviour>();
                        newRoom.UpdateRoom(board[Mathf.FloorToInt(i + j * size.x)].status);


                        if (i == 0 && j == 0)
                        {
                            newRoom.visitedByPlayer = true;
                            playerStartPos = newRoom.transform.position;
                        }

                        int randomRange = Random.Range(5, 8);

                        if (Mathf.Approximately(i, size.x - 1) && Mathf.Approximately(j, size.y - 1) &&
                            !newRoom.isTreasureRoom)
                        {
                            boss.SpawnEnemy(new Vector3(newRoom.transform.position.x,
                                newRoom.transform.position.y + 0.50f, newRoom.transform.position.z));
                        }

                        else if (!newRoom.visitedByPlayer && currentCell != startPos)
                        {
                            for (int m = 0; m < randomRange; m++)
                            {
                                Debug.Log("Враги созданы");
                                int randomFactory = Random.Range(0, factories.Length);
                                factories[randomFactory].SpawnEnemy(new Vector3(newRoom.transform.position.x,
                                    newRoom.transform.position.y + 0.60f, newRoom.transform.position.z));
                            }
                        }
                    }
                }
            }
        }

        int GetRandomRoom()
        {
            if (treasureRoomsCount > 0) return 0;
            if (isBossRoom) return 0;
            int randomRange = Random.Range(0, 100) < 15 ? 1 : 0;
            if (randomRange == 1 && commonRoomsCount == 0)
            {
                return 0;
            }

            if (randomRange == 0)
            {
                commonRoomsCount++;
            }


            else
            {
                treasureRoomsCount++;
            }

            return randomRange;
        }

        void MazeGenerator()
        {
            board = new List<Cell>();

            for (int i = 0; i < size.x; i++)
            {
                for (int j = 0; j < size.y; j++)
                {
                    board.Add(new Cell());
                }
            }

            currentCell = startPos;

            Stack<int> path = new Stack<int>();

            int k = 0;
            while (k < 1000)
            {
                k++;
                board[currentCell].visited = true;

                if (currentCell == board.Count - 1)
                {
                    break;
                }

                List<int> neighbors = CheckNeighbors(currentCell);

                if (neighbors.Count == 0)
                {
                    if (path.Count == 0)
                    {
                        break;
                    }
                    else
                    {
                        currentCell = path.Pop();
                    }
                }
                else
                {
                    path.Push(currentCell);
                    int newCell = neighbors[Random.Range(0, neighbors.Count)];
                    if (newCell > currentCell)
                    {
                        if (newCell - 1 == currentCell)
                        {
                            board[currentCell].status[2] = true;
                            currentCell = newCell;
                            board[currentCell].status[3] = true;
                        }
                        else
                        {
                            board[currentCell].status[1] = true;
                            currentCell = newCell;
                            board[currentCell].status[0] = true;
                        }
                    }

                    else
                    {
                        if (newCell + 1 == currentCell)
                        {
                            board[currentCell].status[3] = true;
                            currentCell = newCell;
                            board[currentCell].status[2] = true;
                        }
                        else
                        {
                            board[currentCell].status[0] = true;
                            currentCell = newCell;
                            board[currentCell].status[1] = true;
                        }
                    }
                }
            }

            GenerateDungeon();
        }

        List<int> CheckNeighbors(int cell)
        {
            List<int> neighbors = new List<int>();

            if (cell - size.x >= 0 && !board[Mathf.FloorToInt(cell - size.x)].visited)
            {
                neighbors.Add(Mathf.FloorToInt(cell - size.x));
            }

            if (cell + size.x < board.Count && !board[Mathf.FloorToInt(cell + size.x)].visited)
            {
                neighbors.Add(Mathf.FloorToInt(cell + size.x));
            }

            if ((cell + 1) % size.x != 0 && !board[Mathf.FloorToInt(cell + 1)].visited)
            {
                neighbors.Add(Mathf.FloorToInt(cell + 1));
            }

            if (cell % size.x != 0 && !board[Mathf.FloorToInt(cell - 1)].visited)
            {
                neighbors.Add(Mathf.FloorToInt(cell - 1));
            }

            return neighbors;
        }


        void OnEnable() => Portal.NewLevel += ReGenerateRoutine;

        void OnDisable() =>
            Portal.NewLevel -= ReGenerateRoutine;
    }
}