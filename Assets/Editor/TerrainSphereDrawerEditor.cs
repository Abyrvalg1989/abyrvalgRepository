// 11/14/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;

public class TerrainSphereDrawerEditor : EditorWindow
{
    private Terrain terrain; // Террейн, на котором будут рисоваться сферы
    private int sphereCount = 10; // Количество сфер для рисования
    private const float sphereRadius = 1f; // Радиус сфер
    private static readonly string SphereTag = "EditorSphere"; // Тег для рисованных сфер

    [MenuItem("Tools/Terrain Sphere Drawer")]
    public static void ShowWindow()
    {
        GetWindow<TerrainSphereDrawerEditor>("Terrain Sphere Drawer");
    }

    private void OnGUI()
    {
        GUILayout.Label("Настройки рисования сфер на террейне", EditorStyles.boldLabel);

        terrain = (Terrain)EditorGUILayout.ObjectField("Террейн", terrain, typeof(Terrain), true);
        sphereCount = EditorGUILayout.IntField("Количество сфер", sphereCount);

        if (GUILayout.Button("Нарисовать сферы"))
        {
            if (terrain != null)
            {
                DrawSpheresOnTerrain();
            }
            else
            {
                Debug.LogError("Пожалуйста, выберите террейн.");
            }
        }
    }

    private void DrawSpheresOnTerrain()
    {
        // Удаляем все ранее нарисованные сферы
        ClearDrawnSpheres();

        TerrainData terrainData = terrain.terrainData;
        Vector3 terrainPosition = terrain.transform.position; // Глобальная позиция террейна
        Vector3 terrainSize = terrainData.size;

        for (int i = 0; i < sphereCount; i++)
        {
            // Случайная позиция на террейне в глобальных координатах
            float randomX = UnityEngine.Random.Range(terrainPosition.x, terrainPosition.x + terrainSize.x);
            float randomZ = UnityEngine.Random.Range(terrainPosition.z, terrainPosition.z + terrainSize.z);
            float terrainHeight = terrain.SampleHeight(new Vector3(randomX, 0, randomZ)) + terrainPosition.y;

            Vector3 spherePosition = new Vector3(randomX, terrainHeight, randomZ);

            // Рисуем сферу синего цвета
            DrawEditorSphere(spherePosition, Color.blue, sphereRadius);
        }

        Debug.Log($"{sphereCount} синих сфер успешно нарисованы на террейне!");
    }

    private void ClearDrawnSpheres()
    {
        GameObject[] spheres = GameObject.FindGameObjectsWithTag(SphereTag);
        foreach (GameObject sphere in spheres)
        {
            DestroyImmediate(sphere);
        }
    }

    private void DrawEditorSphere(Vector3 position, Color color, float radius)
    {
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.transform.position = position;
        sphere.transform.localScale = Vector3.one * radius;
        sphere.GetComponent<Renderer>().material.color = color;

        // Удаляем коллайдер, чтобы он не мешал
        DestroyImmediate(sphere.GetComponent<Collider>());

        // Устанавливаем тег для последующего удаления
        sphere.tag = SphereTag;
    }
}
