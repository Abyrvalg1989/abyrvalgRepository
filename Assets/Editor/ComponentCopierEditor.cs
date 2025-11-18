// 11/14/2025 AI-Tag
// This was created with the help of Assistant, a Unity Artificial Intelligence product.

using System;
using UnityEditor;
using UnityEngine;

public class ComponentCopierEditor : EditorWindow
{
    private GameObject sourceObject;
    private GameObject targetObject;
    private Component[] sourceComponents;
    private bool[] selectedComponents;

    [MenuItem("Tools/Component Copier")]
    public static void ShowWindow()
    {
        GetWindow<ComponentCopierEditor>("Component Copier");
    }

    private void OnGUI()
    {
        GUILayout.Label("Component Copier", EditorStyles.boldLabel);

        sourceObject = (GameObject)EditorGUILayout.ObjectField("Source Object", sourceObject, typeof(GameObject), true);
        targetObject = (GameObject)EditorGUILayout.ObjectField("Target Object", targetObject, typeof(GameObject), true);

        if (sourceObject != null)
        {
            if (GUILayout.Button("Get Components"))
            {
                sourceComponents = sourceObject.GetComponents<Component>();
                selectedComponents = new bool[sourceComponents.Length];
            }

            if (sourceComponents != null)
            {
                GUILayout.Label("Select Components to Copy:");
                for (int i = 0; i < sourceComponents.Length; i++)
                {
                    selectedComponents[i] = EditorGUILayout.Toggle(sourceComponents[i].GetType().Name, selectedComponents[i]);
                }
            }
        }

        if (sourceComponents != null && targetObject != null)
        {
            if (GUILayout.Button("Copy Selected Components"))
            {
                CopySelectedComponents();
            }
        }
    }

    private void CopySelectedComponents()
    {
        for (int i = 0; i < sourceComponents.Length; i++)
        {
            if (selectedComponents[i])
            {
                Component sourceComponent = sourceComponents[i];
                Component copiedComponent = targetObject.AddComponent(sourceComponent.GetType());

                // Copy all fields and properties
                var fields = sourceComponent.GetType().GetFields();
                foreach (var field in fields)
                {
                    field.SetValue(copiedComponent, field.GetValue(sourceComponent));
                }

                var properties = sourceComponent.GetType().GetProperties();
                foreach (var property in properties)
                {
                    if (property.CanWrite)
                    {
                        property.SetValue(copiedComponent, property.GetValue(sourceComponent));
                    }
                }
            }
        }

        Debug.Log("Components copied successfully!");
    }
}
