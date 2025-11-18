// 06.11.2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;
// 06.11.2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.


public class EnsureAudioListener : MonoBehaviour
{
    void Awake()
    {
        // Check if there is an AudioListener in the scene
        AudioListener existingListener = FindObjectOfType<AudioListener>();

        if (existingListener == null)
        {
            // If no AudioListener exists, add one to the current GameObject
            gameObject.AddComponent<AudioListener>();
            Debug.Log("No AudioListener found in the scene. Added an AudioListener to the GameObject: " + gameObject.name);
        }
    }
}
