using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[DisallowMultipleComponent]
public class RockArmsZombie : MonoBehaviour
{
    [Header("Arming")]
    public float armingDelayMin = 6.0f;
    public float armingDelayMax = 7.0f;
    public string[] neutralizingTags = { "Spike", "Enemy" };

    [Header("Zombie Setup")]
    public int   zombieDamage       = 15;
    public float zombieSpeed        = 2.0f;
    public float zombieMaxSpeed     = 2.5f;
    public float zombieAcceleration = 14f;
    public float zombieSpinSpeed    = 360f;
    public Color zombieTint         = new Color(1f, 0.2f, 0.2f, 1f);

    [Header("Ground Hug")]
    public LayerMask groundMask;
    public float groundStickDistance = 0.02f;
    public float probeRadius         = 0.475f;
    public float probeDistance       = 0.9f;
    public float snapStrength        = 60f;
    public float alignTorque         = 12f;

    [Header("Eyes")]
    public Color eyeColor   = Color.black;
    [Range(0.05f, 0.6f)] public float eyeLengthRatio  = 0.45f;
    [Range(0.02f, 0.3f)] public float eyeWidthRatio   = 0.10f;
    [Range(0f, 0.6f)]   public float eyeOffsetXRatio = 0.28f;
    [Range(0f, 0.6f)]   public float eyeOffsetYRatio = 0.16f;
    [Range(-60f, 60f)]    public float eyeAngle = 25f;

    bool neutralized;
    bool becameZombie;
    bool countedInAnalytics = false;  // ✅ Prevent double counting
    SpriteRenderer sr;
    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>(true);
    }

    void OnEnable()
    {
        // ✅ Increment rock count in analytics when spawned
        if (!countedInAnalytics)
        {
            Analytics analytics = FindFirstObjectByType<Analytics>();
            if (analytics != null)
            {
                analytics.IncrementNumRocks();
                countedInAnalytics = true;
                Debug.Log("Rock spawned - Analytics incremented");
            }
            else
            {
                Debug.LogWarning("Analytics script not found in scene!");
            }
        }
        
        StartCoroutine(ArmTimer());
    }

    IEnumerator ArmTimer()
    {
        float delay = Random.Range(armingDelayMin, armingDelayMax);
        yield return new WaitForSeconds(delay);
        
        if (!neutralized && !becameZombie) 
            BecomeZombie();
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (TagIsNeutralizing(c.collider.tag) && !neutralized)
        {
            neutralized = true;
            // Rock stays alive for platforming
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (TagIsNeutralizing(other.tag) && !neutralized)
        {
            neutralized = true;
            // Rock stays alive for platforming
        }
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

        if (rb)
        {
            rb.gravityScale = 0f;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            rb.constraints &= ~RigidbodyConstraints2D.FreezePosition;
        }

        if (!TryGetComponent<ZombieRock>(out var z))
            z = gameObject.AddComponent<ZombieRock>();

        z.damage       = zombieDamage;
        z.moveSpeed    = zombieSpeed;
        z.maxSpeed     = zombieMaxSpeed;
        z.accelPerStep = zombieAcceleration;

        z.groundMask   = groundMask.value == 0 ? LayerMask.GetMask("Ground") : groundMask;
        z.probeRadius  = probeRadius;
        z.probeDistance= probeDistance;
        z.stickDist    = groundStickDistance;
        z.snapK        = snapStrength;
        z.snapD        = alignTorque;

        if (sr)
        {
            var newSprite = MakeZombieFaceSprite(sr.sprite, zombieTint, eyeColor);
            if (newSprite != null)
            {
                sr.sprite = newSprite;
                sr.color  = Color.white;
            }
            else
            {
                sr.color = zombieTint;
            }
        }
    }

    Sprite MakeZombieFaceSprite(Sprite original, Color bodyCol, Color eyeCol)
    {
        int texW = 256, texH = 256;
        float ppu = 100f;
        if (original)
        {
            texW = Mathf.RoundToInt(original.rect.width);
            texH = Mathf.RoundToInt(original.rect.height);
            ppu  = original.pixelsPerUnit;
        }
        int size = Mathf.Max(32, Mathf.Min(texW, texH));

        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;

        var pixels = new Color32[size * size];

        float cx = (size - 1) * 0.5f;
        float cy = (size - 1) * 0.5f;
        float r  = (size - 2) * 0.5f;

        float eyeLen = eyeLengthRatio  * r * 2f;
        float eyeWid = Mathf.Max(1f, eyeWidthRatio * r * 2f);
        float offX   = eyeOffsetXRatio * r;
        float offY   = eyeOffsetYRatio * r;

        float radL = Mathf.Deg2Rad *  eyeAngle;
        float radR = Mathf.Deg2Rad * -eyeAngle;
        float cosL = Mathf.Cos(radL), sinL = Mathf.Sin(radL);
        float cosR = Mathf.Cos(radR), sinR = Mathf.Sin(radR);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - cx;
                float dy = y - cy;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                Color col = new Color(0,0,0,0);

                if (dist <= r)
                {
                    col = bodyCol;

                    float lx = dx + offX;
                    float ly = dy - offY;
                    float lx2 =  lx * cosL + ly * sinL;
                    float ly2 = -lx * sinL + ly * cosL;
                    bool inLeft = (Mathf.Abs(ly2) <= eyeWid * 0.5f) && (Mathf.Abs(lx2) <= eyeLen * 0.5f);

                    float rx = dx - offX;
                    float ry = dy - offY;
                    float rx2 =  rx * cosR + ry * sinR;
                    float ry2 = -rx * sinR + ry * cosR;
                    bool inRight = (Mathf.Abs(ry2) <= eyeWid * 0.5f) && (Mathf.Abs(rx2) <= eyeLen * 0.5f);

                    if (inLeft || inRight) col = eyeCol;
                }

                pixels[y * size + x] = col;
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply(false, false);

        var spr = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), ppu);
        spr.name = "ZombieFaceRuntime";
        return spr;
    }
}
