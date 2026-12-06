using UnityEditor;

namespace LToLocal.EditorTools
{
    /// <summary>The sign pictures (about 300 small images) are drawn flat on screen, so they need no mipmaps and little quality: compressed, 256 px at most. This keeps them to a few MB in the app.</summary>
    public sealed class SignImportSettings : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            string path = assetPath.Replace('\\', '/');
            bool rule = path.Contains("Resources/Content/diagrams/") || path.Contains("Resources/Content/hazard_guide/") || path.Contains("Resources/Content/icons_car/") || path.Contains("Resources/Content/icons_ach/");
            if (!rule && !path.Contains("Resources/Content/signs/") && !path.Contains("Resources/Content/smtm/")) return;
            var t = (TextureImporter)assetImporter;
            t.textureType = TextureImporterType.Default;
            t.mipmapEnabled = false;
            t.maxTextureSize = rule ? 512 : 256;
            t.textureCompression = TextureImporterCompression.CompressedLQ;
            t.alphaIsTransparency = true;
            t.npotScale = TextureImporterNPOTScale.None;
            t.filterMode = UnityEngine.FilterMode.Bilinear;
        }
    }
}
