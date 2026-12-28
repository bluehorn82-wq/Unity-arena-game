using UnityEngine;

// 빈 씬에서 Play만 눌러도 아레나가 자동으로 만들어진다.
// 씬에 이미 영웅이 있으면 중복 생성하지 않는다.
public class ArenaBootstrap : MonoBehaviour
{
    private static bool created;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        created = false;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoCreate()
    {
        if (created) return;
        if (FindObjectOfType<ArenaHeroBase>() != null) return;
        created = true;

        GameObject root = new GameObject("ArenaBootstrap");
        root.AddComponent<ArenaBootstrap>();
        root.AddComponent<ArenaHud>();
    }

    private void Awake()
    {
        BuildArena();
    }

    private void BuildArena()
    {
        // 바닥
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(3f, 1f, 3f); // 30m x 30m
        SetColor(ground, new Color(0.32f, 0.36f, 0.4f));

        // 기둥 (도탄 판정은 PillarMarker 컴포넌트로 한다)
        CreatePillar(new Vector3(0f, 1.5f, -5f));
        CreatePillar(new Vector3(0f, 1.5f, 5f));
        CreatePillar(new Vector3(-4f, 1.5f, 0f));
        CreatePillar(new Vector3(4f, 1.5f, 0f));

        // 영웅 4명: Blue(모카=플레이어, 강속구) vs Red(로켓, 베이스 DJ)
        HeroMocha mocha = CreateHero<HeroMocha>("Mocha", 0,
            new Vector3(-8f, 1f, -5f), new Color(0.85f, 0.55f, 0.3f));
        CreateHero<HeroKangSokgu>("KangSokgu", 0,
            new Vector3(-8f, 1f, 5f), new Color(0.95f, 0.95f, 0.95f));
        CreateHero<HeroRocket>("Rocket", 1,
            new Vector3(8f, 1f, -5f), new Color(0.85f, 0.3f, 0.3f));
        CreateHero<HeroBaseDJ>("BaseDJ", 1,
            new Vector3(8f, 1f, 5f), new Color(0.55f, 0.3f, 0.85f));

        PlayerTestInput input = mocha.gameObject.AddComponent<PlayerTestInput>();
        input.hero = mocha;

        SetupCameraAndLight();
    }

    private T CreateHero<T>(string heroName, int teamId, Vector3 position, Color color)
        where T : ArenaHeroBase
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        go.name = heroName;
        go.transform.position = position;
        go.transform.rotation = Quaternion.LookRotation(
            teamId == 0 ? Vector3.right : Vector3.left);
        SetColor(go, color);

        CharacterController controller = go.AddComponent<CharacterController>();
        controller.height = 2f;
        controller.radius = 0.5f;
        controller.center = Vector3.zero;

        T hero = go.AddComponent<T>();
        hero.teamId = teamId;

        // 플레이어(모카)를 제외한 영웅은 허수아비 AI가 조종한다.
        if (typeof(T) != typeof(HeroMocha))
        {
            ArenaDummyAI ai = go.AddComponent<ArenaDummyAI>();
            ai.hero = hero;
            ai.preferredRange = typeof(T) == typeof(HeroBaseDJ) ? 3f : 5f;
        }

        return hero;
    }

    private void CreatePillar(Vector3 position)
    {
        GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pillar.name = "Pillar";
        pillar.transform.position = position;
        pillar.transform.localScale = new Vector3(1.5f, 3f, 1.5f);
        pillar.AddComponent<PillarMarker>();
        SetColor(pillar, new Color(0.55f, 0.5f, 0.45f));
    }

    private void SetupCameraAndLight()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cam = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
        }
        cam.transform.position = new Vector3(0f, 25f, -19f);
        cam.transform.LookAt(Vector3.zero);
        cam.fieldOfView = 50f;

        if (FindObjectOfType<Light>() == null)
        {
            GameObject lightObject = new GameObject("Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.1f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }
    }

    private static void SetColor(GameObject go, Color color)
    {
        Renderer renderer = go.GetComponent<Renderer>();
        if (renderer != null) renderer.material.color = color;
    }
}
