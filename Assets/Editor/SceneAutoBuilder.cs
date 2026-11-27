using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public class SceneAutoBuilder
{
    [MenuItem("Build/Build Bermuda Scene")]
    public static void CreateBermudaScene()
    {
        // Cria uma nova cena limpa
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // 1. Criar o Jogador
        GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.tag = "Player";
        player.transform.position = new Vector3(0, 1, 0);
        player.AddComponent<CharacterController>();
        PlayerMobileController controller = player.AddComponent<PlayerMobileController>();
        PlayerHealth health = player.AddComponent<PlayerHealth>();
        MobileTouchControls touch = player.AddComponent<MobileTouchControls>();
        controller.touchControls = touch;

        // 2. Criar Câmera no Ombro (Estilo TPS 2018)
        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        Camera cam = camObj.AddComponent<Camera>();
        camObj.transform.SetParent(player.transform);
        camObj.transform.localPosition = new Vector3(0.5f, 1.5f, -2.5f);
        controller.cameraHolder = camObj.transform;

        // 3. Sistema de Arma
        WeaponSystem weapon = player.AddComponent<WeaponSystem>();
        weapon.playerCamera = cam;

        // 4. Criar o Mapa Bermuda
        GameObject mapManager = new GameObject("BermudaMapManager");
        mapManager.AddComponent<BermudaMapGenerator>();

        // 5. Salvar a Cena
        if (!System.IO.Directory.Exists("Assets/Scenes"))
        {
            System.IO.Directory.CreateDirectory("Assets/Scenes");
        }
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Bermuda2018.unity");
    }
}
