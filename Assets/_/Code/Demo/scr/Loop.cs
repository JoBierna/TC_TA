using UnityEngine;
using System.Collections.Generic;
using Codice.CM.SEIDInfo;

namespace Demo
{
    [RequireComponent(typeof(Animator))]
    public class Loop : MonoBehaviour
    {
        
        public List<string> m_sentence; // <> pour ajouter un type 
        public Animator m_animator;

        void Start()
        {
            /*for(int iterator = 0; iterator < 100; iterator ++) //loop tant que pas arivé à 100 on joue la boucle quand fini augmente variable joue boucle jusqu'a condition atteinte.
             {
                 if(iterator % 2 ==0)
                 {
                     Debug.Log("coucou");
                 }
             }*/

            //for (int i = 0; i<m_sentence.Count; i++)
            //{
            //    Debug.Log(m_sentence[i]);
            //}

            m_animator = GetComponent<Animator>();
        }

        void Update()
        {
                m_animator.SetBool("isJumping", Input.GetKey(KeyCode.Space));
                m_animator.SetBool("isHit", Input.GetKey(KeyCode.H));
        }
    }
}

