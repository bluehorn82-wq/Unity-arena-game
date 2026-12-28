using UnityEngine;
using System.Collections.Generic;

// 모카의 우유 장판: 안에 들어온 적을 미끄럽게 만들고 느려지게 한다.
public class MilkZone : MonoBehaviour
{
    public ArenaHeroBase owner;
    public float radius = 3f;
    public float lifeTime = 4f;

    private float age;
    private float tickTimer;

    public void Init(ArenaHeroBase ownerHero)
    {
        owner = ownerHero;
    }

    private void Update()
    {
        age += Time.deltaTime;
        if (age >= lifeTime)
        {
            Destroy(gameObject);
            return;
        }

        tickTimer -= Time.deltaTime;
        if (tickTimer > 0f) return;
        tickTimer = 0.2f;

        if (owner == null) return;
        foreach (ArenaHeroBase hero in new List<ArenaHeroBase>(ArenaHeroBase.All))
        {
            if (hero == null || hero.IsDead || hero.teamId == owner.teamId) continue;
            Vector3 offset = hero.transform.position - transform.position;
            offset.y = 0f;
            if (offset.magnitude > radius) continue;
            hero.ApplySlip(0.6f);
            hero.ApplySlow(0.65f, 0.6f);
        }
    }
}
