using UnityEditor;
using System.IO;

public class BuildScript
{
    public static void BuildAndroidAPK()
    {
        string[] scenes = { "Assets/Scenes/Bermuda2018.unity" };
        string buildPath = "build/Android/FreeFire2018_Classic.apk";

        // Garante que o diretorio de destino exista
        Directory.CreateDirectory("build/Android");

        // Configuracoes do APK (Estilo Classico 2018)
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
        PlayerSettings.companyName = "ClassicStudio";
        PlayerSettings.productName = "Free Fire 2018";
        PlayerSettings.applicationIdentifier = "com.classic.freefire2018";

        // Executa a compilacao
        BuildPipeline.BuildPlayer(scenes, buildPath, BuildTarget.Android, BuildOptions.None);
    }
}
