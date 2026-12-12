using System;
using UnityEditor;
using UnityEngine;

namespace GhostGodGo.Editor
{
    public class PixelSpriteImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Resources/Sprites/", StringComparison.Ordinal)) return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Default;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.alphaIsTransparency = true;
            importer.isReadable = true;
        }

        void OnPreprocessAsset()
        {
            if (!assetPath.Equals("Assets/Resources/Type/DeskPixel.ttf", StringComparison.Ordinal) &&
                !assetPath.Equals("Assets/Resources/Type/DeskPixelLatin.ttf", StringComparison.Ordinal)) return;
            var fontImporter = assetImporter as TrueTypeFontImporter;
            if (fontImporter == null) return;
            fontImporter.fontRenderingMode = FontRenderingMode.Smooth;
        }
    }
}
