using UnityEngine; //c la bibliothèque unity

public class HelloWorld : MonoBehaviour // : c'est hérite, MonoBehaviour c le contrat
{
    public int m_health;

    
    void Start()
    {
        m_health = 5;
        Debug.Log("Hello World my health is : " + m_health );// pour ecrire dans la console
    }


    void Update()
    {
        
    }
}
