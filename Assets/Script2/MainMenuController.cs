// 05.11.2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("GameScene"); // Замените "GameScene" на название вашей игровой сцены
    }

    public void OpenSettings()
    {
        // Логика открытия настроек
        Debug.Log("Открыть настройки");
    }

    public void ExitGame()
    {
        Debug.Log("Выход из игры");
        Application.Quit();
    }

    public void ShowCredits()
    {
        // Логика отображения информации о разработчиках
        Debug.Log("Показать информацию о разработчиках");
    }

    public void LoadLevelSelection(string ScaneName)
    {
        SceneManager.LoadScene(ScaneName); // Замените на название сцены выбора уровня
    }

    public void OpenHelp()
    {
        // Логика открытия справки
        Debug.Log("Открыть справку");
    }

    public void OpenURL(string url)
    {
        // Метод для открытия URL-адреса в браузере
        Debug.Log($"Открытие URL: {url}");
        Application.OpenURL(url);
    }

    public void OpenMainMenu()
    {
        // Метод для открытия начального меню
        SceneManager.LoadScene("MainMenu"); // Замените "MainMenuScene" на название вашей сцены главного меню
        Debug.Log("Открытие начального меню");
    }
}
