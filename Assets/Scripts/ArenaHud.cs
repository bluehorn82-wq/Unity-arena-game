using UnityEngine;
using System.Collections.Generic;

// 플레이어 체력/쿨타임과 전체 영웅 체력을 화면에 표시하는 단순 HUD.
public class ArenaHud : MonoBehaviour
{
    private ArenaHeroBase player;

    private void OnGUI()
    {
        if (player == null)
        {
            PlayerTestInput input = FindObjectOfType<PlayerTestInput>();
            if (input != null) player = input.hero;
        }

        GUI.Box(new Rect(10f, 10f, 340f, 118f), "Arena Prototype");
        GUI.Label(new Rect(20f, 34f, 320f, 22f),
            "WASD 이동 · 좌클릭 기본 · 우클릭/Q 핵심 · Space 이동기");

        if (player != null)
        {
            GUI.Label(new Rect(20f, 58f, 320f, 22f),
                $"{player.name} HP {player.currentHp:0} / {player.maxHp:0}" +
                (player.IsDead ? " (부활 대기)" : player.IsCasting ? " (시전 중)" : ""));
            DrawBar(new Rect(20f, 80f, 300f, 14f), player.HpFraction, Color.green);
            GUI.Label(new Rect(20f, 98f, 320f, 22f),
                $"쿨타임 기본 {player.BasicCooldownRemaining:0.0} · " +
                $"핵심 {player.CoreCooldownRemaining:0.0} · " +
                $"이동기 {player.MobilityCooldownRemaining:0.0}");
        }

        float y = 138f;
        foreach (ArenaHeroBase hero in new List<ArenaHeroBase>(ArenaHeroBase.All))
        {
            if (hero == null) continue;
            string team = hero.teamId == 0 ? "Blue" : "Red";
            GUI.Label(new Rect(10f, y, 220f, 20f),
                $"[{team}] {hero.name} {hero.currentHp:0}" + (hero.IsDead ? " (사망)" : ""));
            DrawBar(new Rect(230f, y + 3f, 110f, 11f), hero.HpFraction,
                hero.teamId == 0 ? Color.cyan : Color.red);
            y += 22f;
        }
    }

    private static void DrawBar(Rect rect, float fraction, Color color)
    {
        Color previous = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.55f);
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = color;
        GUI.DrawTexture(new Rect(rect.x, rect.y, rect.width * Mathf.Clamp01(fraction), rect.height),
            Texture2D.whiteTexture);
        GUI.color = previous;
    }
}
