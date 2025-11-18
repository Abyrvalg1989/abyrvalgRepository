// 11/11/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;
using System.Collections;
using UnityEngine.InputSystem;
// 07.11.2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.


public class ZombieAI : MonoBehaviour
{
    [Header("Настройки зомби")]
    public float walkDistance = 10f; // Дистанция, на которой зомби начинает идти к игроку
    public float attackDistance = 2f; // Дистанция для атаки
    public float moveSpeed = 2f; // Скорость движения зомби
    public int health = 100; // Количество жизней зомби

    [Header("Настройки смерти")]
    public GameObject deathSpawnObject; // Объект, который создается при смерти
    public float destroyDelay = 4f; // Задержка перед уничтожением объекта

    private Transform playerTransform; // Трансформ игрока
    private Animator animator; // Аниматор зомби
    private bool isDead = false; // Флаг смерти
    private Collider zombieCollider; // Коллайдер зомби

    private void Start()
    {
        // Находим объект игрока через PlayerInput
        PlayerInput playerInput = FindObjectOfType<PlayerInput>();
        if (playerInput != null)
        {
            playerTransform = playerInput.transform;
        }
        else
        {
            Debug.LogError("PlayerInput не найден в сцене!");
        }

        // Получаем компонент Animator
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError("Animator не найден на объекте зомби!");
        }

        // Получаем компонент Collider
        zombieCollider = GetComponent<Collider>();
        if (zombieCollider == null)
        {
            Debug.LogError("Collider не найден на объекте зомби!");
        }
    }

    private void Update()
    {
        if (isDead || playerTransform == null) return;

        // Рассчитываем дистанцию до игрока
        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        if (distanceToPlayer <= attackDistance)
        {
            // Если дистанция меньше или равна дистанции для удара, включаем анимацию удара
            animator.SetBool("IsWalking", false);
            animator.SetBool("Attack", true);
        }
        else if (distanceToPlayer <= walkDistance)
        {
            // Если дистанция меньше или равна дистанции для ходьбы, включаем анимацию ходьбы и движемся к игроку
            animator.SetBool("IsWalking", true);
            animator.SetBool("Attack", false);
            MoveTowardsPlayer();
        }
        else
        {
            // Если игрок далеко, зомби стоит на месте
            animator.SetBool("IsWalking", false);
        }

        // Зомби всегда смотрит на игрока
        LookAtPlayer();
    }

    private void MoveTowardsPlayer()
    {
        Vector3 direction = (playerTransform.position - transform.position).normalized;
        transform.position += direction * moveSpeed * Time.deltaTime;
    }

    private void LookAtPlayer()
    {
        Vector3 direction = (playerTransform.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;

        // Отключаем коллайдер
        if (zombieCollider != null)
        {
            zombieCollider.enabled = false;
        }

        // Включаем анимацию смерти
        animator.SetBool("dead", true);

        // Создаем объект при смерти
        if (deathSpawnObject != null)
        {
            Instantiate(deathSpawnObject, transform.position, Quaternion.identity);
        }

        // Уничтожаем объект после задержки
        StartCoroutine(DestroyAfterDelay());
    }

    private IEnumerator DestroyAfterDelay()
    {
        yield return new WaitForSeconds(destroyDelay);
        Destroy(gameObject);
    }
}
