using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    void Start()
    {
        RenderSettings.ambientLight = new Color(0.65f, 0.68f, 0.72f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.72f, 0.80f, 0.86f);
        RenderSettings.fogDensity = 0.003f;

        CreateGround();
        CreateRoad();
        CreateTruck();
        CreateLighting();
        CreateCamera();
    }

    void CreateGround()
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Tanah";
        ground.transform.localScale = new Vector3(12, 1, 12);
        ground.GetComponent<Renderer>().material.color = new Color(0.22f, 0.42f, 0.20f);
    }

    void CreateRoad()
    {
        GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
        road.name = "Jalan Raya";
        road.transform.position = new Vector3(0, 0.03f, 0);
        road.transform.localScale = new Vector3(7, 0.08f, 100);
        road.GetComponent<Renderer>().material.color = new Color(0.12f, 0.12f, 0.13f);

        for (int z = -45; z <= 45; z += 8)
        {
            GameObject mark = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mark.name = "Marka Jalan";
            mark.transform.position = new Vector3(0, 0.09f, z);
            mark.transform.localScale = new Vector3(0.15f, 0.02f, 3.5f);
            mark.GetComponent<Renderer>().material.color = Color.white;
        }
    }

    void CreateTruck()
    {
        GameObject truck = new GameObject("Truk Indonesia");
        truck.transform.position = new Vector3(0, 0.7f, -5);
        truck.AddComponent<TruckController>();

        CreatePart(truck.transform, "Kabin", new Vector3(0, 0.45f, -1.4f),
            new Vector3(2.1f, 1.5f, 1.8f), new Color(0.75f, 0.12f, 0.08f));
        CreatePart(truck.transform, "Bak", new Vector3(0, 0.75f, 1.1f),
            new Vector3(2.2f, 1.7f, 3.2f), new Color(0.75f, 0.75f, 0.72f));

        for (int side = -1; side <= 1; side += 2)
        {
            for (int z = -1; z <= 2; z += 3)
            {
                GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                wheel.name = "Roda";
                wheel.transform.SetParent(truck.transform);
                wheel.transform.localPosition = new Vector3(side * 1.12f, -0.35f, z);
                wheel.transform.localRotation = Quaternion.Euler(0, 0, 90);
                wheel.transform.localScale = new Vector3(0.72f, 0.25f, 0.72f);
                wheel.GetComponent<Renderer>().material.color = Color.black;
            }
        }
    }

    void CreatePart(Transform parent, string partName, Vector3 pos, Vector3 scale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = partName;
        part.transform.SetParent(parent);
        part.transform.localPosition = pos;
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().material.color = color;
    }

    void CreateLighting()
    {
        GameObject sun = new GameObject("Matahari");
        Light light = sun.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.15f;
        sun.transform.rotation = Quaternion.Euler(45, -30, 0);
    }

    void CreateCamera()
    {
        GameObject cam = new GameObject("Kamera");
        cam.tag = "MainCamera";
        cam.transform.position = new Vector3(0, 5, -13);
        cam.transform.rotation = Quaternion.Euler(12, 0, 0);
        cam.AddComponent<Camera>();
        cam.AddComponent<AudioListener>();
        cam.AddComponent<FollowTruckCamera>();
    }
}
