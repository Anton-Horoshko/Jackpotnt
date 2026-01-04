using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;

public class ReplaceTMPFontsAllScenes
{
    [MenuItem("Tools/Replace TMP Fonts In ALL Scenes")]
    static void ReplaceFontsInAllScenes()
    {
        var font = Selection.activeObject as TMP_FontAsset;
        if (!font)
        {
            Debug.LogError("Выбери TMP Font Asset в Project перед запуском");
            return;
        }

        string[] sceneGuids = AssetDatabase.FindAssets("t:Scene");
        int totalReplaced = 0;

        foreach (string guid in sceneGuids)
        {
            string scenePath = AssetDatabase.GUIDToAssetPath(guid);

            //пропускаем read-only сцены
            if (scenePath.StartsWith("Packages/"))
                continue;

            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            var texts = Object.FindObjectsOfType<TMP_Text>(true);
            foreach (var t in texts)
            {
                Undo.RecordObject(t, "Replace TMP Font");
                t.font = font;
                EditorUtility.SetDirty(t);
            }

            EditorSceneManager.SaveScene(scene);
        }
        Debug.Log($"Готово! Заменено TMP_Text: {totalReplaced}");
    }
}