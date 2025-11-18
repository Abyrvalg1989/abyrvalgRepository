// 11/11/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;

public class Pickup : MonoBehaviour
{
    [Header("Effects")]
    public GameObject particleEffectPrefab; // Assign particle system prefab in Inspector

    [Header("Motion Settings")]
    public float rotationSpeed = 100f; // Rotation speed in degrees per second
    public float bobbingAmount = 0.1f; // Amplitude of bobbing motion
    public float bobbingSpeed = 1f; // Speed of bobbing motion

    private Vector3 startPosition;
    private float timer;

    private void Awake()
    {
        // Adjust position to be 0.5 units higher
        transform.position += new Vector3(0, 0.5f, 0);
    }

    private void Start()
    {
        // Remember the original position of the GameObject
        startPosition = transform.position;
    }

    private void Update()
    {
        // Rotate the object around its up axis
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);

        // Create a bobbing motion up and down
        timer += Time.deltaTime * bobbingSpeed;
        float newY = startPosition.y + Mathf.Sin(timer) * bobbingAmount;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the colliding object has the "Player" tag
        if (other.CompareTag("Player"))
        {
            // Instantiate the particle effect
            if (particleEffectPrefab != null)
            {
                Instantiate(particleEffectPrefab, transform.position, Quaternion.identity);
            }

            // Find the BonusProgressBar component in the scene
            BonusProgressBar bonusProgress = FindObjectOfType<BonusProgressBar>();
            if (bonusProgress != null)
            {
                // Call the CollectBonus method
                bonusProgress.CollectBonus();
            }
            else
            {
                Debug.LogWarning("BonusProgressBar component not found in the scene!");
            }

            // Destroy the star
            Destroy(gameObject);
        }
    }
}
