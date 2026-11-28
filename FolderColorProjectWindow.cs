using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace FolderColor.Editor
{
    public static class FolderColorProjectWindow
    {
        [MenuItem("Assets/Folder Color/Red", false, 2000)]
        private static void SetRed() => SetSelectedFoldersColor(new Color(0.95f, 0.22f, 0.20f, 1f));

        [MenuItem("Assets/Folder Color/Orange", false, 2001)]
        private static void SetOrange() => SetSelectedFoldersColor(new Color(1.00f, 0.55f, 0.13f, 1f));

        [MenuItem("Assets/Folder Color/Yellow", false, 2002)]
        private static void SetYellow() => SetSelectedFoldersColor(new Color(1.00f, 0.85f, 0.20f, 1f));

        [MenuItem("Assets/Folder Color/Green", false, 2003)]
        private static void SetGreen() => SetSelectedFoldersColor(new Color(0.30f, 0.75f, 0.32f, 1f));

        [MenuItem("Assets/Folder Color/Blue", false, 2004)]
        private static void SetBlue() => SetSelectedFoldersColor(new Color(0.25f, 0.50f, 0.95f, 1f));

        [MenuItem("Assets/Folder Color/Purple", false, 2005)]
        private static void SetPurple() => SetSelectedFoldersColor(new Color(0.58f, 0.36f, 0.95f, 1f));

        [MenuItem("Assets/Folder Color/Gray", false, 2006)]
        private static void SetGray() => SetSelectedFoldersColor(new Color(0.48f, 0.52f, 0.58f, 1f));

        [MenuItem("Assets/Folder Color/Pink", false, 2007)]
        private static void SetPink() => SetSelectedFoldersColor(new Color(0.91f, 0.24f, 0.55f, 1f));

        [MenuItem("Assets/Folder Color/Cyan", false, 2008)]
        private static void SetCyan() => SetSelectedFoldersColor(new Color(0.08f, 0.78f, 0.91f, 1f));

        [MenuItem("Assets/Folder Color/Teal", false, 2009)]
        private static void SetTeal() => SetSelectedFoldersColor(new Color(0.08f, 0.72f, 0.65f, 1f));

        [MenuItem("Assets/Folder Color/Brown", false, 2010)]
        private static void SetBrown() => SetSelectedFoldersColor(new Color(0.60f, 0.35f, 0.16f, 1f));

        [MenuItem("Assets/Folder Color/Black", false, 2011)]
        private static void SetBlack() => SetSelectedFoldersColor(new Color(0.12f, 0.14f, 0.18f, 1f));

        [MenuItem("Assets/Folder Color/Custom...", false, 2012)]
        private static void SetCustomColor()
        {
            FolderColorPickerWindow.Open(GetSelectedFolderPaths());
        }

        [MenuItem("Assets/Folder Color/Clear", false, 2020)]
        private static void Clear() => ClearSelectedFoldersColor();

        [MenuItem("Assets/Folder Color/Red", true)]
        [MenuItem("Assets/Folder Color/Orange", true)]
        [MenuItem("Assets/Folder Color/Yellow", true)]
        [MenuItem("Assets/Folder Color/Green", true)]
        [MenuItem("Assets/Folder Color/Blue", true)]
        [MenuItem("Assets/Folder Color/Purple", true)]
        [MenuItem("Assets/Folder Color/Gray", true)]
        [MenuItem("Assets/Folder Color/Pink", true)]
        [MenuItem("Assets/Folder Color/Cyan", true)]
        [MenuItem("Assets/Folder Color/Teal", true)]
        [MenuItem("Assets/Folder Color/Brown", true)]
        [MenuItem("Assets/Folder Color/Black", true)]
        [MenuItem("Assets/Folder Color/Custom...", true)]
        [MenuItem("Assets/Folder Color/Clear", true)]
        private static bool ValidateFolderColorMenu() => GetSelectedFolderPaths().Count > 0;

        private static void SetSelectedFoldersColor(Color color)
        {
            List<string> folderPaths = GetSelectedFolderPaths();
            FolderColorStore.SetColors(folderPaths, color);
            EditorApplication.RepaintProjectWindow();
        }

        private static void ClearSelectedFoldersColor()
        {
            List<string> folderPaths = GetSelectedFolderPaths();
            FolderColorStore.ClearColors(folderPaths);
            EditorApplication.RepaintProjectWindow();
        }

        private static List<string> GetSelectedFolderPaths()
        {
            var folderPaths = new List<string>();

            foreach (string guid in Selection.assetGUIDs)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);

                if (!string.IsNullOrEmpty(path) &&
                    AssetDatabase.IsValidFolder(path) &&
                    !folderPaths.Contains(path))
                {
                    folderPaths.Add(path);
                }
            }

            foreach (Object selectedObject in Selection.objects)
            {
                string path = AssetDatabase.GetAssetPath(selectedObject);

                if (!string.IsNullOrEmpty(path) &&
                    AssetDatabase.IsValidFolder(path) &&
                    !folderPaths.Contains(path))
                {
                    folderPaths.Add(path);
                }
            }

            return folderPaths;
        }
    }
}

