using UnityEngine;

namespace Demo
{
    public class Chain : MonoBehaviour
    {

        public GameObject[] m_chain = new GameObject[15];

        public GameObject m_chainBits;

        void Start()
        {

            for (int i = 0; i < m_chain.Length; i++)
            {
                m_chain[i] = Instantiate(m_chainBits,new Vector3(0,i* (-2f),0), Quaternion.identity);


                if (i != 0)
                {
                    m_chain[i].GetComponent<HingeJoint>().connectedBody = m_chain[i - 1].GetComponent<Rigidbody>();
                }

            }

        }

        void Update()
        { 
        
        }
    }
}
