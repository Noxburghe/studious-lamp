using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace FolderColor.Editor
{
    internal sealed class FolderColorStore : IFolderColorReader, IFolderColorWriter
    {
        private const string PrefsKey = "FolderColor.Entries";

        private readonly Dictionary<string, Color> colorsByPath = new Dictionary<string, Color>();

        internal FolderColorStore()
        {
            LoadColors();
        }

        public void SetColors(IEnumerable<string> folderPaths, Color color)
        {
            foreach (string path in folderPaths)
            {
                colorsByPath[path] = color;
            }

            SaveColors();
        }

        public void ClearColors(IEnumerable<string> folderPaths)
        {
            foreach (string path in folderPaths)
            {
                colorsByPath.Remove(path);
            }

            SaveColors();
        }

        public bool TryGetColor(string folderPath, out Color color)
        {
            return colorsByPath.TryGetValue(folderPath, out color);
        }

        private void LoadColors()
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
                    colorsByPath[entry.path] = entry.color;
                }
            }
        }

        private void SaveColors()
        {
            var data = new FolderColorData();

            foreach (KeyValuePair<string, Color> colorEntry in colorsByPath)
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
