using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class DhakaSceneBuilder
{
    [MenuItem("TGB1/Create Dhaka City")]
    public static void CreateCity()
    {
        var scene = EditorSceneManager.NewScene(
            NewSceneSetup.EmptyScene,
            NewSceneMode.Single
        );

        CreateCube("Ground",
            new Vector3(0,-0.5f,0),
            new Vector3(100,1,100),
            new Color(0.25f,0.38f,0.23f));

        CreateCube("Dhaka Main Road",
            new Vector3(0,0,0),
            new Vector3(12,0.15f,100),
            Color.gray);

        CreateCube("Cross Road",
            new Vector3(0,0.05f,0),
            new Vector3(100,0.15f,10),
            Color.gray);

        for(int i=0;i<8;i++)
        {
            float z = -40 + i*11;

            CreateBuilding("Building Left "+i,
                new Vector3(-15,4,z),
                new Vector3(9,8,8));

            CreateBuilding("Building Right "+i,
                new Vector3(15,5,z+4),
                new Vector3(9,10,8));
        }

        GameObject player =
            GameObject.CreatePrimitive(PrimitiveType.Capsule);

        player.name = "TGB1_Player";
        player.transform.position = new Vector3(0,1,-12);

        Object.DestroyImmediate(
            player.GetComponent<CapsuleCollider>());

        player.AddComponent<CharacterController>();
        player.AddComponent<ThirdPersonController>();

        GameObject cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";

        Camera camera = cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<AudioListener>();

        CameraFollow follow =
            cameraObject.AddComponent<CameraFollow>();

        follow.target = player.transform;

        cameraObject.transform.position =
            player.transform.position + new Vector3(0,3,-5);

        player.GetComponent<ThirdPersonController>()
            .cameraTransform = cameraObject.transform;

        GameObject sun = new GameObject("Sun");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        sun.transform.rotation = Quaternion.Euler(50,-30,0);

        EditorSceneManager.SaveScene(
            scene, "Assets/TGB1/Scenes/DhakaCity.unity");

        Debug.Log("TGB 1 Dhaka City Scene Created!");
    }

    static void CreateCube(
        string name, Vector3 position,
        Vector3 scale, Color color)
    {
        GameObject obj =
            GameObject.CreatePrimitive(PrimitiveType.Cube);

        obj.name = name;
        obj.transform.position = position;
        obj.transform.localScale = scale;

        Material material = new Material(
            Shader.Find("Standard"));

        material.color = color;
        obj.GetComponent<Renderer>().sharedMaterial = material;
    }

    static void CreateBuilding(
        string name, Vector3 position, Vector3 scale)
    {
        CreateCube(name, position, scale,
            new Color(0.65f,0.65f,0.68f));
    }
}
