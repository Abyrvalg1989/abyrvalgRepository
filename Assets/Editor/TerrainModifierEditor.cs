// 11/14/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;

public class TerrainModifierEditor : EditorWindow
{
    private Terrain terrain;
    private float mountainHeight = 50f;
    private float hillHeight = 20f;
    [SerializeField]  private GameObject[] objectsToPlace;
    private int objectCount = 10;

    [MenuItem("Tools/Terrain Modifier")]
    public static void ShowWindow()
    {
        GetWindow<TerrainModifierEditor>("Terrain Modifier");
    }

    private void OnGUI()
    {
        GUILayout.Label("Настройки модификации террейна", EditorStyles.boldLabel);

        terrain = (Terrain)EditorGUILayout.ObjectField("Террейн", terrain, typeof(Terrain), true);
        mountainHeight = EditorGUILayout.FloatField("Высота гор", mountainHeight);
        hillHeight = EditorGUILayout.FloatField("Высота холмов", hillHeight);

        if (GUILayout.Button("Сделать террейн холмистым"))
        {
            if (terrain != null)
            {
                ModifyTerrain();
            }
            else
            {
                Debug.LogError("Пожалуйста, выберите террейн.");
            }
        }

        GUILayout.Space(10);
        GUILayout.Label("Настройки размещения объектов", EditorStyles.boldLabel);

        SerializedObject serializedObject = new SerializedObject(this);
        SerializedProperty objectsProperty = serializedObject.FindProperty("objectsToPlace");
        EditorGUILayout.PropertyField(objectsProperty, true);
        serializedObject.ApplyModifiedProperties();

        objectCount = EditorGUILayout.IntField("Количество объектов", objectCount);

        if (GUILayout.Button("Расположить объекты"))
        {
            if (terrain != null && objectsToPlace != null && objectsToPlace.Length > 0)
            {
                PlaceObjects();
            }
            else
            {
                Debug.LogError("Пожалуйста, выберите террейн и добавьте объекты для размещения.");
            }
        }
    }

    private void ModifyTerrain()
    {
        TerrainData terrainData = terrain.terrainData;
        int width = terrainData.heightmapResolution;
        int height = terrainData.heightmapResolution;

        float[,] heights = terrainData.GetHeights(0, 0, width, height);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                float normalizedX = (float)x / width;
                float normalizedY = (float)y / height;

                // Расчет расстояния до края террейна
                float distanceToEdge = Mathf.Min(normalizedX, 1 - normalizedX, normalizedY, 1 - normalizedY);

                // Чем ближе к краю, тем выше горы
                if (distanceToEdge < 0.2f)
                {
                    heights[x, y] = Mathf.Lerp(heights[x, y], mountainHeight / terrainData.size.y, 1 - distanceToEdge / 0.2f);
                }
                else
                {
                    // Холмистая местность в центре
                    heights[x, y] = Mathf.PerlinNoise(normalizedX * 10, normalizedY * 10) * (hillHeight / terrainData.size.y);
                }
            }
        }

        terrainData.SetHeights(0, 0, heights);
        Debug.Log("Террейн успешно модифицирован!");
    }

    private void PlaceObjects()
    {
        TerrainData terrainData = terrain.terrainData;
        Vector3 terrainSize = terrainData.size;

        for (int i = 0; i < objectCount; i++)
        {
            // Случайная позиция на террейне
            float randomX = UnityEngine.Random.Range(0, terrainSize.x);
            float randomZ = UnityEngine.Random.Range(0, terrainSize.z);
            float terrainHeight = terrain.SampleHeight(new Vector3(randomX, 0, randomZ));

            // Случайный объект из массива
            GameObject randomObject = objectsToPlace[UnityEngine.Random.Range(0, objectsToPlace.Length)];

            // Создание объекта на террейне
            GameObject placedObject = Instantiate(randomObject);
            placedObject.transform.position = new Vector3(randomX, terrainHeight, randomZ);

            // Установка нижней точки объекта на террейн
            Bounds bounds = placedObject.GetComponent<Renderer>().bounds;
            float objectBottom = bounds.min.y;
            placedObject.transform.position += new Vector3(0, -objectBottom, 0);
        }

        Debug.Log($"{objectCount} объектов успешно размещены на террейне!");
    }
}
