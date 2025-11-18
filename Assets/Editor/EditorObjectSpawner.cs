// 04.11.2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;

[ExecuteInEditMode]
public class EditorObjectSpawner : MonoBehaviour
{
    public GameObject objectToSpawn; // Объект, который нужно клонировать
    public float radius = 5f; // Радиус круга
    public int numberOfObjects = 10; // Количество объектов

    public void SpawnObjectsInEditor()
    {
        if (objectToSpawn == null)
        {
            Debug.LogWarning("Необходимо назначить объект для создания копий!");
            return;
        }

        for (int i = 0; i < numberOfObjects; i++)
        {
            // Генерация случайной позиции в круге
            Vector2 randomPoint = UnityEngine.Random.insideUnitCircle * radius;
            Vector3 spawnPosition = new Vector3(transform.position.x + randomPoint.x, transform.position.y, transform.position.z + randomPoint.y);

            // Создание копии объекта
            GameObject newObject = Instantiate(objectToSpawn, spawnPosition, Quaternion.identity);

            // Назначение имени для нового объекта
            newObject.name = $"{objectToSpawn.name}_Clone_{i}";

            // Устанавливаем созданный объект как дочерний для текущего объекта
            newObject.transform.parent = transform;
        }
    }
}

[CustomEditor(typeof(EditorObjectSpawner))]
public class EditorObjectSpawnerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        EditorObjectSpawner spawner = (EditorObjectSpawner)target;

        if (GUILayout.Button("Spawn Objects"))
        {
            spawner.SpawnObjectsInEditor();
        }
    }
}
