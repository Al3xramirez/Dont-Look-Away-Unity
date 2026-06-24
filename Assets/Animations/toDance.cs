using UnityEngine;

public class toDance : MonoBehaviour
{
    public Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator.SetTrigger("Dance");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}