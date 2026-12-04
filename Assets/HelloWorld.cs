using UnityEngine; //c la bibliothèque unity

public class HelloWorld : MonoBehaviour // : c'est hérite, MonoBehaviour c le contrat
{
    public int m_health;
    private bool _isAlive;

    void Start()
    {
        Debug.Log("Hello World");// pour ecrire dans la console
    }


    void Update()
    {
        
    }
}
