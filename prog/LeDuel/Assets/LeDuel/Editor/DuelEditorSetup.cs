using System.Collections.Generic;
using System.IO;
using LeDuel;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Prépare le projet à la première ouverture dans Unity :
///  1. importe les images de Resources/Sprites en « Sprite (2D and UI) » ;
///  2. crée la scène Assets/LeDuel/Scenes/LeDuel.unity (caméra + objet « Le Duel ») ;
///  3. l'ajoute aux Build Settings et l'ouvre.
/// Menu « Le Duel » pour recréer la scène si besoin.
/// </summary>
[InitializeOnLoad]
public static class DuelEditorSetup
{
    public const string ScenePath = "Assets/LeDuel/Scenes/LeDuel.unity";
    public const string SpriteDir = "Assets/LeDuel/Resources/Sprites";
    private const string OpenedKey = "LeDuel.SceneOpenedThisSession";

    static DuelEditorSetup()
    {
        EditorApplication.delayCall += Run;
    }

    private static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            EditorApplication.delayCall += Run;
            return;
        }

        FixSprites();
        EnsureBuildSettings();

        if (SessionState.GetBool(OpenedKey, false)) return;
        SessionState.SetBool(OpenedKey, true);

        Scene active = SceneManager.GetActiveScene();
        bool untouchedUntitled = string.IsNullOrEmpty(active.path) && !active.isDirty && SceneManager.sceneCount == 1;
        if (!File.Exists(ScenePath))
        {
            if (untouchedUntitled) CreateScene();
            else Debug.Log("[Le Duel] Utilisez le menu « Le Duel > Créer la scène » pour générer la scène du jeu.");
        }
        else if (untouchedUntitled)
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }
    }

    [MenuItem("Le Duel/Ouvrir la scène du jeu", priority = 1)]
    private static void OpenScene()
    {
        if (!File.Exists(ScenePath)) { CreateSceneMenu(); return; }
        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
    }

    [MenuItem("Le Duel/Créer la scène (remplace l'existante)", priority = 2)]
    private static void CreateSceneMenu()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        FixSprites();
        CreateScene();
    }

    private static void CreateScene()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        camGo.tag = "MainCamera";
        camGo.transform.position = new Vector3(0f, 0f, -10f);
        var cam = camGo.GetComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color32(18, 12, 14, 255);
        cam.orthographic = true;

        new GameObject("Le Duel").AddComponent<DuelGame>(); // PmcHost est ajouté automatiquement

        EditorSceneManager.SaveScene(scene, ScenePath);
        EnsureBuildSettings();
        Debug.Log("[Le Duel] Scène créée : " + ScenePath + " — appuyez sur Play !");
    }

    private static void EnsureBuildSettings()
    {
        if (!File.Exists(ScenePath)) return;
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        foreach (var s in scenes)
            if (s.path == ScenePath) return;
        scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }

    /// <summary>S'assure que les images du jeu sont importées en Sprite, sans mipmaps, non compressées.</summary>
    private static void FixSprites()
    {
        if (!AssetDatabase.IsValidFolder(SpriteDir)) return;
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { SpriteDir }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null || !DuelSpriteImport.NeedsFix(ti)) continue;
            DuelSpriteImport.Apply(ti);
            ti.SaveAndReimport();
        }
    }
}

/// <summary>Règle d'import automatique pour toutes les images ajoutées dans Resources/Sprites.</summary>
public sealed class DuelSpriteImport : AssetPostprocessor
{
    private void OnPreprocessTexture()
    {
        if (!assetPath.Replace('\\', '/').StartsWith(DuelEditorSetup.SpriteDir + "/")) return;
        var ti = (TextureImporter)assetImporter;
        if (NeedsFix(ti)) Apply(ti);
    }

    public static bool NeedsFix(TextureImporter ti)
    {
        return ti.textureType != TextureImporterType.Sprite
            || ti.spriteImportMode != SpriteImportMode.Single
            || ti.mipmapEnabled
            || ti.textureCompression != TextureImporterCompression.Uncompressed;
    }

    public static void Apply(TextureImporter ti)
    {
        ti.textureType = TextureImporterType.Sprite;
        ti.spriteImportMode = SpriteImportMode.Single;
        ti.mipmapEnabled = false;
        ti.alphaIsTransparency = true;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
        ti.maxTextureSize = 2048;
    }
}
