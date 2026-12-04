using UnityEngine;

namespace Demo
{
    public class CollisionChecker : MonoBehaviour
    {
        public Transform m_explosionPrefab;

        public void OnCollisionEnter(Collision collision)
        {
            Instantiate(m_explosionPrefab, collision.contacts[0].point, Quaternion.identity);

        }
    }
}
