// 05.11.2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
// 04.11.2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.


public class BonusProgressBar : MonoBehaviour
{
    [SerializeField] private Image progressBar; // Ссылка на затемнённое изображение (звезда)
    [SerializeField] private int maxBonuses = 10; // Максимальное количество бонусов
    private int currentBonuses = 0; // Текущее количество собранных бонусов

    private void Start()
    {
        if (progressBar != null)
        {
            // Устанавливаем начальное значение заполнения
            progressBar.fillAmount = 0f;
        }
        else
        {
            Debug.LogError("Прогресс-бар не назначен!");
        }
    }

    // Метод для увеличения прогресса при сборе бонуса
    public void CollectBonus()
    {
        if (currentBonuses < maxBonuses)
        {
            currentBonuses++;

            // Вычисляем заполнение как отношение текущих бонусов к максимальному количеству
            float fillAmount = (float)currentBonuses / maxBonuses;
            progressBar.fillAmount = fillAmount;

            Debug.Log($"Бонус собран! Текущее заполнение: {fillAmount * 100}%");

            // Проверяем, если прогресс-бар заполнен
            if (currentBonuses >= maxBonuses)
            {
                Debug.Log("Все бонусы собраны!");
                // Здесь можно добавить логику, например, переход на следующий уровень
            }
          
        }
        else
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}
