// 07.11.2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using System.IO;

public class ScreenshotCreator : MonoBehaviour
{
    public string folderName = "Screenshots"; // Folder name for saving screenshots
    public Vector2[] resolutions = new Vector2[] // List of resolutions
    {
        new Vector2(1920, 1080), // Full HD
        new Vector2(1280, 720), // HD
        new Vector2(800, 600)   // Standard resolution
    };

    private Camera mainCamera;
    private InputAction screenshotAction;

    void Awake()
    {
        // Initialize the InputAction for screenshot
        screenshotAction = new InputAction("TakeScreenshot", binding: "<Keyboard>/p");
        screenshotAction.performed += ctx => TakeScreenshots();
        screenshotAction.Enable();
    }

    void Start()
    {
        // Get the main camera
        mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogError("Main camera not found in the scene!");
        }

        // Create the folder if it doesn't exist
        string folderPath = Path.Combine(Application.dataPath, folderName);
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
            Debug.Log($"Folder created: {folderPath}");
        }
    }

    void OnDestroy()
    {
        // Disable the InputAction when the object is destroyed
        screenshotAction.Disable();
    }

    void TakeScreenshots()
    {
        string folderPath = Path.Combine(Application.dataPath, folderName);

        for (int i = 0; i < resolutions.Length; i++)
        {
            Vector2 resolution = resolutions[i];

            // Set the camera resolution
            mainCamera.targetTexture = new RenderTexture((int)resolution.x, (int)resolution.y, 24);

            // Render the camera to the texture
            RenderTexture.active = mainCamera.targetTexture;
            mainCamera.Render();

            // Create a texture to store the screenshot
            Texture2D screenshot = new Texture2D((int)resolution.x, (int)resolution.y, TextureFormat.RGB24, false);
            screenshot.ReadPixels(new Rect(0, 0, resolution.x, resolution.y), 0, 0);
            screenshot.Apply();

            // Save the screenshot to the folder
            byte[] bytes = screenshot.EncodeToPNG();
            string fileName = $"Screenshot_{resolution.x}x{resolution.y}_{System.DateTime.Now:yyyyMMdd_HHmmss}.png";
            File.WriteAllBytes(Path.Combine(folderPath, fileName), bytes);

            Debug.Log($"Screenshot saved: {fileName}");

            // Cleanup
            RenderTexture.active = null;
            mainCamera.targetTexture = null;
            Destroy(screenshot);
        }
    }
}
