using UnityEditor;
using UnityEngine;

namespace PhoenicianJourney.Editor
{
    /// <summary>
    /// Imports the Sprint 4 voyage art at full resolution: sRGB with alpha, clamped, bilinear,
    /// no mipmaps, no power-of-two resizing, maximum 2048 and no read/write. The designer pages are
    /// 1366 x 768, which power-of-two resizing and mipmaps would blur on large screens.
    /// </summary>
    internal sealed class VoyageArtImporter : AssetPostprocessor
    {
        private const string Folder = "Assets/Resources/Harbor2D/Voyage/";

        private void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Folder) && !assetPath.StartsWith("Assets/Resources/Harbor2D/Ending/"))
            {
                return;
            }

            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Default;
            importer.sRGBTexture = true;
            importer.alphaSource = TextureImporterAlphaSource.FromInput;
            importer.alphaIsTransparency = true;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.maxTextureSize = 2048;
            importer.isReadable = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
        }
    }
}
