using UnityEditor;

namespace LToLocal.EditorTools
{
    /// <summary>The sign pictures (about 300 small images) are drawn flat on screen, so they need no mipmaps and little quality: compressed, 256 px at most. This keeps them to a few MB in the app.</summary>
    public sealed class SignImportSettings : AssetPostprocessor
    {
        public override uint GetVersion() => 2;

        private void OnPreprocessTexture()
        {
            string path = assetPath.Replace('\\', '/');
            bool rule = path.Contains("Resources/Content/diagrams/") || path.Contains("Resources/Content/hazard_guide/") || path.Contains("Resources/Content/icons_car/") || path.Contains("Resources/Content/icons_ach/");
            if (!rule && !path.Contains("Resources/Content/signs/") && !path.Contains("Resources/Content/smtm/")) return;
            var t = (TextureImporter)assetImporter;
            t.textureType = TextureImporterType.Default;
            // The pictures in Resources/Content/signs are also drawn on signs standing in the road. Without mipmaps they shimmer and flicker once the sign is far away.
            bool inWorld = path.Contains("Resources/Content/signs/");
            t.mipmapEnabled = inWorld;
            t.mipMapsPreserveCoverage = inWorld;
            t.alphaTestReferenceValue = 0.5f;
            t.anisoLevel = inWorld ? 4 : 1;
            t.maxTextureSize = rule ? 512 : 256;
            t.textureCompression = TextureImporterCompression.CompressedLQ;
            t.alphaIsTransparency = true;
            t.npotScale = TextureImporterNPOTScale.None;
            t.filterMode = inWorld ? UnityEngine.FilterMode.Trilinear : UnityEngine.FilterMode.Bilinear;
        }
    }
}
