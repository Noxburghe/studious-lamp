using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace FolderColor.Editor
{
    public static class FolderColorProjectWindow
    {
        [MenuItem("Assets/Folder Color/Persimmon", false, 2000)]
        private static void SetPersimmon() => SetSelectedFoldersColor(new Color32(255, 115, 0, 255));

        [MenuItem("Assets/Folder Color/Burnished Orange", false, 2001)]
        private static void SetBurnishedOrange() => SetSelectedFoldersColor(new Color32(203, 92, 9, 255));

        [MenuItem("Assets/Folder Color/Burnt Umber", false, 2002)]
        private static void SetBurntUmber() => SetSelectedFoldersColor(new Color32(152, 69, 18, 255));

        [MenuItem("Assets/Folder Color/Russet", false, 2003)]
        private static void SetRusset() => SetSelectedFoldersColor(new Color32(100, 45, 27, 255));

        [MenuItem("Assets/Folder Color/Aubergine", false, 2004)]
        private static void SetAubergine() => SetSelectedFoldersColor(new Color32(48, 22, 36, 255));

        [MenuItem("Assets/Folder Color/Smoky Plum", false, 2005)]
        private static void SetSmokyPlum() => SetSelectedFoldersColor(new Color32(87, 66, 77, 255));

        [MenuItem("Assets/Folder Color/Mauve Taupe", false, 2006)]
        private static void SetMauveTaupe() => SetSelectedFoldersColor(new Color32(127, 110, 119, 255));

        [MenuItem("Assets/Folder Color/Pewter Rose", false, 2007)]
        private static void SetPewterRose() => SetSelectedFoldersColor(new Color32(166, 154, 160, 255));

        [MenuItem("Assets/Folder Color/Custom...", false, 2012)]
        private static void SetCustomColor() =>
            FolderColorPickerWindow.Open(FolderSelection.GetSelectedFolderPaths());

        [MenuItem("Assets/Folder Color/Clear", false, 2020)]
        private static void Clear() => ClearSelectedFoldersColor();

        [MenuItem("Assets/Folder Color/Persimmon", true)]
        [MenuItem("Assets/Folder Color/Burnished Orange", true)]
        [MenuItem("Assets/Folder Color/Burnt Umber", true)]
        [MenuItem("Assets/Folder Color/Russet", true)]
        [MenuItem("Assets/Folder Color/Aubergine", true)]
        [MenuItem("Assets/Folder Color/Smoky Plum", true)]
        [MenuItem("Assets/Folder Color/Mauve Taupe", true)]
        [MenuItem("Assets/Folder Color/Pewter Rose", true)]
        [MenuItem("Assets/Folder Color/Custom...", true)]
        [MenuItem("Assets/Folder Color/Clear", true)]
        private static bool ValidateFolderColorMenu() =>
            FolderSelection.GetSelectedFolderPaths().Count > 0;

        private static void SetSelectedFoldersColor(Color color)
        {
            List<string> folderPaths = FolderSelection.GetSelectedFolderPaths();
            FolderColorRepository.Writer.SetColors(folderPaths, color);
            EditorApplication.RepaintProjectWindow();
        }

        private static void ClearSelectedFoldersColor()
        {
            List<string> folderPaths = FolderSelection.GetSelectedFolderPaths();
            FolderColorRepository.Writer.ClearColors(folderPaths);
            EditorApplication.RepaintProjectWindow();
        }
    }
}

