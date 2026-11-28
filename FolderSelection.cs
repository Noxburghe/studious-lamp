using System.Collections.Generic;
using UnityEditor;
using Object = UnityEngine.Object;

namespace FolderColor.Editor
{
    internal static class FolderSelection
    {
        internal static List<string> GetSelectedFolderPaths()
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
