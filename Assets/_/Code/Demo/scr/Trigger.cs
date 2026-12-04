using UnityEngine;

namespace Demo
{
    public class Trigger : MonoBehaviour
    {
        public Transform m_player;
        public Transform m_trap;

        public Rigidbody rb_floor;

        public float m_posX;
        public float m_posY;
        public float m_posZ;


       // private float _newPos;
       void Start()
        {
            rb_floor.useGravity = false;
            rb_floor = GetComponent<Rigidbody>();
        }
        public void OnTriggerEnter(Collider other)
        {
            //Vector3 _newPos = new Vector3(0f, 10f, 0f);
            Instantiate(m_trap, new Vector3(m_posX, m_posY, m_posZ),Quaternion.identity);  //m_player.position + _newPos
            rb_floor.useGravity = true;
            Object.Destroy(other);


        }
    }
}
