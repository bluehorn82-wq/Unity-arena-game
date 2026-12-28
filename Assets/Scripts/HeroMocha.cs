using UnityEngine;

// ① 바리스타 모카: 부채꼴 스팀 / 미끄러운 장판 / 돌진
public class HeroMocha : ArenaHeroBase
{
    public GameObject milkZonePrefab;

    protected override void Awake()
    {
        base.Awake();
        heroType = HeroType.Mocha;
    }

    protected override void ExecuteBasicAttack(Vector3 dir)
    {
        // 전방 부채꼴(60도, 사거리 4.5m) 스팀 타격
        DamageCone(dir, 4.5f, 60f, 90f, 3f);
        SpawnTemporaryVisual(PrimitiveType.Sphere,
            transform.position + dir * 2.2f + Vector3.up * 0.3f,
            new Vector3(3.2f, 1.6f, 3.2f), new Color(0.95f, 0.9f, 0.8f), 0.18f);
    }

    protected override void ExecuteCoreSkill(Vector3 dir)
    {
        Vector3 center = transform.position + dir * 3.5f;
        center.y = 0.06f;

        GameObject zone;
        if (milkZonePrefab != null)
        {
            zone = Instantiate(milkZonePrefab, center, Quaternion.identity);
        }
        else
        {
            zone = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            zone.name = "MilkZone";
            zone.transform.position = center;
            zone.transform.localScale = new Vector3(6f, 0.08f, 6f);
            Collider col = zone.GetComponent<Collider>();
            if (col != null) Destroy(col);
            Renderer renderer = zone.GetComponent<Renderer>();
            if (renderer != null) renderer.material.color = new Color(0.98f, 0.95f, 0.88f);
        }

        MilkZone milkZone = zone.GetComponent<MilkZone>();
        if (milkZone == null) milkZone = zone.AddComponent<MilkZone>();
        milkZone.Init(this);
    }

    protected override void ExecuteMobilitySkill(Vector3 dir)
    {
        Dash(dir, 5.5f, 0.18f); // 스팀 돌진
    }
}
