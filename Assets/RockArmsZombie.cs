using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[DisallowMultipleComponent]
public class RockArmsZombie : MonoBehaviour
{
    [Header("Arming")]
    public float armingDelay = 1.0f;
    public string[] neutralizingTags = { "Spike", "Enemy" };

    [Header("Zombie Setup")]
    public int   zombieDamage       = 15;
    public float zombieSpeed        = 3.5f;
    public float zombieMaxSpeed     = 4.0f;
    public float zombieAcceleration = 14f;
    public float zombieSpinSpeed    = 360f;
    public Color zombieTint         = new Color(1f, 0.2f, 0.2f, 1f); // 红色主体

    [Header("Ground Hug (pass-through to ZombieRock)")]
    public LayerMask groundMask;
    public float groundStickDistance = 0.02f;
    public float probeRadius         = 0.475f;
    public float probeDistance       = 0.9f;
    public float snapStrength        = 60f;
    public float alignTorque         = 12f;

    [Header("Eyes (procedural on the sprite)")]
    public Color eyeColor   = Color.black;
    [Range(0.05f, 0.6f)] public float eyeLengthRatio  = 0.45f; // 眼睛长度相对半径
    [Range(0.02f, 0.3f)] public float eyeWidthRatio   = 0.10f; // 眼睛粗细相对半径
    [Range(0f, 0.6f)]   public float eyeOffsetXRatio = 0.28f; // 左右偏移相对半径
    [Range(0f, 0.6f)]   public float eyeOffsetYRatio = 0.16f; // 向上偏移相对半径
    [Range(-60f, 60f)]    public float eyeAngle = 25f;          // 左正右负

    bool neutralized;
    bool becameZombie;
    SpriteRenderer sr;
    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>(true);
    }

    void OnEnable()
    {
        StartCoroutine(ArmTimer());
    }

    IEnumerator ArmTimer()
    {
        yield return new WaitForSeconds(armingDelay);
        if (!neutralized && !becameZombie) BecomeZombie();
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (TagIsNeutralizing(c.collider.tag)) neutralized = true;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (TagIsNeutralizing(other.tag)) neutralized = true;
    }
    bool TagIsNeutralizing(string tagStr)
    {
        for (int i = 0; i < neutralizingTags.Length; i++)
            if (tagStr == neutralizingTags[i]) return true;
        return false;
    }

    void BecomeZombie()
    {
        becameZombie = true;

        // 物理设置
        if (rb)
        {
            rb.gravityScale = 0f;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.constraints &= ~RigidbodyConstraints2D.FreezePosition;
        }

        // 挂上你“稳定好用”的 ZombieRock 并透传参数
        if (!TryGetComponent<ZombieRock>(out var z))
            z = gameObject.AddComponent<ZombieRock>();
        z.damage       = zombieDamage;
        z.moveSpeed    = zombieSpeed;
        z.maxSpeed     = zombieMaxSpeed;
        z.acceleration = zombieAcceleration;
        z.spinSpeed    = zombieSpinSpeed;
        z.groundMask          = groundMask.value == 0 ? LayerMask.GetMask("Ground") : groundMask;
        z.groundStickDistance = groundStickDistance;
        z.probeRadius         = probeRadius;
        z.probeDistance       = probeDistance;
        z.snapStrength        = snapStrength;
        z.alignTorque         = alignTorque;

        // === 生成“红色圆形 + 黑色斜线眼睛”的贴图，并替换 Sprite ===
        if (sr)
        {
            var newSprite = MakeZombieFaceSprite(sr.sprite, zombieTint, eyeColor);
            if (newSprite != null)
            {
                // 用新图；把 Color 设为白色以避免再次叠色
                sr.sprite = newSprite;
                sr.color  = Color.white;
            }
            else
            {
                // 兜底：若生成失败，至少把原图染红
                sr.color = zombieTint;
            }
        }
    }

    // ---------------------------------------------------------------------
    // 生成一张与原 sprite 尺寸/像素密度一致的贴图：红色圆 + 两条黑色斜线眼睛
    // ---------------------------------------------------------------------
    Sprite MakeZombieFaceSprite(Sprite original, Color bodyCol, Color eyeCol)
    {
        int texW = 256, texH = 256;
        float ppu = 100f; // pixels per unit
        if (original)
        {
            // 用原图的像素尺寸与 PPU，保证替换后世界尺寸不变
            texW = Mathf.RoundToInt(original.rect.width);
            texH = Mathf.RoundToInt(original.rect.height);
            ppu  = original.pixelsPerUnit;
        }
        // 正方形更美观：取短边
        int size = Mathf.Max(32, Mathf.Min(texW, texH));

        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;

        var pixels = new Color32[size * size];

        // 圆形参数
        float cx = (size - 1) * 0.5f;
        float cy = (size - 1) * 0.5f;
        float r  = (size - 2) * 0.5f; // 留 1px 边防锯齿

        // 眼睛参数（相对半径）
        float eyeLen = eyeLengthRatio  * r * 2f; // 转回像素尺度
        float eyeWid = Mathf.Max(1f, eyeWidthRatio * r * 2f);
        float offX   = eyeOffsetXRatio * r;
        float offY   = eyeOffsetYRatio * r;

        // 预计算角度
        float radL = Mathf.Deg2Rad *  eyeAngle;
        float radR = Mathf.Deg2Rad * -eyeAngle;
        float cosL = Mathf.Cos(radL), sinL = Mathf.Sin(radL);
        float cosR = Mathf.Cos(radR), sinR = Mathf.Sin(radR);

        // 扫描像素
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - cx;
                float dy = y - cy;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                Color col = new Color(0,0,0,0); // 默认透明

                if (dist <= r)
                {
                    // 圆内先填充红色主体
                    col = bodyCol;

                    // 眼睛判断：将像素转换到“眼睛局部坐标”，做旋转矩形内测试
                    // 左眼中心 (-offX, +offY)，角 +eyeAngle
                    float lx = dx + offX;
                    float ly = dy - offY;
                    float lx2 =  lx * cosL + ly * sinL;
                    float ly2 = -lx * sinL + ly * cosL;

                    bool inLeft = (Mathf.Abs(ly2) <= eyeWid * 0.5f) && (Mathf.Abs(lx2) <= eyeLen * 0.5f);

                    // 右眼中心 (+offX, +offY)，角 -eyeAngle
                    float rx = dx - offX;
                    float ry = dy - offY;
                    float rx2 =  rx * cosR + ry * sinR;
                    float ry2 = -rx * sinR + ry * cosR;

                    bool inRight = (Mathf.Abs(ry2) <= eyeWid * 0.5f) && (Mathf.Abs(rx2) <= eyeLen * 0.5f);

                    if (inLeft || inRight) col = eyeCol; // 眼睛覆盖在主体之上
                }

                pixels[y * size + x] = col;
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply(false, false);

        // pivot 取中心；用原 PPU，确保世界尺寸一致
        var spr = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), ppu);
        spr.name = "ZombieFaceRuntime";
        return spr;
    }
}
