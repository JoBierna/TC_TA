using UnityEngine;


namespace Demo
{
    public class Accessing : MonoBehaviour
    {
        private Transform _myTransform;
        public float m_speed;
        //public bool m_isAlive;

        void Start()
        {
            m_speed = m_speed * 2;
            _myTransform = GetComponent<Transform>();
        }
        void Update()
        {
           /* if(m_isAlive == true)
            {
            _myTransform.Rotate(Vector3.right*m_speed*Time.deltaTime);
            _myTransform.Translate(Vector3.up*m_speed* Time.deltaTime);
            }
            */
             if(Input.GetKey(KeyCode.Space))
             {
              _myTransform.Rotate(Vector3.right*m_speed*Time.deltaTime);
             }

        }

    }
}
