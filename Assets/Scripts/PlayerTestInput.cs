using UnityEngine;

public class PlayerTestInput : MonoBehaviour
{
    public ArenaHeroBase hero;

    private void Awake()
    {
        if (hero == null) hero = GetComponent<ArenaHeroBase>();
    }

    private void Update()
    {
        if (hero == null) return;

        // WASD 이동 (추후 모바일 가상 조이스틱 Vector2로 교체)
        Vector2 move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        hero.Move(move);

        // 마우스 커서 바닥 방향 계산 (추후 우측 드래그 조준선으로 교체)
        Vector3 aimDir = hero.transform.forward;
        Camera cam = Camera.main;
        if (cam != null)
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            Plane ground = new Plane(Vector3.up, new Vector3(0f, hero.transform.position.y, 0f));
            if (ground.Raycast(ray, out float enter))
            {
                Vector3 point = ray.GetPoint(enter);
                Vector3 toPoint = point - hero.transform.position;
                toPoint.y = 0f;
                if (toPoint.sqrMagnitude > 0.04f) aimDir = toPoint.normalized;
            }
        }

        if (Input.GetMouseButton(0)) hero.TryBasic(aimDir);                 // 좌클릭: 기본 공격
        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Q))    // 우클릭/Q: 핵심 스킬
            hero.TryCore(aimDir);
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.LeftShift))
            hero.TryMobility(aimDir);                                       // 스페이스/쉬프트: 이동기
    }
}
