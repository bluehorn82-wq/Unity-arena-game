using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public enum HeroType { Mocha, KangSokgu, Rocket, Base }

[RequireComponent(typeof(CharacterController))]
public class ArenaHeroBase : MonoBehaviour
{
    public static readonly List<ArenaHeroBase> All = new List<ArenaHeroBase>();

    [Header("기본 스탯")]
    public HeroType heroType;
    public int teamId = 0; // 0: Blue, 1: Red
    public float maxHp = 1000f;
    public float currentHp;
    public float moveSpeed = 6f;

    [Header("쿨타임 설정")]
    public float basicCd = 0.6f;
    public float coreCd = 5.0f;
    public float mobilityCd = 4.0f;

    public bool IsDead { get; private set; }
    public bool IsCasting { get; private set; }
    public float BasicCooldownRemaining { get; private set; }
    public float CoreCooldownRemaining { get; private set; }
    public float MobilityCooldownRemaining { get; private set; }
    public Vector3 AimDirection { get; private set; } = Vector3.forward;
    public float HpFraction => maxHp <= 0f ? 0f : Mathf.Clamp01(currentHp / maxHp);

    protected CharacterController controller;
    private Vector3 knockbackVelocity;
    private Vector3 slideVelocity;
    private float slowFactor = 1f;
    private float slowUntil;
    private float slipUntil;
    private Coroutine castRoutine;
    private Coroutine dashRoutine;
    private Vector3 spawnPosition;
    private Quaternion spawnRotation;

    protected virtual void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (controller == null) controller = gameObject.AddComponent<CharacterController>();
        controller.height = 2f;
        controller.radius = 0.5f;
        controller.center = Vector3.zero;

        // Capsule primitive의 기본 콜라이더와 CharacterController가 겹치지 않게 제거한다.
        CapsuleCollider capsule = GetComponent<CapsuleCollider>();
        if (capsule != null) Destroy(capsule);

        currentHp = maxHp;
    }

    protected virtual void Start()
    {
        spawnPosition = transform.position;
        spawnRotation = transform.rotation;
    }

    protected virtual void OnEnable()
    {
        if (!All.Contains(this)) All.Add(this);
    }

    protected virtual void OnDisable()
    {
        All.Remove(this);
    }

    protected virtual void Update()
    {
        BasicCooldownRemaining = Mathf.Max(0f, BasicCooldownRemaining - Time.deltaTime);
        CoreCooldownRemaining = Mathf.Max(0f, CoreCooldownRemaining - Time.deltaTime);
        MobilityCooldownRemaining = Mathf.Max(0f, MobilityCooldownRemaining - Time.deltaTime);

        if (IsDead || controller == null || !controller.enabled) return;

        Vector3 extra = knockbackVelocity + slideVelocity;
        if (extra.sqrMagnitude > 0.0001f)
        {
            controller.Move(extra * Time.deltaTime);
            knockbackVelocity = Vector3.Lerp(knockbackVelocity, Vector3.zero, 8f * Time.deltaTime);
            slideVelocity = Vector3.Lerp(slideVelocity, Vector3.zero, 2.5f * Time.deltaTime);
        }

        // 바닥 아래로 떨어지지 않게 약한 중력을 적용한다.
        if (!controller.isGrounded)
            controller.Move(Vector3.down * 9.8f * Time.deltaTime);
    }

    public void Move(Vector2 input)
    {
        if (IsDead || IsCasting || controller == null || !controller.enabled) return;
        if (input.sqrMagnitude > 1f) input = input.normalized;

        float speed = moveSpeed;
        if (Time.time < slowUntil) speed *= slowFactor;

        Vector3 dir = new Vector3(input.x, 0f, input.y);
        if (Time.time < slipUntil)
        {
            // 미끄러운 장판: 입력 반응은 둔해지고 기존 미끄러짐이 남는다.
            slideVelocity += dir * speed * 1.6f * Time.deltaTime * 4f;
            dir *= 0.35f;
        }

        if (dir.sqrMagnitude > 0.001f)
        {
            AimDirection = dir.normalized;
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(AimDirection),
                14f * Time.deltaTime);
        }

        controller.Move(dir * speed * Time.deltaTime);
    }

    public bool TryBasic(Vector3 dir)
    {
        if (!CanAct() || BasicCooldownRemaining > 0f) return false;
        BasicCooldownRemaining = basicCd;
        ExecuteBasicAttack(NormalizeAim(dir));
        return true;
    }

    public bool TryCore(Vector3 dir)
    {
        if (!CanAct() || CoreCooldownRemaining > 0f) return false;
        CoreCooldownRemaining = coreCd;
        ExecuteCoreSkill(NormalizeAim(dir));
        return true;
    }

    public bool TryMobility(Vector3 dir)
    {
        if (!CanAct() || MobilityCooldownRemaining > 0f) return false;
        MobilityCooldownRemaining = mobilityCd;
        ExecuteMobilitySkill(NormalizeAim(dir));
        return true;
    }

    private bool CanAct() => !IsDead && !IsCasting;

    protected Vector3 NormalizeAim(Vector3 dir)
    {
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.001f) dir = transform.forward;
        AimDirection = dir.normalized;
        transform.rotation = Quaternion.LookRotation(AimDirection);
        return AimDirection;
    }

    protected virtual void ExecuteBasicAttack(Vector3 dir)
    {
        SpawnProjectile(dir, 15f, 100f);
    }

    protected virtual void ExecuteCoreSkill(Vector3 dir)
    {
        SpawnProjectile(dir, 16f, 200f);
    }

    protected virtual void ExecuteMobilitySkill(Vector3 dir)
    {
        Dash(dir, 5f, 0.18f);
    }

    public ArenaProjectile SpawnProjectile(Vector3 dir, float speed, float damage,
        int bounces = 0, bool swap = false, float scale = 0.45f, Color? color = null)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        go.name = name + "_Projectile";
        go.transform.position = transform.position + Vector3.up * 0.4f + dir * 0.9f;
        go.transform.localScale = Vector3.one * scale;

        Renderer renderer = go.GetComponent<Renderer>();
        if (renderer != null) renderer.material.color = color ?? Color.yellow;

        SphereCollider sphere = go.GetComponent<SphereCollider>();
        if (sphere != null) sphere.isTrigger = true;

        Rigidbody body = go.AddComponent<Rigidbody>();
        body.isKinematic = true;
        body.useGravity = false;

        ArenaProjectile projectile = go.AddComponent<ArenaProjectile>();
        projectile.Init(this, dir, speed, damage, bounces, swap);
        return projectile;
    }

    // 부채꼴 범위 안의 적에게 피해를 준다. 맞은 적 수를 반환한다.
    protected int DamageCone(Vector3 dir, float range, float angleDegrees, float damage,
        float knockbackForce = 0f)
    {
        int hits = 0;
        foreach (ArenaHeroBase enemy in new List<ArenaHeroBase>(All))
        {
            if (enemy == null || enemy == this || enemy.IsDead || enemy.teamId == teamId) continue;
            Vector3 toEnemy = enemy.transform.position - transform.position;
            toEnemy.y = 0f;
            if (toEnemy.magnitude > range) continue;
            if (Vector3.Angle(dir, toEnemy.normalized) > angleDegrees * 0.5f) continue;

            enemy.TakeDamage(damage, this);
            if (knockbackForce > 0f) enemy.ApplyKnockback(toEnemy.normalized, knockbackForce);
            hits++;
        }
        return hits;
    }

    protected int DamageRadius(Vector3 center, float radius, float damage, float knockbackForce = 0f)
    {
        int hits = 0;
        foreach (ArenaHeroBase enemy in new List<ArenaHeroBase>(All))
        {
            if (enemy == null || enemy == this || enemy.IsDead || enemy.teamId == teamId) continue;
            Vector3 offset = enemy.transform.position - center;
            offset.y = 0f;
            if (offset.magnitude > radius) continue;

            enemy.TakeDamage(damage, this);
            if (knockbackForce > 0f && offset.sqrMagnitude > 0.001f)
                enemy.ApplyKnockback(offset.normalized, knockbackForce);
            hits++;
        }
        return hits;
    }

    protected void SpawnTemporaryVisual(PrimitiveType type, Vector3 position, Vector3 scale,
        Color color, float lifetime)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name + "_Effect";
        go.transform.position = position;
        go.transform.localScale = scale;
        Collider col = go.GetComponent<Collider>();
        if (col != null) Destroy(col);
        Renderer renderer = go.GetComponent<Renderer>();
        if (renderer != null) renderer.material.color = color;
        Destroy(go, lifetime);
    }

    public void TakeDamage(float amount, ArenaHeroBase source = null, bool interruptCast = true)
    {
        if (IsDead || amount <= 0f) return;
        currentHp = Mathf.Max(0f, currentHp - amount);
        if (interruptCast && IsCasting) InterruptCast();
        if (currentHp <= 0f) Die();
    }

    public void ApplyKnockback(Vector3 dir, float force)
    {
        if (IsDead) return;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.001f) return;
        knockbackVelocity += dir.normalized * force;
    }

    public void ApplySlow(float factor, float duration)
    {
        slowFactor = Mathf.Clamp(factor, 0.1f, 1f);
        slowUntil = Time.time + duration;
    }

    public void ApplySlip(float duration)
    {
        slipUntil = Time.time + duration;
    }

    // 시전 스킬: duration 뒤 action 실행. 그 전에 피해를 받으면 중단된다.
    protected void BeginCast(float duration, Action action)
    {
        if (castRoutine != null) StopCoroutine(castRoutine);
        castRoutine = StartCoroutine(CastRoutine(duration, action));
    }

    private IEnumerator CastRoutine(float duration, Action action)
    {
        IsCasting = true;
        yield return new WaitForSeconds(duration);
        IsCasting = false;
        castRoutine = null;
        if (!IsDead) action?.Invoke();
    }

    public void InterruptCast()
    {
        if (!IsCasting) return;
        if (castRoutine != null) StopCoroutine(castRoutine);
        castRoutine = null;
        IsCasting = false;
    }

    protected void Dash(Vector3 dir, float distance, float duration)
    {
        if (dashRoutine != null) StopCoroutine(dashRoutine);
        dashRoutine = StartCoroutine(DashRoutine(dir, distance, duration));
    }

    private IEnumerator DashRoutine(Vector3 dir, float distance, float duration)
    {
        float elapsed = 0f;
        float speed = distance / Mathf.Max(0.01f, duration);
        while (elapsed < duration && !IsDead && controller != null && controller.enabled)
        {
            controller.Move(dir * speed * Time.deltaTime);
            elapsed += Time.deltaTime;
            yield return null;
        }
        dashRoutine = null;
    }

    protected void Teleport(Vector3 destination)
    {
        if (controller == null) return;
        destination.x = Mathf.Clamp(destination.x, -14f, 14f);
        destination.z = Mathf.Clamp(destination.z, -14f, 14f);
        destination.y = transform.position.y;
        controller.enabled = false;
        transform.position = destination;
        controller.enabled = true;
    }

    private void Die()
    {
        IsDead = true;
        InterruptCast();
        if (controller != null) controller.enabled = false;
        transform.rotation = Quaternion.Euler(90f, transform.eulerAngles.y, 0f);
        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        yield return new WaitForSeconds(5f);
        currentHp = maxHp;
        IsDead = false;
        knockbackVelocity = Vector3.zero;
        slideVelocity = Vector3.zero;
        transform.position = spawnPosition;
        transform.rotation = spawnRotation;
        if (controller != null) controller.enabled = true;
    }
}
