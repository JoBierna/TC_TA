using JetBrains.Annotations;
using UnityEngine;

namespace Demo
{
    public class Chain : MonoBehaviour
    {
        public Transform m_spawnPoint;

        public GameObject[] m_chain = new GameObject[15];

        public Transform m_surfaceSpawn;

        public GameObject m_chainBits;

        void Start()
        {
            m_spawnPoint = GetComponent<Transform>();
            m_spawnPoint.transform.parent = m_surfaceSpawn.transform;


            for (int i = 0; i < m_chain.Length; i++)
            {
                m_chain[i] = Instantiate(m_chainBits, m_spawnPoint.position + new Vector3(0, i* (-2f), 0), Quaternion.identity);

                if(i != 0)   //(i > 0) 
                {
                    m_chain[i].GetComponent<HingeJoint>().connectedBody = m_chain[i - 1].GetComponent<Rigidbody>();
                    //m_chain[i].AddComponent<HingeJoint>().connectedBody = m_chain[i - 1].GetComponent<Rigidbody>();
                }


                if (i==0)
                {
                    m_chain[i].transform.parent = m_spawnPoint.transform;
                }

            }

        }

        void Update()
        { 
        
        }
    }
}
