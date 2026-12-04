using UnityEngine;

namespace Demo
{
    public class TheTrap : MonoBehaviour
    {
        public Transform m_theTrapPrefab;

        public Transform m_spawnPoint;

        public void OnTriggerEnter(Collider other)
        {
            if(other.CompareTag("Player"))                                             //(other.tag == "Player")
            {
            //Vector3 trapPosition = GetComponent<Transform>().position;
            //trapPosition.y += 10f;
            //trapPosition.x += -15f;
            Instantiate(m_theTrapPrefab, m_spawnPoint.position, Quaternion.identity);
            }
        }
    }
}
