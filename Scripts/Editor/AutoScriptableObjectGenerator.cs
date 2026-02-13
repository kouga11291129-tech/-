using UnityEngine;
using UnityEditor;
using System;
using System.IO;
using System.Reflection;

namespace MyGame.EditorSystem
{
    [InitializeOnLoad]
    public class AutoAssetGenerator
    {
        static AutoAssetGenerator()
        {
            EditorApplication.delayCall += RunGeneration;
        }

        private static void RunGeneration()
        {
            var assembly = Assembly.Load("Assembly-CSharp");
            var allTypes = assembly.GetTypes();

            foreach (var type in allTypes)
            {
                if (!type.IsSubclassOf(typeof(ScriptableObject))) continue;
                if (type.GetCustomAttribute<AutoCreateAssetAttribute>() == null) continue;
                CreateAssetNextToScript(type);
            }
        }

        private static void CreateAssetNextToScript(Type type)
        {
            // 全スクリプトをループするのではなく、「クラス名と同じファイル」をUnityに検索させる
            string[] guids = AssetDatabase.FindAssets(type.Name + " t:MonoScript");

            if (guids.Length == 0)
            {
                return;
            }

            string scriptPath = AssetDatabase.GUIDToAssetPath(guids[0]);
            
            string directory = Path.GetDirectoryName(scriptPath);

            string assetPath = directory + "/" + type.Name + ".asset";
            
            // パスの区切り文字をUnity形式(/)に統一
            assetPath = assetPath.Replace("\\", "/");

            if (AssetDatabase.LoadAssetAtPath(assetPath, type) != null)
            {
                return; // あるなら何もしない
            }

            Debug.Log($"[AutoAsset] 生成: {assetPath}");
            
            var asset = ScriptableObject.CreateInstance(type);
            AssetDatabase.CreateAsset(asset, assetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
}