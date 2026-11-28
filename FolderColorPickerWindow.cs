using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace FolderColor.Editor
{
    internal sealed class FolderColorPickerWindow : EditorWindow
    {
        [SerializeField] private Color selectedColor = Color.white;
        [SerializeField] private List<string> selectedFolderPaths = new List<string>();

        internal static void Open(List<string> folderPaths)
        {
            var window = CreateInstance<FolderColorPickerWindow>();
            window.titleContent = new GUIContent("Custom Folder Color");
            window.selectedFolderPaths = new List<string>(folderPaths);

            if (folderPaths.Count > 0 &&
                FolderColorStore.TryGetColor(folderPaths[0], out Color existingColor))
            {
                window.selectedColor = existingColor;
            }

            window.ShowModalUtility();
        }

        private void OnGUI()
        {
            selectedColor = EditorGUILayout.ColorField("Folder Color", selectedColor);

            GUILayout.FlexibleSpace();
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Apply"))
                {
                    FolderColorStore.SetColors(selectedFolderPaths, selectedColor);
                    EditorApplication.RepaintProjectWindow();
                    Close();
                }

                if (GUILayout.Button("Cancel"))
                {
                    Close();
                }
            }
        }
    }
}
