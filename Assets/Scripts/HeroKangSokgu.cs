using UnityEngine;

// ② 강속구: 기둥에 2번 도탄하는 커브볼 / 강한 도탄 슛 / 퀵 스텝
public class HeroKangSokgu : ArenaHeroBase
{
    protected override void Awake()
    {
        base.Awake();
        heroType = HeroType.KangSokgu;
    }

    protected override void ExecuteBasicAttack(Vector3 dir)
    {
        SpawnProjectile(dir, 18f, 100f, bounces: 2, color: Color.white);
    }

    protected override void ExecuteCoreSkill(Vector3 dir)
    {
        ArenaProjectile shot = SpawnProjectile(dir, 20f, 220f,
            bounces: 2, scale: 0.7f, color: new Color(1f, 0.45f, 0.2f));
        shot.knockbackForce = 9f;
    }

    protected override void ExecuteMobilitySkill(Vector3 dir)
    {
        Dash(dir, 4f, 0.12f); // 퀵 스텝
    }
}
