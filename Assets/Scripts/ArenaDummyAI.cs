using UnityEngine;

// 혼자서도 전투를 테스트할 수 있게 하는 단순 허수아비 AI.
// 가장 가까운 적에게 다가가고, 사거리 안이면 기본 공격, 가끔 핵심 스킬을 쓴다.
public class ArenaDummyAI : MonoBehaviour
{
    public ArenaHeroBase hero;
    public float preferredRange = 3.5f;

    private float coreTimer;
    private float strafeSeed;

    private void Awake()
    {
        if (hero == null) hero = GetComponent<ArenaHeroBase>();
        coreTimer = Random.Range(2f, 5f);
        strafeSeed = Random.Range(0f, 100f);
    }

    private void Update()
    {
        if (hero == null || hero.IsDead) return;

        ArenaHeroBase target = FindNearestEnemy();
        if (target == null) return;

        Vector3 toTarget = target.transform.position - transform.position;
        toTarget.y = 0f;
        float distance = toTarget.magnitude;
        Vector3 dir = distance > 0.001f ? toTarget / distance : transform.forward;

        Vector2 move = Vector2.zero;
        if (distance > preferredRange)
        {
            move = new Vector2(dir.x, dir.z);
        }
        else
        {
            // 제자리에서 살짝 좌우로 흔들리며 조준을 어렵게 한다.
            Vector3 side = Vector3.Cross(Vector3.up, dir);
            float wave = Mathf.Sin(Time.time * 1.7f + strafeSeed);
            move = new Vector2(side.x, side.z) * wave * 0.6f;
        }
        hero.Move(move);

        if (distance < 8f) hero.TryBasic(dir);

        coreTimer -= Time.deltaTime;
        if (coreTimer <= 0f)
        {
            coreTimer = Random.Range(4f, 7f);
            if (distance < 9f) hero.TryCore(dir);
        }

        if (hero.HpFraction < 0.3f && distance < 4f)
            hero.TryMobility(-dir);
    }

    private ArenaHeroBase FindNearestEnemy()
    {
        ArenaHeroBase best = null;
        float bestDistance = float.MaxValue;
        foreach (ArenaHeroBase other in ArenaHeroBase.All)
        {
            if (other == null || other == hero || other.IsDead || other.teamId == hero.teamId)
                continue;
            float distance = Vector3.Distance(transform.position, other.transform.position);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = other;
            }
        }
        return best;
    }
}
