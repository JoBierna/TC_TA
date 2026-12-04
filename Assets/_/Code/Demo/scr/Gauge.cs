using UnityEngine;
using UnityEngine.UI;
using TMPro;


namespace Demo
{
    public class Gauge : MonoBehaviour
    {

        public TextMeshProUGUI m_text;
        public TextMeshProUGUI m_timer;

        public float m_gaugeSpeed = 2f;

        public float m_playerSpeed = 2f;

        public int m_score = 0;

        private Slider _slider;


        void Start()
        {
            _slider = GetComponent<Slider>();
            _slider.value = 1f;               
        }


        void Update()
        {

            _slider.value -= m_gaugeSpeed * Time.deltaTime;

            if(Input.GetKeyDown(KeyCode.Space))
                {
                    _slider.value += m_playerSpeed;
                }

            if(_slider.value > .8f && _slider.value < .85f )
                {
                 m_score++;
                 _slider.fillRect.GetComponent<Image>().color = Color.green;

                }

            else
            {
                 _slider.fillRect.GetComponent<Image>().color = Color.red;
            }
            m_text.text = m_score.ToString();
            m_timer.text = "Time " + (20f - Time.timeSinceLevelLoad);

            if(Time.timeSinceLevelLoad >= 10f)
            {
                
                
                Debug.Log("You lose. Your score is : " + m_score.ToString());
                enabled = false;

            }
        }


    }
}
