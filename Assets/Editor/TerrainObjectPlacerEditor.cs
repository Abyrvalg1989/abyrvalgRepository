// 11/14/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
// 11/14/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.


public class TerrainObjectPlacerEditor : EditorWindow
{
    [SerializeField] private GameObject[] objectsToPlace; // Массив объектов для размещения
    private int objectCount = 10; // Количество объектов для размещения
    private float centerOffset = 100f; // Смещение от границ террейна (по умолчанию 100)
    private float placementRadius = 5f; // Радиус проверки на наличие других объектов
    private Terrain terrain; // Террейн, который будет найден автоматически
    private List<GameObject> placedObjects = new List<GameObject>(); // Список созданных объектов

    [MenuItem("Tools/Terrain Object Placer")]
    public static void ShowWindow()
    {
        GetWindow<TerrainObjectPlacerEditor>("Terrain Object Placer");
    }

    private void OnGUI()
    {
        GUILayout.Label("Настройки размещения объектов на террейне", EditorStyles.boldLabel);

        SerializedObject serializedObject = new SerializedObject(this);
        SerializedProperty objectsProperty = serializedObject.FindProperty("objectsToPlace");
        EditorGUILayout.PropertyField(objectsProperty, true);
        serializedObject.ApplyModifiedProperties();

        objectCount = EditorGUILayout.IntField("Количество объектов", objectCount);
        centerOffset = EditorGUILayout.FloatField("Смещение от границ (по умолчанию 100)", centerOffset);
        placementRadius = EditorGUILayout.FloatField("Радиус проверки на наличие других объектов", placementRadius);

        if (GUILayout.Button("Найти террейн"))
        {
            FindTerrainInScene();
        }

        if (terrain != null)
        {
            GUILayout.Label($"Найден террейн: {terrain.name}", EditorStyles.helpBox);
        }
        else
        {
            GUILayout.Label("Террейн не найден. Нажмите 'Найти террейн'.", EditorStyles.helpBox);
        }

        if (GUILayout.Button("Разместить объекты"))
        {
            if (terrain != null && objectsToPlace != null && objectsToPlace.Length > 0)
            {
                PlaceObjectsOnTerrain();
            }
            else
            {
                Debug.LogError("Пожалуйста, убедитесь, что террейн найден и добавьте объекты для размещения.");
            }
        }
    }

    private void FindTerrainInScene()
    {
        Terrain[] terrains = FindObjectsOfType<Terrain>();
        if (terrains.Length > 0)
        {
            terrain = terrains[0]; // Предполагаем, что террейн один
            Debug.Log($"Террейн найден: {terrain.name}");
        }
        else
        {
            Debug.LogError("Террейн не найден на сцене.");
            terrain = null;
        }
    }

    private void PlaceObjectsOnTerrain()
    {
        TerrainData terrainData = terrain.terrainData;
        Vector3 terrainPosition = terrain.transform.position; // Глобальная позиция террейна
        Vector3 terrainSize = terrainData.size;

        for (int i = 0; i < objectCount; i++)
        {
            // Случайная позиция на террейне с учетом смещения от границ
            float randomX = UnityEngine.Random.Range(terrainPosition.x + centerOffset, terrainPosition.x + terrainSize.x - centerOffset);
            float randomZ = UnityEngine.Random.Range(terrainPosition.z + centerOffset, terrainPosition.z + terrainSize.z - centerOffset);
            float terrainHeight = terrain.SampleHeight(new Vector3(randomX, 0, randomZ)) + terrainPosition.y;

            Vector3 creationPoint = new Vector3(randomX, terrainHeight, randomZ);

            // Проверка на наличие других объектов в радиусе
            Collider[] colliders = Physics.OverlapSphere(creationPoint, placementRadius);
            bool canPlace = true;

            foreach (var collider in colliders)
            {
                if (collider.gameObject != terrain.gameObject) // Игнорируем террейн
                {
                    canPlace = false;
                    break;
                }
            }

            // Проверка на минимальное расстояние до уже созданных объектов
            foreach (var placedObject in placedObjects)
            {
                Renderer placedRenderer = placedObject.GetComponent<Renderer>();
                Renderer newObjectRenderer = objectsToPlace[UnityEngine.Random.Range(0, objectsToPlace.Length)].GetComponent<Renderer>();

                if (placedRenderer != null && newObjectRenderer != null)
                {
                    float placedObjectRadius = placedRenderer.bounds.extents.magnitude;
                    float newObjectRadius = newObjectRenderer.bounds.extents.magnitude;

                    float distanceBetweenCenters = Vector3.Distance(creationPoint, placedObject.transform.position);
                    float combinedBoundaryDistance = placedObjectRadius + newObjectRadius;

                    if (distanceBetweenCenters < combinedBoundaryDistance)
                    {
                        canPlace = false;
                        break;
                    }
                }
                else
                {
                    Debug.LogError("Один из объектов не имеет компонента Renderer. Убедитесь, что все объекты имеют компонент Renderer.");
                    canPlace = false;
                    break;
                }
            }

            if (canPlace)
            {
                // Случайный объект из массива
                GameObject randomObject = objectsToPlace[UnityEngine.Random.Range(0, objectsToPlace.Length)];

                // Создание объекта на террейне
                GameObject placedObject = Instantiate(randomObject);
                placedObject.transform.position = creationPoint;

                // Добавляем созданный объект в массив
                placedObjects.Add(placedObject);

                // Проверка тега "Tree"
                if (placedObject.CompareTag("Tree"))
                {
                    placedObject.transform.position = new Vector3(placedObject.transform.position.x, 0, placedObject.transform.position.z);
                    Debug.Log($"Объект {placedObject.name} имеет тег 'Tree', его позиция по Y установлена в 0.");
                }
                else
                {
                    // Найти нижнюю точку объекта и сдвинуть его так, чтобы нижняя граница совпадала с точкой создания
                    Renderer renderer = placedObject.GetComponent<Renderer>();
                    if (renderer != null)
                    {
                        Bounds bounds = renderer.bounds;
                        float distanceToBottom = bounds.extents.y; // Расстояние от центра до нижней границы
                        Vector3 bottomPoint = placedObject.transform.position - new Vector3(0, distanceToBottom, 0);

                        // Сдвиг объекта так, чтобы его нижняя граница совпадала с точкой создания
                        placedObject.transform.position += creationPoint - bottomPoint;
                    }
                    else
                    {
                        Debug.LogError($"Объект {randomObject.name} не имеет компонента Renderer. Убедитесь, что объект имеет компонент Renderer.");
                        DestroyImmediate(placedObject);
                    }
                }
            }
            else
            {
                Debug.Log($"Объект не был создан в точке {creationPoint}, так как в радиусе {placementRadius} уже есть другой объект или расстояние до существующего объекта меньше суммы расстояний до границ объектов.");
            }
        }

        Debug.Log($"{placedObjects.Count} объектов успешно размещены на террейне!");
    }
}
