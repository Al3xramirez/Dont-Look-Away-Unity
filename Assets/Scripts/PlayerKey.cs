using UnityEngine;

public class PlayerKey : MonoBehaviour
{
    public static PlayerKey Instance { get; private set; }

    private bool hasKey = false;

    public bool HasKey => hasKey;

    private void Awake()
    {
        Instance = this;
    }

    public void PickUpKey()
    {
        hasKey = true;
        Debug.Log("Player picked up the key.");
    }

    public void UseKey()
    {
        hasKey = false;
        Debug.Log("Player used the key.");
    }
}