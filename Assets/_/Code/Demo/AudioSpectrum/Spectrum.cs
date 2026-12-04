using UnityEngine;

namespace Demo
{
    [RequireComponent(typeof(AudioSource))]
    public class Spectrum : MonoBehaviour
    
    {
        public AudioSource m_audioSource;
        public float[] m_samples = new float[512];

        public Transform[] m_bars = new Transform[512];
        public Transform m_barModel;


        void Start()
        {
            m_audioSource = GetComponent<AudioSource>();

            for (int i = 0; i < m_samples.Length; i++)
            {
                m_bars[i] = Instantiate(m_barModel, new Vector3(i*1.1f,0,0), Quaternion.identity);
            }

        }

        // Update is called once per frame
        void Update()
        {
            m_audioSource.GetSpectrumData(m_samples, 0, FFTWindow.BlackmanHarris);
            for(int i =0; i<m_samples.Length; i ++)
            {
                //float positonX = m_bars.position(x,y,z);  si utilisation position
                m_bars[i].localScale = new Vector3(1f, m_samples[i]*1000f, 1f);
            }
        }
    }
}
