using System;
using System.Collections.Generic;
using UnityEngine;

namespace FolderColor.Editor
{
    internal interface IFolderColorReader
    {
        bool TryGetColor(string folderPath, out Color color);
    }

    internal interface IFolderColorWriter
    {
        void SetColors(IEnumerable<string> folderPaths, Color color);
        void ClearColors(IEnumerable<string> folderPaths);
    }

    internal static class FolderColorRepository
    {
        private static readonly FolderColorStore DefaultStore = new FolderColorStore();
        private static IFolderColorReader reader = DefaultStore;
        private static IFolderColorWriter writer = DefaultStore;

        internal static IFolderColorReader Reader
        {
            get => reader;
            set => reader = value ?? throw new ArgumentNullException(nameof(value));
        }

        internal static IFolderColorWriter Writer
        {
            get => writer;
            set => writer = value ?? throw new ArgumentNullException(nameof(value));
        }
    }
}
