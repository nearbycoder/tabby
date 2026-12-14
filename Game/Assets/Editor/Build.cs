using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace NightShift.Editor
{
    public static class Build
    {
        const string ScenePath="Assets/Scenes/NightShift.unity";
        const string Bundle="com.nearbycoder.gizmosnightshift";

        [MenuItem("Night Shift/Prepare project")]
        public static void Prepare()
        {
            EditorSettings.defaultBehaviorMode=EditorBehaviorMode.Mode2D;
            if(!File.Exists(ScenePath))
            {
                var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
                var root=new GameObject("Night Shift");
                root.AddComponent<NightGame>();
                EditorSceneManager.SaveScene(scene,ScenePath);
            }
            EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
            PlayerSettings.companyName="Nearbycoder";
            PlayerSettings.productName="Gizmo's Night Shift";
            PlayerSettings.bundleVersion="1.0.0";
            PlayerSettings.SplashScreen.show=false;
            PlayerSettings.SplashScreen.showUnityLogo=false;
            PlayerSettings.defaultScreenWidth=1280;
            PlayerSettings.defaultScreenHeight=720;
            PlayerSettings.defaultWebScreenWidth=1280;
            PlayerSettings.defaultWebScreenHeight=720;
            PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
            PlayerSettings.resizableWindow=true;
            PlayerSettings.runInBackground=false;
            PlayerSettings.defaultInterfaceOrientation=UIOrientation.AutoRotation;
            PlayerSettings.allowedAutorotateToPortrait=true;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown=true;
            PlayerSettings.allowedAutorotateToLandscapeLeft=true;
            PlayerSettings.allowedAutorotateToLandscapeRight=true;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone,Bundle);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,Bundle);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS,Bundle);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Standalone,ScriptingImplementation.Mono2x);
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
            PlayerSettings.SetArchitecture(NamedBuildTarget.Standalone,2);
            // Keep a second rendering path for desktops lacking a D3D device.
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,new[]{
                GraphicsDeviceType.Direct3D11, GraphicsDeviceType.Direct3D12, GraphicsDeviceType.Vulkan,
                GraphicsDeviceType.OpenGLCore
            });
            PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
            PlayerSettings.Android.bundleVersionCode=1;
            PlayerSettings.iOS.buildNumber="1";
            PlayerSettings.iOS.targetOSVersionString="15.0";
            PlayerSettings.iOS.appleEnableAutomaticSigning=false;
            PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback=true;
            PlayerSettings.WebGL.dataCaching=false;
            PlayerSettings.WebGL.initialMemorySize=128;
            var icon=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Icon.png");
            PlayerSettings.SetIcons(NamedBuildTarget.Unknown,new[]{icon},IconKind.Any);
            AssetDatabase.SaveAssets();
        }

        public static void Player()=>Compile(false,false);
        public static void TestPlayer()=>Compile(true,false);
        public static void Simulator()=>Compile(false,true);
        static void Compile(bool qa,bool simulator)
        {
            var target=EditorUserBuildSettings.activeBuildTarget;
            Prepare();
            string path;
            switch(target)
            {
                case BuildTarget.StandaloneOSX:path="Mac/GizmosNightShift.app";break;
                case BuildTarget.StandaloneWindows64:path="Windows/GizmosNightShift.exe";break;
                case BuildTarget.StandaloneLinux64:path="Linux/GizmosNightShift.x86_64";break;
                case BuildTarget.Android:
                    EditorUserBuildSettings.buildAppBundle=false;
                    EditorUserBuildSettings.exportAsGoogleAndroidProject=false;
                    var signing=Environment.GetEnvironmentVariable("NIGHT_SHIFT_SIGNING");
                    if(!qa && !string.IsNullOrEmpty(signing))
                    {
                        string pass=File.ReadAllText(Path.Combine(signing,"passphrase")).Trim();
                        PlayerSettings.Android.useCustomKeystore=true;
                        PlayerSettings.Android.keystoreName=Path.Combine(signing,"nightshift.keystore");
                        PlayerSettings.Android.keystorePass=pass;
                        PlayerSettings.Android.keyaliasName="nightshift";
                        PlayerSettings.Android.keyaliasPass=pass;
                    }
                    path="Android/GizmosNightShift.apk";
                    break;
                case BuildTarget.iOS:
                    PlayerSettings.iOS.sdkVersion=simulator?iOSSdkVersion.SimulatorSDK:iOSSdkVersion.DeviceSDK;
                    if(simulator)PlayerSettings.iOS.simulatorSdkArchitecture=AppleMobileArchitectureSimulator.ARM64;
                    path=simulator?"Simulator":"iOS";break;
                case BuildTarget.WebGL:path="Web";break;
                default:throw new NotSupportedException(target.ToString());
            }
            path=Path.GetFullPath("../Builds/"+(qa?"QA/":"")+path);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var options=new BuildPlayerOptions{
                scenes=new[]{ScenePath},locationPathName=path,target=target,options=BuildOptions.None,
                extraScriptingDefines=qa?new[]{"NIGHTSHIFT_QA"}:new string[0]
            };
            var desktop=BuildPipeline.GetBuildTargetGroup(target)==BuildTargetGroup.Standalone;
            var compiler=PlayerSettings.GetAdditionalCompilerArguments(NamedBuildTarget.Standalone);
            try
            {
                if(desktop)
                {
                    // Keep the machine's absolute debug file path out of the
                    // managed player. Leave the editor's normal symbols alone.
                    var args=new System.Collections.Generic.List<string>(compiler);
                    args.Add("/pathmap:\""+Path.GetFullPath(".")+"=/_/Game\"");
                    PlayerSettings.SetAdditionalCompilerArguments(NamedBuildTarget.Standalone,args.ToArray());
                }
                var report=BuildPipeline.BuildPlayer(options);
                Debug.Log("Night Shift build "+target+" "+report.summary.result+" "+report.summary.totalSize+" bytes");
                if(report.summary.result!=BuildResult.Succeeded)
                    throw new Exception("Build ended with "+report.summary.totalErrors+" errors. See the editor log.");
            }
            finally
            {
                if(desktop)PlayerSettings.SetAdditionalCompilerArguments(NamedBuildTarget.Standalone,compiler);
                if(target==BuildTarget.Android)
                {
                    PlayerSettings.Android.useCustomKeystore=false;
                    PlayerSettings.Android.keystoreName="";
                    PlayerSettings.Android.keyaliasName="";
                    PlayerSettings.Android.keystorePass="";
                    PlayerSettings.Android.keyaliasPass="";
                    AssetDatabase.SaveAssets();
                }
            }
        }
    }
}
