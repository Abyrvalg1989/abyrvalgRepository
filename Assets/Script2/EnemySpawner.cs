// 11/11/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Настройки спавна врагов")]
    public GameObject enemyPrefab; // Префаб врага
    public float spawnDistance = 10.0f; // Дистанция для спавна врага
    public float returnDistance = 15.0f; // Дистанция для возврата возможности спавна
    public float checkInterval = 5.0f; // Интервал проверки расстояния в секундах

    private PlayerAI player; // Ссылка на компонент PlayerAI
    private bool canSpawnEnemy = true; // Возможность создавать врага

    private void Start()
    {
        // Ищем объект игрока по компоненту PlayerAI
        player = FindObjectOfType<PlayerAI>();

        if (player == null)
        {
           // Debug.LogError("PlayerAI component not found in the scene!");
            return;
        }

        // Запускаем проверку расстояния каждые 5 секунд
        InvokeRepeating(nameof(CheckDistanceToPlayer), 0, checkInterval);
    }

    private void CheckDistanceToPlayer()
    {
        if (player == null) return;

        // Вычисляем дистанцию до игрока
        float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);
        //Debug.Log($"Distance to player: {distanceToPlayer}");

        if (distanceToPlayer <= spawnDistance)
        {
            if (canSpawnEnemy)
            {
                SpawnEnemy();
                canSpawnEnemy = false; // Отключаем возможность спавна врага
            }
        }
        else if (distanceToPlayer > returnDistance)
        {
            canSpawnEnemy = true; // Включаем возможность спавна врага
          //  Debug.Log("Enemy spawn enabled.");
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null)
        {
          //  Debug.LogError("EnemyPrefab is not assigned!");
            return;
        }

        // Создаем врага в позиции текущего объекта
        GameObject spawnedEnemy = Instantiate(enemyPrefab, transform.position, transform.rotation);
      //  Debug.Log($"Enemy spawned at position: {transform.position}");
    }
}
