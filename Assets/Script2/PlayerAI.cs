// 11/11/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;
// 11/11/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.


public class PlayerAI : MonoBehaviour
{
    [Header("Настройки стрельбы")]
    public Transform pointerForShoot; // Точка, из которой будет исходить луч
    public GameObject effectForShoot; // Эффект выстрела (например, частицы)
    public float reloadTime = 1.0f;   // Время перезарядки в секундах
    public int playerDamage = 10; // Урон игрока
    public float rayOffset = 0.5f; // Смещение для дополнительных лучей
    public LayerMask raycastLayerMask; // Слой для луча
    public float maxTargetDistance = 10.0f; // Максимальная дистанция до врага
    public float angleThreshold = 30.0f; // Угол, в пределах которого игрок должен смотреть на врага

    private float lastShootTime; // Время последнего выстрела

    public void StartShooting()
    {
        if (effectForShoot != null)
        {
            effectForShoot.SetActive(true);
            lastShootTime = Time.time;

            // Поиск ближайшего врага
            GameObject nearestEnemy = FindNearestEnemy();
            if (nearestEnemy != null)
            {
                Vector3 directionToEnemy = (nearestEnemy.transform.position - transform.position).normalized;
                float angleToEnemy = Vector3.Angle(transform.forward, directionToEnemy);

                // Проверяем, находится ли враг в пределах угла и расстояния
                if (angleToEnemy <= angleThreshold && Vector3.Distance(transform.position, nearestEnemy.transform.position) <= maxTargetDistance)
                {
                    // Поворачиваемся к врагу
                    transform.rotation = Quaternion.LookRotation(directionToEnemy);
                    Debug.Log($"Повернулись к врагу: {nearestEnemy.name}");
                }
                else
                {
                    Debug.Log("Ближайший враг вне зоны видимости или слишком далеко.");
                }
            }
            else
            {
                Debug.Log("Врагов поблизости не найдено.");
            }
        }
        else
        {
            Debug.LogWarning("EffectForShoot is not assigned!");
        }
    }

    public void StopShooting()
    {
        if (effectForShoot != null)
        {
            effectForShoot.SetActive(false);
        }
        else
        {
            Debug.LogWarning("EffectForShoot is not assigned!");
        }
    }

    public void Shoot()
    {
        if (pointerForShoot == null)
        {
            Debug.LogError("PointerForShoot is not assigned!");
            return;
        }

        // Проверяем, прошло ли достаточно времени для перезарядки
        if (Time.time >= lastShootTime + reloadTime)
        {
            // Обновляем время последнего выстрела
            lastShootTime = Time.time;

            // Получаем глобальные координаты точки и направления
            Vector3 globalPosition = pointerForShoot.position;
            Vector3 globalForward = pointerForShoot.TransformDirection(Vector3.forward);

            // Массив смещений для дополнительных лучей
            Vector3[] offsets = new Vector3[]
            {
                Vector3.zero, // Центр
                pointerForShoot.right * rayOffset, // Вправо
                -pointerForShoot.right * rayOffset, // Влево
                pointerForShoot.up * rayOffset, // Вверх
                -pointerForShoot.up * rayOffset // Вниз
            };

            foreach (var offset in offsets)
            {
                // Создаем луч с учетом смещения
                Ray ray = new Ray(globalPosition + offset, globalForward);
                RaycastHit hit;

                Debug.DrawRay(ray.origin, ray.direction * 100, Color.red, 10.0f); // Рисуем луч на сцене
                Debug.Log($"Ray created at position: {ray.origin}, direction: {ray.direction}");

                if (Physics.Raycast(ray, out hit, 20, raycastLayerMask))
                {
                    Debug.Log($"Ray hit object: {hit.collider.name} at position {hit.point}");

                    // Проверяем, есть ли у объекта тэг "enemy"
                    if (hit.collider.CompareTag("enemy"))
                    {
                        // Пытаемся получить компонент ZombieAI
                        ZombieAI zombieAI = hit.collider.GetComponent<ZombieAI>();
                        if (zombieAI != null)
                        {
                            // Вызываем метод TakeDamage с передачей урона игрока
                            zombieAI.TakeDamage(playerDamage);
                            Debug.Log($"Enemy '{hit.collider.name}' took {playerDamage} damage.");
                            break; // Прерываем цикл, если луч попал в врага
                        }
                        else
                        {
                            Debug.LogWarning($"Object {hit.collider.name} has tag 'enemy', but no ZombieAI component!");
                        }
                    }
                }
                else
                {
                    Debug.Log("Ray did not hit any object.");
                }
            }

            // Выводим сообщение в лог
            Debug.Log("Shoot completed.");
        }
        else
        {
          //  Debug.Log("Перезарядка еще не завершена");
        }
    }

    private GameObject FindNearestEnemy()
    {
        // Получаем список всех объектов с тэгом "enemy"
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("enemy");
        GameObject nearestEnemy = null;
        float minDistance = float.MaxValue;

        foreach (GameObject enemy in enemies)
        {
            // Вычисляем расстояние в глобальных координатах
            float distance = Vector3.Distance(transform.position, enemy.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }
    private void FixedUpdate()
    {
        // Здесь можно добавить логику, если потребуется
    }
}
