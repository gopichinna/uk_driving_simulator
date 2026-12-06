using UnityEditor;

namespace LToLocal.EditorTools
{
    /// <summary>The sign pictures (about 300 small images) are drawn flat on screen, so they need no mipmaps and little quality: compressed, 256 px at most. This keeps them to a few MB in the app.</summary>
    public sealed class SignImportSettings : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (!assetPath.Replace('\\', '/').Contains("Resources/Content/signs/")) return;
            var t = (TextureImporter)assetImporter;
            t.textureType = TextureImporterType.Default;
            t.mipmapEnabled = false;
            t.maxTextureSize = 256;
            t.textureCompression = TextureImporterCompression.CompressedLowQuality;
            t.alphaIsTransparency = true;
            t.npotScale = TextureImporterNPOTScale.None;
            t.filterMode = UnityEngine.FilterMode.Bilinear;
        }
    }
}
