// 11/12/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;

public class MouseRaycastEditor : EditorWindow
{
    private GameObject objectToSpawn; // Object to spawn
    private bool isActive = false; // Activation flag

    [MenuItem("Tools/Mouse Raycast Spawner")]
    public static void ShowWindow()
    {
        GetWindow<MouseRaycastEditor>("Mouse Raycast Spawner");
    }

    private void OnGUI()
    {
        GUILayout.Label("Spawner Settings", EditorStyles.boldLabel);

        // Field to select the object to spawn
        objectToSpawn = (GameObject)EditorGUILayout.ObjectField("Object to Spawn", objectToSpawn, typeof(GameObject), false);

        // Button to activate/deactivate the script
        if (GUILayout.Button(isActive ? "Stop" : "Start"))
        {
            isActive = !isActive;

            if (isActive)
            {
                SceneView.duringSceneGui += OnSceneGUI;
            }
            else
            {
                SceneView.duringSceneGui -= OnSceneGUI;
            }
        }
    }

    private void OnSceneGUI(SceneView sceneView)
    {
        Event e = Event.current;

        // Check if left mouse button is clicked
        if (isActive && e.type == EventType.MouseDown && e.button == 0)
        {
            Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Debug.Log($"Ray hit object: {hit.collider.name}, hit point: {hit.point}");

                if (objectToSpawn != null)
                {
                    // Spawn object at the hit point
                    GameObject spawnedObject = PrefabUtility.InstantiatePrefab(objectToSpawn) as GameObject;
                    if (spawnedObject != null)
                    {
                        Undo.RegisterCreatedObjectUndo(spawnedObject, "Spawn Object");
                        spawnedObject.transform.position = hit.point;
                    }
                }
                else
                {
                    Debug.LogWarning("No object selected for spawning!");
                }
            }
        }
    }

    private void OnDisable()
    {
        // Remove event subscription when the window is closed
        SceneView.duringSceneGui -= OnSceneGUI;
    }
}
