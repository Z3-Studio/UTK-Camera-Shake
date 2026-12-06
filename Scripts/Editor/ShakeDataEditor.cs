using System.Linq;
using UnityEditor;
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

            TitleView.AddTitle(inspector, "Noise Settings");

            VisualElement noiseSettings = Target.NoiseSettings.ToVisualElement();
            inspector.Add(noiseSettings);

            return inspector;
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

            typeof(ShakeData)
                .GetProperty(nameof(ShakeData.NoiseSettings))
                .SetValue(shakeData, noiseSettings);

            EditorUtility.SetDirty(shakeData);
            AssetDatabase.SaveAssetIfDirty(shakeData);
        }
    }
}