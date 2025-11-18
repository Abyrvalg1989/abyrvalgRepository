// 11/14/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using StarterAssets;
// 11/14/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.


public class CameraLookTouchHandler : MonoBehaviour
{
    private int activeTouchId = -1; // ID активного тача
    private Vector2 touchStartPosition;

    [Header("Starter Assets Input")]
    public StarterAssetsInputs starterAssetsInputs; // Ссылка на StarterAssetsInputs

    private void Start()
    {
        // Если StarterAssetsInputs не назначен в инспекторе или объект не активен, ищем его на сцене
        if (starterAssetsInputs == null || !starterAssetsInputs.gameObject.activeSelf)
        {
            starterAssetsInputs = FindObjectOfType<StarterAssetsInputs>();
            if (starterAssetsInputs == null || !starterAssetsInputs.gameObject.activeSelf)
            {
                Debug.LogError("StarterAssetsInputs не найден или объект, на котором он активен, отключен. Убедитесь, что он добавлен и активен.");
            }
        }
    }

    private void Update()
    {
        // Проверяем ввод через сенсорный экран
        if (Touchscreen.current != null)
        {
            foreach (var touch in Touchscreen.current.touches)
            {
                if (touch.phase.ReadValue() == UnityEngine.InputSystem.TouchPhase.Began)
                {
                    // Проверяем, находится ли касание над элементом UI с слоем "CameraLookTouch"
                    if (IsPointerOverUIElement(touch.position.ReadValue(), out string objectName))
                    {
                        activeTouchId = touch.touchId.ReadValue(); // Запоминаем ID тача
                        touchStartPosition = touch.position.ReadValue();

                        // Логируем название объекта
                        // Debug.Log($"Касание элемента UI: {objectName}, Touch ID: {activeTouchId}");
                    }
                }

                // Если тач активен, обрабатываем только его
                if (activeTouchId == touch.touchId.ReadValue())
                {
                    HandleTouch(touch.position.ReadValue(), touch.phase.ReadValue(), touch.touchId.ReadValue());
                }
            }
        }
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            HandleTouch(Mouse.current.position.ReadValue(), UnityEngine.InputSystem.TouchPhase.Began, -1);
        }
        else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            HandleTouch(Mouse.current.position.ReadValue(), UnityEngine.InputSystem.TouchPhase.Moved, -1);
        }
        else if (Mouse.current != null && Mouse.current.leftButton.wasReleasedThisFrame)
        {
            HandleTouch(Mouse.current.position.ReadValue(), UnityEngine.InputSystem.TouchPhase.Ended, -1);
        }
    }

    private void HandleTouch(Vector2 position, UnityEngine.InputSystem.TouchPhase phase, int touchId)
    {
        switch (phase)
        {
            case UnityEngine.InputSystem.TouchPhase.Began:
                // Начало тача уже обработано в Update
                break;

            case UnityEngine.InputSystem.TouchPhase.Moved:
                if (activeTouchId == touchId)
                {
                    // Обрабатываем перемещение
                    Vector2 pointerDelta = GetPointerDelta(touchId);
                    // Debug.Log($"Pointer Delta: {pointerDelta}");

                    // Обновляем значение LookInput в StarterAssetsInputs
                    if (starterAssetsInputs != null && starterAssetsInputs.gameObject.activeSelf)
                    {
                        pointerDelta.y = -pointerDelta.y; // Инвертируем ось Y для движения камеры
                        starterAssetsInputs.LookInput(pointerDelta);
                    }
                }
                break;

            case UnityEngine.InputSystem.TouchPhase.Ended:
                if (activeTouchId == touchId)
                {
                    if (starterAssetsInputs != null && starterAssetsInputs.gameObject.activeSelf)
                    {
                        // Передаем нулевой вектор в LookInput при отпускании
                        starterAssetsInputs.LookInput(Vector2.zero);
                    }
                    activeTouchId = -1; // Сбрасываем ID активного тача
                }
                break;
        }
    }

    public static Vector2 GetPointerDelta(int touchId)
    {
        Vector2 delta = Vector2.zero;

        // МЫШЬ
        if (Mouse.current != null && touchId == -1)
        {
            delta = Mouse.current.delta.ReadValue();
            if (delta != Vector2.zero)
                return delta;
        }

        // ТАЧ (по конкретному ID тача)
        if (Touchscreen.current != null)
        {
            foreach (var touch in Touchscreen.current.touches)
            {
                if (touch.touchId.ReadValue() == touchId && touch.press.isPressed)
                {
                    delta = touch.delta.ReadValue();
                    if (delta != Vector2.zero)
                        return delta;
                }
            }
        }

        return Vector2.zero;
    }

    private bool IsPointerOverUIElement(Vector2 screenPosition, out string objectName)
    {
        PointerEventData pointerEventData = new PointerEventData(EventSystem.current)
        {
            position = screenPosition
        };

        var raycastResults = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(pointerEventData, raycastResults);

        foreach (var result in raycastResults)
        {
            if (result.gameObject.layer == LayerMask.NameToLayer("CameraLookTouch"))
            {
                objectName = result.gameObject.name; // Получаем имя объекта
                return true;
            }
        }

        objectName = null;
        return false;
    }
}
