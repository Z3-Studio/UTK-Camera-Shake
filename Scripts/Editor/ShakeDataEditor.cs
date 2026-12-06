using System;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Unity.Cinemachine;
using Z3.UIBuilder.Editor;
using Z3.Utils;

namespace Z3.CameraShake.Editor
{
    /// <summary>
    /// Used to create the Noise Settings and display
    /// </summary>
    [CustomEditor(typeof(ShakeData))]
    public class ShakeDataEditor : Z3Editor<ShakeData>
    {
        [Serializable]
        private class Clipboard
        {
            public string ShakeJson;
            public string NoiseJson;
        }

        [MenuItem(Z3Path.MenuItemCreate + "Shake Data", false, 0)]
        public static void CreateColorGradient(MenuCommand _)
        {
            // Get path and name
            string path = AssetDatabase.GetAssetPath(Selection.activeObject);
            string assetPathAndName = AssetDatabase.GenerateUniqueAssetPath($"{path}/{nameof(ShakeData)}.asset");

            // Create asset with the NoiseSettings as SubAsset
            ShakeData shakeData = CreateInstance<ShakeData>();
            AssetDatabase.CreateAsset(shakeData, assetPathAndName);
            EnsureNoiseSettings(shakeData);
        }

        public override VisualElement CreateInspectorGUI()
        {
            EnsureNoiseSettings(Target);
            serializedObject.Update();

            VisualElement inspector = base.CreateInspectorGUI();
            TitleView title = new("Shake Parameters");
            VisualElement allButtons = CreateCopyPasteButtons("All", CopyAll, PasteAll);
            VisualElement script = inspector.Q("PropertyField:m_Script");
            int scriptIndex = script.parent.IndexOf(script);
            script.parent.Insert(scriptIndex + 1, title);
            script.parent.Insert(scriptIndex + 2, allButtons);

            TitleView.AddTitle(inspector, "Noise Settings");
            VisualElement noiseButtons = CreateCopyPasteButtons("Noise", CopyNoise, PasteNoise);
            inspector.Add(noiseButtons);

            VisualElement noiseSettings = Target.NoiseSettings.ToVisualElement();
            inspector.Add(noiseSettings);

            return inspector;
        }

        private void CopyAll()
        {
            Clipboard clipboard = new()
            {
                ShakeJson = EditorJsonUtility.ToJson(Target),
                NoiseJson = EditorJsonUtility.ToJson(Target.NoiseSettings)
            };

            EditorGUIUtility.systemCopyBuffer = JsonUtility.ToJson(clipboard);
        }

        private void CopyNoise()
        {
            Clipboard clipboard = new()
            {
                NoiseJson = EditorJsonUtility.ToJson(Target.NoiseSettings)
            };

            EditorGUIUtility.systemCopyBuffer = JsonUtility.ToJson(clipboard);
        }

        private void PasteAll()
        {
            Clipboard clipboard = ReadClipboard();
            if (string.IsNullOrEmpty(clipboard?.ShakeJson))
            {
                Debug.LogWarning("The clipboard has no ShakeData, use Copy All first");
                return;
            }

            Undo.RecordObject(Target, "Paste Shake Data");
            Undo.RecordObject(Target.NoiseSettings, "Paste Shake Data");

            // Note: The json also has the name and the NoiseSettings reference of the copied asset
            string assetName = Target.name;
            NoiseSettings noiseSettings = Target.NoiseSettings;

            EditorJsonUtility.FromJsonOverwrite(clipboard.ShakeJson, Target);
            Target.name = assetName;
            SetNoiseSettings(Target, noiseSettings);
            EditorUtility.SetDirty(Target);

            OverwriteNoise(clipboard.NoiseJson);
            serializedObject.Update();
        }

        private void PasteNoise()
        {
            Clipboard clipboard = ReadClipboard();
            if (string.IsNullOrEmpty(clipboard?.NoiseJson))
            {
                Debug.LogWarning("The clipboard has no NoiseSettings, use Copy All or Copy Noise first");
                return;
            }

            Undo.RecordObject(Target.NoiseSettings, "Paste Noise Settings");
            OverwriteNoise(clipboard.NoiseJson);
        }

        private void OverwriteNoise(string noiseJson)
        {
            NoiseSettings noiseSettings = Target.NoiseSettings;
            EditorJsonUtility.FromJsonOverwrite(noiseJson, noiseSettings);
            noiseSettings.name = nameof(NoiseSettings);
            EditorUtility.SetDirty(noiseSettings);
        }

        private static Clipboard ReadClipboard()
        {
            // Note: Any text can be in the system clipboard
            try
            {
                return JsonUtility.FromJson<Clipboard>(EditorGUIUtility.systemCopyBuffer);
            }
            catch (ArgumentException)
            {
                return null;
            }
        }

        private static VisualElement CreateCopyPasteButtons(string label, Action copy, Action paste)
        {
            Button copyButton = new(copy) { text = $"Copy {label}" };
            Button pasteButton = new(paste) { text = $"Paste {label}" };
            copyButton.style.flexGrow = 1;
            pasteButton.style.flexGrow = 1;

            VisualElement row = new();
            row.style.flexDirection = FlexDirection.Row;
            row.Add(copyButton);
            row.Add(pasteButton);
            return row;
        }

        private static void SetNoiseSettings(ShakeData shakeData, NoiseSettings noiseSettings)
        {
            typeof(ShakeData)
                .GetProperty(nameof(ShakeData.NoiseSettings))
                .SetValue(shakeData, noiseSettings);
        }

        private static void EnsureNoiseSettings(ShakeData shakeData)
        {
            if (shakeData.NoiseSettings)
                return;

            // Find the SubAsset, otherwise create it
            string path = AssetDatabase.GetAssetPath(shakeData);
            NoiseSettings noiseSettings = AssetDatabase.LoadAllAssetsAtPath(path).OfType<NoiseSettings>().FirstOrDefault();

            if (!noiseSettings)
            {
                noiseSettings = CreateInstance<NoiseSettings>();
                noiseSettings.name = nameof(NoiseSettings);
                AssetDatabase.AddObjectToAsset(noiseSettings, shakeData);
            }

            SetNoiseSettings(shakeData, noiseSettings);

            EditorUtility.SetDirty(shakeData);
            AssetDatabase.SaveAssetIfDirty(shakeData);
        }
    }
}