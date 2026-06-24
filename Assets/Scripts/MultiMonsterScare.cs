using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/* * MultiMonsterScare is a script that can be attached to a trigger zone in the game. When the player enters the trigger, 
 * it will spawn multiple instances of a specified monster prefab around the player for a short duration, creating a scary effect.
 * The monsters will randomly teleport around the player at set intervals during the scare duration, and will be destroyed after the scare ends.
 */

    [RequireComponent(typeof(Collider))]
    public class MultiMonsterScare : MonoBehaviour
    {
        [Header("Trigger Settings")]
        [SerializeField] private string playerTag = "MainCamera";
        [SerializeField] private bool onlyTriggerOnce = true;

        [Header("Monster Scare")]
        [SerializeField] private GameObject monsterPrefab;
        [SerializeField] private int monsterCount = 10;
        [SerializeField] private float scareDuration = 3f;
        [SerializeField] private float teleportInterval = 1f;

        [Header("Spawn Area Around Player")]
        [SerializeField] private Transform playerCamera;
        [SerializeField] private float minSpawnDistance = 4f;
        [SerializeField] private float maxSpawnDistance = 12f;
        [SerializeField] private float spawnHeightOffset = 0f;

        [Header("Sound")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip scareSound;
        [Range(0f, 1f)]
        [SerializeField] private float scareSoundVolume = 1f;

        private bool hasTriggered = false;
        private List<GameObject> spawnedMonsters = new List<GameObject>();

        // Ensure the collider is set to trigger mode when the script is added to a GameObject
        private void Reset()
        {
            Collider col = GetComponent<Collider>();
            col.isTrigger = true;
        }

        // Initialize the audio source and player camera references at the start of the game
        private void Start()
        {
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
            }

            if (playerCamera == null && Camera.main != null)
            {
                playerCamera = Camera.main.transform;
            }
        }

        // Detect when the player enters the trigger zone, and start the scare routine if conditions are met
        private void OnTriggerEnter(Collider other)
        {
            if (hasTriggered && onlyTriggerOnce) return;
            if (!other.CompareTag(playerTag)) return;

            hasTriggered = true;
            StartCoroutine(ScareRoutine());
        }

        // Coroutine that handles the entire scare sequence,
        // including playing the sound, spawning monsters,
        // teleporting them around the player, and cleaning up after the scare ends
        private IEnumerator ScareRoutine()
        {
            if (monsterPrefab == null || playerCamera == null) yield break;

            if (audioSource != null && scareSound != null)
            {
                audioSource.PlayOneShot(scareSound, scareSoundVolume);
            }

            SpawnMonsters();

            float timer = 0f;

            while (timer < scareDuration)
            {
                MoveMonstersToRandomPositions();

                yield return new WaitForSeconds(teleportInterval);
                timer += teleportInterval;
            }

            DestroyAllSpawnedMonsters();
        }

        // Spawns the specified number of monsters around the player at random positions within the defined spawn area
        private void SpawnMonsters()
        {
            spawnedMonsters.Clear();

            for (int i = 0; i < monsterCount; i++)
            {
                Vector3 spawnPosition = GetRandomPositionAroundPlayer();

                GameObject monster = Instantiate(monsterPrefab, spawnPosition, Quaternion.identity);

                FacePlayer(monster.transform);

                spawnedMonsters.Add(monster);
            }
        }

        // Teleports all spawned monsters to new random positions around the player, and makes them face the player
        private void MoveMonstersToRandomPositions()
        {
            foreach (GameObject monster in spawnedMonsters)
            {
                if (monster == null) continue;

                monster.transform.position = GetRandomPositionAroundPlayer();
                FacePlayer(monster.transform);
            }
        }

        // Generates a random position around the player within the defined minimum and maximum spawn distances, and applies the height offset
        private Vector3 GetRandomPositionAroundPlayer()
        {
            Vector2 randomCircle = Random.insideUnitCircle.normalized;
            float randomDistance = Random.Range(minSpawnDistance, maxSpawnDistance);

            Vector3 offset = new Vector3(randomCircle.x, 0f, randomCircle.y) * randomDistance;

            Vector3 position = playerCamera.position + offset;
            position.y = playerCamera.position.y + spawnHeightOffset;

            return position;
        }

        // Rotates the monster to face the player, while keeping the y-axis rotation only (so they don't tilt up or down)
        private void FacePlayer(Transform monster)
        {
            Vector3 lookDirection = playerCamera.position - monster.position;
            lookDirection.y = 0f;

            if (lookDirection == Vector3.zero) return;

            monster.rotation = Quaternion.LookRotation(lookDirection);
        }

        // Destroys all spawned monsters and clears the list to clean up after the scare ends
        private void DestroyAllSpawnedMonsters()
        {
            foreach (GameObject monster in spawnedMonsters)
            {
                if (monster != null)
                {
                    Destroy(monster);
                }
            }

            spawnedMonsters.Clear();
        }
   }

