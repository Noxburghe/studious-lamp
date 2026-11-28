using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace FolderColor.Editor
{
    internal static class FolderColorStore
    {
        private const string PrefsKey = "FolderColor.Entries";

        private static readonly Dictionary<string, Color> ColorsByPath = new Dictionary<string, Color>();

        static FolderColorStore()
        {
            LoadColors();
        }

        internal static void SetColors(IEnumerable<string> folderPaths, Color color)
        {
            foreach (string path in folderPaths)
            {
                ColorsByPath[path] = color;
            }

            SaveColors();
        }

        internal static void ClearColors(IEnumerable<string> folderPaths)
        {
            foreach (string path in folderPaths)
            {
                ColorsByPath.Remove(path);
            }

            SaveColors();
        }

        internal static bool TryGetColor(string folderPath, out Color color)
        {
            return ColorsByPath.TryGetValue(folderPath, out color);
        }

        private static void LoadColors()
        {
            string json = EditorPrefs.GetString(PrefsKey, string.Empty);

            if (string.IsNullOrEmpty(json))
            {
                return;
            }

            FolderColorData data = JsonUtility.FromJson<FolderColorData>(json);

            if (data?.entries == null)
            {
                return;
            }

            foreach (FolderColorEntry entry in data.entries)
            {
                if (!string.IsNullOrEmpty(entry.path))
                {
                    ColorsByPath[entry.path] = entry.color;
                }
            }
        }

        private static void SaveColors()
        {
            var data = new FolderColorData();

            foreach (KeyValuePair<string, Color> colorEntry in ColorsByPath)
            {
                data.entries.Add(new FolderColorEntry
                {
                    path = colorEntry.Key,
                    color = colorEntry.Value
                });
            }

            EditorPrefs.SetString(PrefsKey, JsonUtility.ToJson(data));
        }

        [Serializable]
        private sealed class FolderColorData
        {
            public List<FolderColorEntry> entries = new List<FolderColorEntry>();
        }

        [Serializable]
        private sealed class FolderColorEntry
        {
            public string path;
            public Color color;
        }
    }
}
