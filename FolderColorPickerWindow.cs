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
                FolderColorRepository.Reader.TryGetColor(folderPaths[0], out Color existingColor))
            {
                window.selectedColor = existingColor;
            }

            window.minSize = new Vector2(280f, 100f);
            window.ShowUtility();
        }

        private void OnGUI()
        {
            selectedColor = EditorGUILayout.ColorField(
                new GUIContent("Folder Color"),
                selectedColor,
                showEyedropper: true,
                showAlpha: false,
                hdr: false);

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button($"Apply to {selectedFolderPaths.Count} Folders"))
                {
                    FolderColorRepository.Writer.SetColors(selectedFolderPaths, selectedColor);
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
