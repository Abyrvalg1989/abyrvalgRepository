// 11/14/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;

public class ObjectBoundsVisualizerEditor : EditorWindow
{
    private GameObject targetObject; // Объект, границы которого нужно визуализировать
    private float sphereRadius = 0.1f; // Радиус сфер

    [MenuItem("Tools/Object Bounds Visualizer")]
    public static void ShowWindow()
    {
        GetWindow<ObjectBoundsVisualizerEditor>("Object Bounds Visualizer");
    }

    private void OnGUI()
    {
        GUILayout.Label("Настройки визуализации границ объекта", EditorStyles.boldLabel);

        targetObject = (GameObject)EditorGUILayout.ObjectField("Целевой объект", targetObject, typeof(GameObject), true);
        sphereRadius = EditorGUILayout.FloatField("Радиус сферы", sphereRadius);

        if (GUILayout.Button("Визуализировать границы"))
        {
            if (targetObject != null)
            {
                SceneView.duringSceneGui += OnSceneGUI;
                Debug.Log("Визуализация границ включена. Проверьте окно Scene.");
            }
            else
            {
                Debug.LogError("Пожалуйста, выберите целевой объект.");
            }
        }

        if (GUILayout.Button("Очистить визуализацию"))
        {
            SceneView.duringSceneGui -= OnSceneGUI;
            Debug.Log("Визуализация границ отключена.");
        }
    }

    private void OnSceneGUI(SceneView sceneView)
    {
        if (targetObject == null)
        {
            SceneView.duringSceneGui -= OnSceneGUI;
            return;
        }

        Renderer renderer = targetObject.GetComponent<Renderer>();
        if (renderer == null)
        {
            Debug.LogError("Выбранный объект не имеет компонента Renderer. Убедитесь, что объект имеет видимые границы.");
            SceneView.duringSceneGui -= OnSceneGUI;
            return;
        }

        // Получение границ объекта
        Bounds bounds = renderer.bounds;

        // Вычисление точек границ
        Vector3 top = new Vector3(bounds.center.x, bounds.max.y, bounds.center.z);
        Vector3 bottom = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
        Vector3 left = new Vector3(bounds.min.x, bounds.center.y, bounds.center.z);
        Vector3 right = new Vector3(bounds.max.x, bounds.center.y, bounds.center.z);
        Vector3 forward = new Vector3(bounds.center.x, bounds.center.y, bounds.max.z);
        Vector3 back = new Vector3(bounds.center.x, bounds.center.y, bounds.min.z);

        // Отрисовка сфер в каждой точке границы
        Handles.color = Color.red;
        Handles.SphereHandleCap(0, top, Quaternion.identity, sphereRadius, EventType.Repaint);

        Handles.color = Color.blue;
        Handles.SphereHandleCap(0, bottom, Quaternion.identity, sphereRadius, EventType.Repaint);

        Handles.color = Color.green;
        Handles.SphereHandleCap(0, left, Quaternion.identity, sphereRadius, EventType.Repaint);

        Handles.color = Color.yellow;
        Handles.SphereHandleCap(0, right, Quaternion.identity, sphereRadius, EventType.Repaint);

        Handles.color = Color.magenta;
        Handles.SphereHandleCap(0, forward, Quaternion.identity, sphereRadius, EventType.Repaint);

        Handles.color = Color.cyan;
        Handles.SphereHandleCap(0, back, Quaternion.identity, sphereRadius, EventType.Repaint);
    }
}
