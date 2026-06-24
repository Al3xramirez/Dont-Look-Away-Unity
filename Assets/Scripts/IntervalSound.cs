using UnityEngine;

public class IntervalSound : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip clip;
    
    public float minInterval = 0.2f;   // when enemy is very close
    public float maxInterval = 2.0f;   // when enemy is far away
    public float beepStartDistance = 20f;    // beyond this, interval stays at max

    private float timer = 0f;
    private bool isBeeping = false;


    void Start()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
        clip = audioSource.clip;
        timer = 0f; // or whatever your starting interval is
    }
    
    void Update()
    {
        bool foundMonster;
        float closestDistance = GetClosestMonsterDistance(out foundMonster);

        // If interval changed, rescale the remaining time
        if (!foundMonster|| closestDistance > beepStartDistance)
        {
            isBeeping = false;
            timer = 0f;
            return;
        }

        isBeeping = true;
        float interval = CalculateInterval(closestDistance);

        timer -= Time.deltaTime;

        if (timer <= 0f)
        {
            audioSource.PlayOneShot(clip);
            timer = interval;
        }
    }

    // Finds the closest StalkerMonster and returns its distance, or -1 if none exist
    private float GetClosestMonsterDistance(out bool foundMonster)
    {
        StalkerMonster[] monsters = FindObjectsByType<StalkerMonster>(FindObjectsSortMode.None);

        foundMonster = false;
        float closestDistance = Mathf.Infinity;

        foreach (StalkerMonster monster in monsters)
        {
            float distance = Vector3.Distance(transform.position, monster.transform.position);

            if (distance < closestDistance)
            {
                closestDistance = distance;
                foundMonster = true;
            }
        }

        return closestDistance;
    }

    // Calculates the beep interval based on the closest distance, using linear interpolation between min and max intervals
    private float CalculateInterval(float closestDistance)
    {
        closestDistance = Mathf.Clamp(closestDistance, 0f, beepStartDistance);

        float t = closestDistance / beepStartDistance;

        // close = minInterval, far within range = maxInterval
        return Mathf.Lerp(minInterval, maxInterval, t);
    }
}
