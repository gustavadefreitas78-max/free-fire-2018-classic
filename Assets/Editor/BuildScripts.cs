using UnityEditor;
using System.IO;

public class BuildScript
{
    public static void BuildAndroidAPK()
    {
        // Garante que a cena seja construída antes de compilar o APK
        SceneAutoBuilder.CreateBermudaScene();

        string[] scenes = { "Assets/Scenes/Bermuda2018.unity" };
        string buildPath = "build/Android/FreeFire2018_Classic.apk";

        Directory.CreateDirectory("build/Android");

        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
        PlayerSettings.companyName = "ClassicStudio";
        PlayerSettings.productName = "Free Fire 2018";
        PlayerSettings.applicationIdentifier = "com.classic.freefire2018";

        BuildPipeline.BuildPlayer(scenes, buildPath, BuildTarget.Android, BuildOptions.None);
    }
}
