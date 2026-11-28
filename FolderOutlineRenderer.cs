using UnityEditor;
using UnityEngine;

namespace FolderColor.Editor
{
    [InitializeOnLoad]
    internal static class FolderOutlineRenderer
    {
        private const float ListIconSize = 16f;

        static FolderOutlineRenderer()
        {
            EditorApplication.projectWindowItemOnGUI -= DrawFolderOutline;
            EditorApplication.projectWindowItemOnGUI += DrawFolderOutline;
        }

        private static void DrawFolderOutline(string guid, Rect selectionRect)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            if (!AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            if (!FolderColorRepository.Reader.TryGetColor(path, out Color color))
            {
                return;
            }

            Texture folderIcon = AssetDatabase.GetCachedIcon(path);
            if (folderIcon == null)
            {
                return;
            }

            Rect iconRect = GetFolderIconRect(selectionRect);
            const float outlineThickness = 1f;
            Rect outlineRect = new Rect(
                iconRect.x - outlineThickness,
                iconRect.y - outlineThickness,
                iconRect.width + outlineThickness * 2f,
                iconRect.height + outlineThickness * 2f);

            Color previousGuiColor = GUI.color;
            try
            {
                GUI.color = Color.black;
                GUI.DrawTexture(outlineRect, folderIcon, ScaleMode.ScaleToFit, true);

                GUI.color = color;
                GUI.DrawTexture(iconRect, folderIcon, ScaleMode.ScaleToFit, true);
            }
            finally
            {
                GUI.color = previousGuiColor;
            }
        }

        private static Rect GetFolderIconRect(Rect selectionRect)
        {
            if (selectionRect.height <= 20f)
            {
                return new Rect(
                    selectionRect.x,
                    selectionRect.y + Mathf.Max(0f, (selectionRect.height - ListIconSize) * 0.5f),
                    ListIconSize,
                    ListIconSize);
            }

            float size = Mathf.Min(selectionRect.width, selectionRect.height - 18f);
            size = Mathf.Clamp(size, 24f, 64f);

            return new Rect(
                selectionRect.x + (selectionRect.width - size) * 0.5f,
                selectionRect.y + 2f,
                size,
                size);
        }
    }
}
