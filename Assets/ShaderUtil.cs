using UnityEngine;

public static class ShaderUtil
{
    public static Shader CreateShaderAsset(string shaderCode)
    {
#if UNITY_EDITOR
        string path = "Assets/Generated/BulletDecalShader.shader";
        System.IO.Directory.CreateDirectory("Assets/Generated");
        System.IO.File.WriteAllText(path, shaderCode);
        UnityEditor.AssetDatabase.ImportAsset(path);
        return UnityEditor.AssetDatabase.LoadAssetAtPath<Shader>(path);
#else
        return Shader.Find("Standard");
#endif
    }
}