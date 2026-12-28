using UnityEngine;

public class ArenaProjectile : MonoBehaviour
{
    public ArenaHeroBase owner;
    public float speed = 15f;
    public float damage = 120f;
    public int maxBounces = 0;      // 강속구 커브볼은 2 설정
    public bool isSwapMark = false; // 로켓 표식용 플래그
    public float lifeTime = 2.5f;
    public float knockbackForce = 0f;

    private Vector3 moveDir;
    private int bounceCount = 0;
    private float age;

    public void Init(ArenaHeroBase ownerHero, Vector3 dir, float spd, float dmg,
        int bounces = 0, bool swap = false)
    {
        owner = ownerHero;
        moveDir = dir;
        moveDir.y = 0f;
        moveDir = moveDir.sqrMagnitude > 0.001f ? moveDir.normalized : transform.forward;
        speed = spd;
        damage = dmg;
        maxBounces = bounces;
        isSwapMark = swap;
    }

    private void Update()
    {
        age += Time.deltaTime;
        if (age >= lifeTime)
        {
            Destroy(gameObject);
            return;
        }
        transform.position += moveDir * speed * Time.deltaTime;
        transform.Rotate(Vector3.up, 360f * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (owner == null) return;

        ArenaHeroBase hero = other.GetComponentInParent<ArenaHeroBase>();
        if (hero != null)
        {
            if (hero == owner || hero.IsDead || hero.teamId == owner.teamId) return;
            Vector3 hitDir = moveDir;
            hero.TakeDamage(damage, owner);
            if (knockbackForce > 0f) hero.ApplyKnockback(hitDir, knockbackForce);
            if (isSwapMark && !owner.IsDead && !hero.IsDead) SwapPositions(owner, hero);
            Destroy(gameObject);
            return;
        }

        PillarMarker pillar = other.GetComponentInParent<PillarMarker>();
        if (pillar != null)
        {
            if (bounceCount >= maxBounces)
            {
                Destroy(gameObject);
                return;
            }

            Vector3 closest = other.ClosestPoint(transform.position);
            Vector3 normal = transform.position - closest;
            normal.y = 0f;
            if (normal.sqrMagnitude < 0.001f) normal = -moveDir;
            normal = normal.normalized;

            moveDir = Vector3.Reflect(moveDir, normal);
            moveDir.y = 0f;
            moveDir = moveDir.normalized;
            transform.position += normal * 0.35f;
            bounceCount++;
        }
    }

    private static void SwapPositions(ArenaHeroBase a, ArenaHeroBase b)
    {
        Vector3 posA = a.transform.position;
        Vector3 posB = b.transform.position;

        CharacterController controllerA = a.GetComponent<CharacterController>();
        CharacterController controllerB = b.GetComponent<CharacterController>();
        if (controllerA != null) controllerA.enabled = false;
        if (controllerB != null) controllerB.enabled = false;

        a.transform.position = posB;
        b.transform.position = posA;

        if (controllerA != null) controllerA.enabled = true;
        if (controllerB != null) controllerB.enabled = true;
    }
}
