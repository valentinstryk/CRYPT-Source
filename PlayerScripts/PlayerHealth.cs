using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonMaster.Scripts
{
    public class PlayerHealth : MonoBehaviour
    {
        public int _hp;
        public Slider slider;
        public TextMeshProUGUI text;
        public int _maxHp = 6;

        private void Awake()
        { 
            _hp = _maxHp;
        }

      /*  public void HitPlayer(int damage)
        {
            _hp -= damage;
            slider.value = _hp;
            text.text = slider.value.ToString();
            if (_hp <= 0)
            {
                Debug.Log("Игра Окончена");
                Destroy(gameObject);
            }
        }
        */
      
    }
}