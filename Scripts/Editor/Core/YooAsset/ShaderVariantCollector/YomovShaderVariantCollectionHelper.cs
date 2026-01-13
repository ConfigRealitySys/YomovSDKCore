using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
#if YOOASSET_2_3_16
using YooAsset.Editor;
#endif

public static class YomovShaderVariantCollectionHelper
{
    public static void ClearCurrentShaderVariantCollection()
    {
        #if YOOASSET_2_3_16
        EditorTools.InvokeNonPublicStaticMethod(typeof(ShaderUtil), "ClearCurrentShaderVariantCollection");
        #endif
    }
    public static void SaveCurrentShaderVariantCollection(string savePath)
    {
        #if YOOASSET_2_3_16
        EditorTools.InvokeNonPublicStaticMethod(typeof(ShaderUtil), "SaveCurrentShaderVariantCollection", savePath);
        #endif
    }
    public static int GetCurrentShaderVariantCollectionShaderCount()
    {
        #if YOOASSET_2_3_16
        return (int)EditorTools.InvokeNonPublicStaticMethod(typeof(ShaderUtil), "GetCurrentShaderVariantCollectionShaderCount");
        #else
        return 0;
        #endif
    }
    public static int GetCurrentShaderVariantCollectionVariantCount()
    {
        #if YOOASSET_2_3_16
        return (int)EditorTools.InvokeNonPublicStaticMethod(typeof(ShaderUtil), "GetCurrentShaderVariantCollectionVariantCount");
        #else
        return 0;
        #endif
    }

    /// <summary>
    /// 获取着色器的变种总数量
    /// </summary>
    public static string GetShaderVariantCount(string assetPath)
    {
        #if YOOASSET_2_3_16
        Shader shader = AssetDatabase.LoadAssetAtPath<Shader>(assetPath);
        var variantCount = EditorTools.InvokeNonPublicStaticMethod(typeof(ShaderUtil), "GetVariantCount", shader, true);
        return variantCount.ToString();
        #else
        return "0";
        #endif
    }
}