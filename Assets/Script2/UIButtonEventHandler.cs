// 11/10/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class UIButtonEventHandler : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [Header("Настройки событий")]
    public UnityEvent onButtonDown; // Событие при нажатии
    public UnityEvent onButtonHold; // Событие при удержании
    public UnityEvent onButtonUp;   // Событие при отпускании

    private bool isHolding = false;

    // Событие при нажатии кнопки
    public void OnPointerDown(PointerEventData eventData)
    {
        isHolding = true;
      
        onButtonDown?.Invoke(); // Вызов метода, связанного с событием нажатия
    }

    // Событие при отпускании кнопки
    public void OnPointerUp(PointerEventData eventData)
    {
        isHolding = false;
       
        onButtonUp?.Invoke(); // Вызов метода, связанного с событием отпускания
    }

    // Событие при выходе курсора из кнопки (перестает удерживать)
    public void OnPointerExit(PointerEventData eventData)
    {
        if (isHolding)
        {
            isHolding = false;
           
        }
    }

    void Update()
    {
        if (isHolding)
        {
           
            onButtonHold?.Invoke(); // Вызов метода, связанного с событием удержания
        }
    }
}
