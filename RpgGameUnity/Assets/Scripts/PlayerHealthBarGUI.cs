using UnityEngine;

public class PlayerHealthBarGUI : MonoBehaviour
{
    public PlayerStatsAndCombat playerCombat;
    public Vector2 position = new Vector2(20f, 20f);
    public Vector2 size = new Vector2(240f, 26f);
    public bool showNumbers = true;

    private Texture2D bgTex;
    private Texture2D hpTex;

    private void Awake()
    {
        if (playerCombat == null)
            playerCombat = GetComponent<PlayerStatsAndCombat>();

        if (playerCombat == null)
            playerCombat = FindAnyObjectByType<PlayerStatsAndCombat>();

        bgTex = MakeTex(new Color(0.12f, 0.12f, 0.12f, 0.85f));
        hpTex = MakeTex(new Color(0.82f, 0.16f, 0.16f, 0.95f));
    }

    private void OnGUI()
    {
        if (playerCombat == null) return;

        int maxHp = Mathf.Max(1, playerCombat.maxHp);
        int curHp = Mathf.Clamp(playerCombat.currentHp, 0, maxHp);
        float ratio = (float)curHp / maxHp;

        GUI.DrawTexture(new Rect(position.x, position.y, size.x, size.y), bgTex);
        GUI.DrawTexture(new Rect(position.x + 2f, position.y + 2f, (size.x - 4f) * ratio, size.y - 4f), hpTex);

        if (showNumbers)
        {
            GUIStyle style = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };
            GUI.Label(new Rect(position.x, position.y, size.x, size.y), $"HP {curHp} / {maxHp}", style);
        }
    }

    private void OnDestroy()
    {
        if (bgTex != null) Destroy(bgTex);
        if (hpTex != null) Destroy(hpTex);
    }

    private static Texture2D MakeTex(Color color)
    {
        Texture2D tex = new Texture2D(1, 1);
        tex.SetPixel(0, 0, color);
        tex.Apply();
        return tex;
    }
}