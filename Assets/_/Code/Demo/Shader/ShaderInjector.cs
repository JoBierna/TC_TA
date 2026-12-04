using UnityEngine;

namespace Demo
{
    [ExecuteAlways]
    public class ShaderInjector : MonoBehaviour
    {
        public Transform m_transform;
        void Start()
        {
            m_transform = GetComponent<Transform>();
        }
        void Update()
        {
            Shader.SetGlobalVector("_Position", m_transform.position);
        }

    }
}
