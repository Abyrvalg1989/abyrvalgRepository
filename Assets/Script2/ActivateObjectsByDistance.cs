// 11/11/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;
using System.Collections;

public class ActivateObjectsByDistance : MonoBehaviour
{
    [Header("Настройки")]
    public GameObject player; // Игрок
    public GameObject[] objectsToCheck; // Массив объектов для проверки
    public float activationDistance = 10.0f; // Максимальное расстояние для активации объектов
    public float checkInterval = 0.2f; // Интервал между проверками (в секундах)

    private void Start()
    {
        if (player == null)
        {
            Debug.LogError("Игрок не назначен!");
            return;
        }

        // Запускаем корутину для проверки объектов
        StartCoroutine(CheckObjectsPeriodically());
    }

    private IEnumerator CheckObjectsPeriodically()
    {
        while (true)
        {
            foreach (GameObject obj in objectsToCheck)
            {
                if (obj == null) continue;

                // Вычисляем расстояние между игроком и объектом
                float distance = Vector3.Distance(player.transform.position, obj.transform.position);

                // Активируем или деактивируем объект в зависимости от расстояния
                if (distance <= activationDistance)
                {
                    if (!obj.activeSelf) // Активируем только если объект не активен
                    {
                        obj.SetActive(true);
                    }
                }
                else
                {
                    if (obj.activeSelf) // Деактивируем только если объект активен
                    {
                        obj.SetActive(false);
                    }
                }
            }

            // Ждем заданный интервал перед следующей проверкой
            yield return new WaitForSeconds(checkInterval);
        }
    }
}
