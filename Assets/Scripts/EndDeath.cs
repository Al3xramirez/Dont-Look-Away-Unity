using UnityEngine;
using UnityEngine.SceneManagement;

public class EndDeath : MonoBehaviour
{
    public GameManager gameManager;

    [Header("Scene Transition")]
    [Tooltip("Time in seconds before returning to the main menu.")]
    public float delayBeforeMenu = 5f;
    

    public void endofDeath()
    {
        Debug.Log("End death from hands script 1");
        GameManager.Instance.endDeath();
        Debug.Log("End death from hands script 2");
        Invoke("LoadMainMenu", delayBeforeMenu);
    }
    
    public void Stab1()
    {
        AudioManager.Instance.PlayStab1();
    }

    public void Stab2()
    {
        AudioManager.Instance.PlayStab2();
    }

    public void BoneBreak()
    {
        AudioManager.Instance.PlayBoneCrack();
    }
 
    private void LoadMainMenu()
    {
        // Loads the very first scene (index 0) in your Build Settings
        SceneManager.LoadScene(0); 
    }
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
