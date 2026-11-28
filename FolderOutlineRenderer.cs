using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace FolderColor.Editor
{
    [InitializeOnLoad]
    internal static class FolderOutlineRenderer
    {
        private const float ListIconSize = 16f;

        private static readonly Dictionary<string, Texture2D> FolderTextures = new Dictionary<string, Texture2D>();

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

            Rect iconRect = GetFolderIconRect(selectionRect);
            int size = Mathf.RoundToInt(iconRect.width);
            bool hasColor = FolderColorStore.TryGetColor(path, out Color color);
            string textureKey = hasColor
                ? $"{ColorUtility.ToHtmlStringRGBA(color)}-{size}"
                : $"outline-{size}";

            if (!FolderTextures.TryGetValue(textureKey, out Texture2D folderTexture) || folderTexture == null)
            {
                folderTexture = CreateFolderTexture(size, hasColor, color);
                FolderTextures[textureKey] = folderTexture;
            }

            Color previousGuiColor = GUI.color;
            try
            {
                GUI.color = Color.white;
                GUI.DrawTexture(iconRect, folderTexture, ScaleMode.StretchToFill, true);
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

        private static Texture2D CreateFolderTexture(int size, bool hasColor, Color folderColor)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            Color transparent = new Color(0f, 0f, 0f, 0f);
            Color tabColor = Color.Lerp(folderColor, Color.white, 0.18f);
            float step = 1f / size;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float px = (x + 0.5f) / size;
                    float py = 1f - ((y + 0.5f) / size);
                    bool isInside = IsInsideFolder(px, py);
                    bool isEdge = isInside &&
                        (!IsInsideFolder(px - step, py) ||
                         !IsInsideFolder(px + step, py) ||
                         !IsInsideFolder(px, py - step) ||
                         !IsInsideFolder(px, py + step));

                    Color pixelColor = transparent;

                    if (isEdge)
                    {
                        pixelColor = Color.black;
                    }
                    else if (hasColor && isInside)
                    {
                        bool isTab = IsInsideRoundedRect(px, py, 0.10f, 0.16f, 0.48f, 0.36f, 0.06f);
                        pixelColor = isTab ? tabColor : folderColor;
                    }

                    texture.SetPixel(x, y, pixelColor);
                }
            }

            texture.Apply();
            return texture;
        }

        private static bool IsInsideFolder(float x, float y)
        {
            return IsInsideRoundedRect(x, y, 0.10f, 0.16f, 0.48f, 0.36f, 0.06f) ||
                IsInsideRoundedRect(x, y, 0.05f, 0.27f, 0.95f, 0.90f, 0.08f);
        }

        private static bool IsInsideRoundedRect(float x, float y, float minX, float minY, float maxX, float maxY, float radius)
        {
            float closestX = Mathf.Clamp(x, minX + radius, maxX - radius);
            float closestY = Mathf.Clamp(y, minY + radius, maxY - radius);
            float dx = x - closestX;
            float dy = y - closestY;

            return x >= minX && x <= maxX && y >= minY && y <= maxY && dx * dx + dy * dy <= radius * radius;
        }
    }
}
