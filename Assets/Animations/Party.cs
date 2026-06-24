using UnityEngine;

public class Party : MonoBehaviour
{
    public Animator alien;

    public Animator bat;

    public Animator book;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        alien.SetTrigger("Dance");
        bat.SetTrigger("Dance");
        book.SetTrigger("Dance");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}