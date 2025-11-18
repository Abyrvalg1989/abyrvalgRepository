// 11/11/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;

[ExecuteInEditMode]
public class RaycastObjectSpawnerEditor : MonoBehaviour
{
    public GameObject objectToSpawn; // Объект для спавна
    public LayerMask raycastLayerMask; // Слой для луча

    private bool isListeningForMouseClick = false;

    [ContextMenu("Start Listening for Mouse Click")]
    public void StartListeningForMouseClick()
    {
        if (objectToSpawn == null)
        {
            Debug.LogError("Object to spawn is not assigned!");
            return;
        }

        isListeningForMouseClick = true;
        SceneView.duringSceneGui += OnSceneGUI;
        Debug.Log("Started listening for left mouse button click. Click to spawn the object.");
    }

    [ContextMenu("Stop Listening for Mouse Click")]
    public void StopListeningForMouseClick()
    {
        isListeningForMouseClick = false;
        SceneView.duringSceneGui -= OnSceneGUI;
        Debug.Log("Stopped listening for left mouse button click.");
    }

    private void OnSceneGUI(SceneView sceneView)
    {
        if (!isListeningForMouseClick) return;

        Event e = Event.current;

        // Проверяем событие нажатия левой кнопки мыши
        if (e.type == EventType.MouseDown && e.button == 0)
        {
            Debug.Log("Left mouse button clicked. Attempting to cast ray from mouse position.");

            // Создаем луч из позиции мыши
            Ray ray = HandleUtility.GUIPointToWorldRay(e.mousePosition);
            Debug.Log($"Ray created at mouse position: {e.mousePosition}");

            if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, raycastLayerMask))
            {
                Debug.Log($"Ray hit object: {hit.collider.gameObject.name} at position {hit.point}");

                Vector3 spawnPosition = hit.point;
                GameObject spawnedObject = Instantiate(objectToSpawn, spawnPosition, Quaternion.identity);
                Undo.RegisterCreatedObjectUndo(spawnedObject, "Spawn Object");
                Debug.Log($"Spawned object '{objectToSpawn.name}' at position {spawnPosition}");
            }
            else
            {
                Debug.Log("Ray did not hit any object.");
            }

            // Обновляем сцену после создания объекта
            e.Use(); // Помечаем событие как использованное
        }
    }
}
