using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEngine;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.OpenXR.Features;
using UnityEngine.SceneManagement;

public static class MontarCentral {
    const string carpeta="Assets/Central";
    const string escena=carpeta+"/CentralEcuador.unity";
    [MenuItem("Fuego Claro/Abrir central de emergencias")]
    public static void Abrir(){
        if(File.Exists(escena)){EditorSceneManager.OpenScene(escena,OpenSceneMode.Additive);return;}
        var sc=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Additive);
        SceneManager.SetActiveScene(sc);
        var go=new GameObject("Central de emergencias"); var sala=go.AddComponent<SalaFC>();
        sala.Construir(); var guardia=go.AddComponent<GuardiaFC>();
        guardia.sonidoFuego=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Nature - Essentials/Ambiance_Fire_Big_Loop_Mono.wav");
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.78f,.83f,.84f);
        AssetDatabase.CreateFolder(carpeta,"Modelos");
        foreach(var r in go.GetComponentsInChildren<Renderer>()){
            var mat=r.sharedMaterial;
            if(mat && !AssetDatabase.Contains(mat))AssetDatabase.CreateAsset(mat,carpeta+"/Modelos/"+mat.name+".mat");
        }
        foreach(var mat in new[]{sala.punto,sala.seleccionado})
            if(!AssetDatabase.Contains(mat))AssetDatabase.CreateAsset(mat,carpeta+"/Modelos/"+mat.name+".mat");
        foreach(var f in go.GetComponentsInChildren<MeshFilter>()){
            var mesh=f.sharedMesh;
            if(mesh && !AssetDatabase.Contains(mesh))AssetDatabase.CreateAsset(mesh,carpeta+"/Modelos/"+mesh.name+".asset");
        }
        AssetDatabase.SaveAssets(); EditorSceneManager.SaveScene(sc,escena);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(escena,true)}.Concat(EditorBuildSettings.scenes.Where(s=>s.path!=escena)).ToArray();
        if(Enumerable.Range(0,SceneManager.sceneCount).All(i=>!SceneManager.GetSceneAt(i).isDirty))
            EditorSceneManager.OpenScene(escena);
        EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>(escena);
        if(SceneView.lastActiveSceneView)SceneView.lastActiveSceneView.LookAt(new Vector3(0,1,0),Quaternion.Euler(28,0,0),4);
        ConfigurarVR();
    }
    [MenuItem("Fuego Claro/Configurar visor PC")]
    public static void ConfigurarVR(){
        const BuildTargetGroup grupo=BuildTargetGroup.Standalone;
        if(!EditorBuildSettings.TryGetConfigObject(XRGeneralSettings.settingsKey,out XRGeneralSettingsPerBuildTarget cfg)){
            cfg=ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
            AssetDatabase.CreateAsset(cfg,carpeta+"/CentralXR.asset");
            EditorBuildSettings.AddConfigObject(XRGeneralSettings.settingsKey,cfg,true);
        }
        if(!cfg.HasManagerSettingsForBuildTarget(grupo))cfg.CreateDefaultManagerSettingsForBuildTarget(grupo);
        XRPackageMetadataStore.AssignLoader(cfg.ManagerSettingsForBuildTarget(grupo),"UnityEngine.XR.OpenXR.OpenXRLoader",grupo);
        var settings=OpenXRSettings.GetSettingsForBuildTargetGroup(grupo);
        if(settings)foreach(var f in settings.GetFeatures<OpenXRFeature>()){
            if(new[]{"OculusTouchControllerProfile","ValveIndexControllerProfile","HTCViveControllerProfile","KHRSimpleControllerProfile"}.Contains(f.GetType().Name)){
                f.enabled=true; EditorUtility.SetDirty(f);
            }
        }
        EditorUtility.SetDirty(cfg); AssetDatabase.SaveAssets();
    }
}
