using System;
using UnityEditor;
using UnityEngine;

namespace GhostGodGo.Editor
{
    public class PlateImport : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Resources/Art/", StringComparison.Ordinal)) return;
            var plate = (TextureImporter)assetImporter;
            plate.textureType = TextureImporterType.Default;
            plate.npotScale = TextureImporterNPOTScale.None;
            plate.wrapMode = TextureWrapMode.Clamp;
            plate.mipmapEnabled = false;
            plate.maxTextureSize = 2048;
        }
    }
}
