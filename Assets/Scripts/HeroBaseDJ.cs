using UnityEngine;

// ④ 베이스 DJ: 음파 부채꼴 / 시전 후 광역 펄스(시전 중 피격 시 중단) / 대시
public class HeroBaseDJ : ArenaHeroBase
{
    protected override void Awake()
    {
        base.Awake();
        heroType = HeroType.Base;
    }

    protected override void ExecuteBasicAttack(Vector3 dir)
    {
        DamageCone(dir, 5f, 70f, 80f, 4f);
        SpawnTemporaryVisual(PrimitiveType.Sphere,
            transform.position + dir * 2.5f + Vector3.up * 0.3f,
            new Vector3(3.6f, 1.4f, 3.6f), new Color(0.3f, 0.95f, 0.85f), 0.18f);
    }

    protected override void ExecuteCoreSkill(Vector3 dir)
    {
        // 0.8초 시전. 시전 중 피해를 받으면 중단된다(시전 차단 테스트용).
        BeginCast(0.8f, () =>
        {
            DamageRadius(transform.position, 6f, 180f, 10f);
            SpawnTemporaryVisual(PrimitiveType.Cylinder,
                new Vector3(transform.position.x, 0.15f, transform.position.z),
                new Vector3(12f, 0.25f, 12f), new Color(0.3f, 0.95f, 0.85f), 0.3f);
        });
    }

    protected override void ExecuteMobilitySkill(Vector3 dir)
    {
        Dash(dir, 5f, 0.16f);
    }
}
