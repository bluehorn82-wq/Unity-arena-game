using UnityEngine;

// ③ 로켓: 직선 투사체 / 맞으면 위치를 바꾸는 스왑 표식 / 블링크
public class HeroRocket : ArenaHeroBase
{
    protected override void Awake()
    {
        base.Awake();
        heroType = HeroType.Rocket;
    }

    protected override void ExecuteBasicAttack(Vector3 dir)
    {
        SpawnProjectile(dir, 20f, 110f, color: new Color(0.4f, 0.8f, 1f));
    }

    protected override void ExecuteCoreSkill(Vector3 dir)
    {
        SpawnProjectile(dir, 18f, 60f, swap: true,
            scale: 0.55f, color: new Color(0.75f, 0.4f, 1f));
    }

    protected override void ExecuteMobilitySkill(Vector3 dir)
    {
        Teleport(transform.position + dir * 6f); // 블링크
        SpawnTemporaryVisual(PrimitiveType.Sphere, transform.position,
            Vector3.one * 1.4f, new Color(0.75f, 0.4f, 1f), 0.2f);
    }
}
