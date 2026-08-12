#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace DuetCatsPlayable.Editor {
    public static class SpriteTextMigration {
        private const string GlyphFolder = "Assets/DuetCatsPlayable/UI/SpriteTextGlyphs";
        private const string Characters = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz!";

        public static void Migrate() {
            ConfigureGlyphImports();
            Sprite[] glyphs = LoadGlyphs();
            MigratePrefab("Assets/DuetCatsPlayable/DuetCatsLayouts/Portrait Layout.prefab", glyphs);
            MigratePrefab("Assets/DuetCatsPlayable/DuetCatsLayouts/Landscape Layout.prefab", glyphs);
            AssetDatabase.SaveAssets();
            Debug.Log("DUET_CATS_SPRITE_TEXT_MIGRATION_PASSED");
        }

        private static void ConfigureGlyphImports() {
            for (int index = 0; index < Characters.Length; index++) {
                string path = GlyphPath(Characters[index]);
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) {
                    throw new InvalidOperationException("Missing glyph: " + path);
                }

                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 176f;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
        }

        private static Sprite[] LoadGlyphs() {
            var sprites = new Sprite[Characters.Length];
            for (int index = 0; index < Characters.Length; index++) {
                sprites[index] = AssetDatabase.LoadAssetAtPath<Sprite>(GlyphPath(Characters[index]));
                if (sprites[index] == null) {
                    throw new InvalidOperationException("Glyph did not import: " + Characters[index]);
                }
            }

            return sprites;
        }

        private static void MigratePrefab(string prefabPath, Sprite[] glyphs) {
            GameObject root = PrefabUtility.LoadPrefabContents(prefabPath);
            try {
                SpriteTextRenderer score = null;
                SpriteTextRenderer feedback = null;
                TextMesh[] textMeshes = root.GetComponentsInChildren<TextMesh>(true);
                foreach (TextMesh textMesh in textMeshes) {
                    string objectName = textMesh.gameObject.name;
                    if (objectName != "Score" && objectName != "Feedback" && objectName != "Pick Next Song") {
                        continue;
                    }

                    MeshRenderer meshRenderer = textMesh.GetComponent<MeshRenderer>();
                    int sortingOrder = meshRenderer != null ? meshRenderer.sortingOrder : 0;
                    string sortingLayerName = meshRenderer != null ? meshRenderer.sortingLayerName : "Default";
                    var spriteText = textMesh.gameObject.AddComponent<SpriteTextRenderer>();
                    var serialized = new SerializedObject(spriteText);
                    serialized.FindProperty("glyphCharacters").stringValue = Characters;
                    SerializedProperty spriteArray = serialized.FindProperty("glyphSprites");
                    spriteArray.arraySize = glyphs.Length;
                    for (int index = 0; index < glyphs.Length; index++) {
                        spriteArray.GetArrayElementAtIndex(index).objectReferenceValue = glyphs[index];
                    }

                    serialized.FindProperty("value").stringValue = textMesh.text;
                    serialized.FindProperty("color").colorValue = textMesh.color;
                    serialized.FindProperty("characterSize").floatValue = textMesh.characterSize;
                    serialized.FindProperty("characterSpacing").floatValue = .015f;
                    serialized.FindProperty("spaceWidth").floatValue = .32f;
                    serialized.FindProperty("capacity").intValue = objectName == "Score" ? 12 : 24;
                    serialized.FindProperty("sortingLayerName").stringValue = sortingLayerName;
                    serialized.FindProperty("sortingOrder").intValue = sortingOrder;
                    serialized.ApplyModifiedPropertiesWithoutUndo();

                    if (objectName == "Score") {
                        score = spriteText;
                    }

                    if (objectName == "Feedback") {
                        feedback = spriteText;
                    }

                    UnityEngine.Object.DestroyImmediate(textMesh, true);

                    if (meshRenderer != null) {
                        UnityEngine.Object.DestroyImmediate(meshRenderer, true);
                    }
                }

                RhythmContentReferences references = FindReferences(root);
                if (references == null || score == null || feedback == null) {
                    throw new InvalidOperationException(
                        $"Sprite text references were not created in {prefabPath}. " +
                        $"References={references != null}, Score={score != null}, Feedback={feedback != null}");
                }

                var referenceObject = new SerializedObject(references);
                referenceObject.FindProperty("scoreText").objectReferenceValue = score;
                referenceObject.FindProperty("feedbackText").objectReferenceValue = feedback;
                referenceObject.ApplyModifiedPropertiesWithoutUndo();
                if (PrefabUtility.SaveAsPrefabAsset(root, prefabPath) == null) {
                    throw new InvalidOperationException("Unity could not save migrated prefab: " + prefabPath);
                }
            } finally {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static RhythmContentReferences FindReferences(GameObject root) {
            foreach (RhythmContentReferences references in Resources.FindObjectsOfTypeAll<RhythmContentReferences>()) {
                if (references != null && references.transform.IsChildOf(root.transform)) {
                    return references;
                }
            }

            return null;
        }

        private static string GlyphPath(char character) {
            return $"{GlyphFolder}/glyph_{(int)character:X4}.png";
        }
    }
}
#endif
