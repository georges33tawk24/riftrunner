using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace RiftRunner.Editor
{
public static class SuppliedAssetImporter
{
    public const string ArtRoot = "Assets/RiftRunner/Art/RuntimeSamples";
    public const string AudioRoot = "Assets/RiftRunner/Audio/RuntimeSamples";

    [MenuItem("Rift Runner/Apply Supplied Asset Settings")]
    public static void ApplyImportSettings()
    {
        ConfigureTextures(ArtRoot + "/Environment", 32f, FilterMode.Point);
        ConfigureTextures(ArtRoot + "/Hero", 96f, FilterMode.Point);
        ConfigureTextures(ArtRoot + "/Alien01", 96f, FilterMode.Point);
        ConfigureTextures(ArtRoot + "/Alien02", 96f, FilterMode.Point);
        ConfigureTextures(ArtRoot + "/Alien03", 96f, FilterMode.Point);
        ConfigureTextures(ArtRoot + "/Alien04", 96f, FilterMode.Point);
        ConfigureTextures(ArtRoot + "/Alien05", 96f, FilterMode.Point);
        ConfigureTextures(ArtRoot + "/BossCharacter3", 96f, FilterMode.Point);
        ConfigureTextures(ArtRoot + "/Controls", 100f, FilterMode.Bilinear);
        ConfigureTextures(ArtRoot + "/UI", 100f, FilterMode.Bilinear);
        ConfigureAudio(AudioRoot + "/Music", true);
        ConfigureAudio(AudioRoot + "/SFX", false);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
    }

    public static Sprite LoadSprite(string relativePath)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(ArtRoot + "/" + relativePath);
    }

    public static Sprite[] LoadSequence(string relativeFolder)
    {
        string folder = ArtRoot + "/" + relativeFolder;
        string[] guids = AssetDatabase.FindAssets("t:Sprite", new[] { folder });
        List<string> paths = new List<string>(guids.Length);
        for (int index = 0; index < guids.Length; index++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[index]);
            if (path.StartsWith(folder + "/", StringComparison.Ordinal))
            {
                paths.Add(path);
            }
        }

        paths.Sort(CompareFramePaths);
        Sprite[] sprites = new Sprite[paths.Count];
        for (int index = 0; index < paths.Count; index++)
        {
            sprites[index] = AssetDatabase.LoadAssetAtPath<Sprite>(paths[index]);
        }

        return sprites;
    }

    public static AudioClip LoadAudio(string relativePath)
    {
        return AssetDatabase.LoadAssetAtPath<AudioClip>(AudioRoot + "/" + relativePath);
    }

    private static void ConfigureTextures(string folder, float pixelsPerUnit, FilterMode filterMode)
    {
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { folder });
        for (int index = 0; index < guids.Length; index++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[index]);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
            {
                continue;
            }

            bool changed = importer.textureType != TextureImporterType.Sprite ||
                importer.spriteImportMode != SpriteImportMode.Single ||
                importer.spritePixelsPerUnit != pixelsPerUnit ||
                importer.filterMode != filterMode || importer.mipmapEnabled ||
                !importer.alphaIsTransparency ||
                importer.textureCompression != TextureImporterCompression.Uncompressed;
            if (changed)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = pixelsPerUnit;
                importer.filterMode = filterMode;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
        }
    }

    private static void ConfigureAudio(string folder, bool music)
    {
        string[] guids = AssetDatabase.FindAssets("t:AudioClip", new[] { folder });
        for (int index = 0; index < guids.Length; index++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[index]);
            AudioImporter importer = AssetImporter.GetAtPath(path) as AudioImporter;
            if (importer == null)
            {
                continue;
            }

            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            AudioClipLoadType expectedLoadType = music
                ? AudioClipLoadType.Streaming
                : AudioClipLoadType.DecompressOnLoad;
            AudioCompressionFormat expectedCompression = music
                ? AudioCompressionFormat.Vorbis
                : AudioCompressionFormat.ADPCM;
            float expectedQuality = music ? 0.68f : 0.8f;
            bool changed = settings.loadType != expectedLoadType ||
                settings.compressionFormat != expectedCompression ||
                settings.quality != expectedQuality ||
                importer.loadInBackground != music ||
                importer.preloadAudioData == music;
            if (changed)
            {
                settings.loadType = expectedLoadType;
                settings.compressionFormat = expectedCompression;
                settings.quality = expectedQuality;
                importer.defaultSampleSettings = settings;
                importer.loadInBackground = music;
                importer.preloadAudioData = !music;
                importer.SaveAndReimport();
            }
        }
    }

    private static int CompareFramePaths(string left, string right)
    {
        int leftNumber = ExtractFrameNumber(left);
        int rightNumber = ExtractFrameNumber(right);
        int numberComparison = leftNumber.CompareTo(rightNumber);
        return numberComparison != 0
            ? numberComparison
            : string.CompareOrdinal(left, right);
    }

    private static int ExtractFrameNumber(string path)
    {
        string name = Path.GetFileNameWithoutExtension(path);
        int end = name.Length - 1;
        while (end >= 0 && char.IsDigit(name[end]))
        {
            end--;
        }

        string digits = name.Substring(end + 1);
        return int.TryParse(digits, out int value) ? value : int.MaxValue;
    }
}
}
