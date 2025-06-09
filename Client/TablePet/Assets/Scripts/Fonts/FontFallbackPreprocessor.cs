#if UNITY_EDITOR
using UnityEditor;
using TMPro;
using System.Collections.Generic;
using UnityEngine;

public class FontFallbackPreprocessor : EditorWindow
{
    public TMP_FontAsset primaryFont;
    public TMP_FontAsset fallbackFont;
    public string charactersToCheck = "闹钟";

    [MenuItem("Tools/TMP Font Fallback Fixer")]
    public static void ShowWindow()
    {
        GetWindow<FontFallbackPreprocessor>("Font Fallback Fixer");
    }

    void OnGUI()
    {
        primaryFont = (TMP_FontAsset)EditorGUILayout.ObjectField("Primary Font", primaryFont, typeof(TMP_FontAsset), false);
        fallbackFont = (TMP_FontAsset)EditorGUILayout.ObjectField("Fallback Font", fallbackFont, typeof(TMP_FontAsset), false);
        charactersToCheck = EditorGUILayout.TextField("Characters to Check", charactersToCheck);

        if (GUILayout.Button("Fix Missing Characters"))
        {
            FixMissingCharacters();
        }
    }

    void FixMissingCharacters()
    {
        if (primaryFont == null || fallbackFont == null)
        {
            Debug.LogError("Both fonts must be assigned");
            return;
        }

        var missingCharacters = new List<uint>();
        foreach (char c in charactersToCheck)
        {
            uint unicode = c;
            if (!primaryFont.HasCharacter((char)unicode, true) && 
                fallbackFont.HasCharacter((char)unicode, true))
            {
                missingCharacters.Add(unicode);
            }
        }

        if (missingCharacters.Count == 0)
        {
            Debug.Log("No missing characters found");
            return;
        }

        // 使用正确API添加字符
        if (primaryFont.TryAddCharacters(missingCharacters.ToArray()))
        {
            Debug.Log($"Added {missingCharacters.Count} characters to {primaryFont.name}");
            
            // 强制更新字体
            TMPro_EventManager.ON_FONT_PROPERTY_CHANGED(true, primaryFont);
            EditorUtility.SetDirty(primaryFont);
            AssetDatabase.SaveAssets();
        }
        else
        {
            Debug.LogError("Failed to add characters. Font atlas may be full.");
        }
    }
}
#endif