using UnityEngine;
using UnityEngine.SceneManagement;

namespace DungeonMaster.Scripts
{
    public class RestartScene : MonoBehaviour
    {
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }
}