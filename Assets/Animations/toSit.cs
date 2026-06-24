using UnityEngine;

public class toSit : MonoBehaviour
{
    public Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator.SetTrigger("Sit");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
