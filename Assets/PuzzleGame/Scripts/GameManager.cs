using System.Collections.Generic;
using UnityEngine;

// Ekta empty GameObject-e eta lagao. Baki shob (3D block, player, HUD, camera) code nijei banabe.
// Kono asset/prefab/Canvas lagbe na.
public class GameManager : MonoBehaviour
{
    const int StartHearts = 3;

    GameState state;
    readonly Stack<GameState> history = new Stack<GameState>();
    int levelIndex;

    Transform staticRoot, dynRoot, player;
    Vector3 playerTarget;
    Quaternion playerRot = Quaternion.identity;

    Material baseMat;
    readonly Dictionary<Color, Material> matCache = new Dictionary<Color, Material>();
    readonly List<Transform> spinners = new List<Transform>();
    readonly List<Transform> billboards = new List<Transform>();
    Font signFont;
    CameraRig rig;
    GUIStyle labelStyle;

    static readonly string[] HeartShape =
    {
        ".XX.XX.",
        "XXXXXXX",
        "XXXXXXX",
        ".XXXXX.",
        "..XXX..",
        "...X..."
    };

    // ------------------------------------------------------------ setup

    void Start()
    {
        Init();
        LoadLevel(0);
    }

    // Editor menu (Tools > Puzzle Game > Build Level) eta call kore,
    // jate Play chapar age-i level scene-e dekha jay.
    public void BuildPreview()
    {
        Init();
        LoadLevel(0);
    }

    void Init()
    {
        for (int i = transform.childCount - 1; i >= 0; i--) Kill(transform.GetChild(i).gameObject);
        matCache.Clear();
        spinners.Clear();
        billboards.Clear();
        history.Clear();
        player = null;

        // Default cube-er material nilam, jate URP/HDRP/Built-in shob-e kaj kore
        var tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        baseMat = tmp.GetComponent<MeshRenderer>().sharedMaterial;
        Kill(tmp);

        signFont = GetFont();
        staticRoot = new GameObject("Level Static").transform;
        staticRoot.SetParent(transform, false);
        dynRoot = new GameObject("Level Dynamic").transform;
        dynRoot.SetParent(transform, false);

        Camera cam = Camera.main;
        if (cam == null)
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            cam = go.AddComponent<Camera>();
        }
        rig = cam.GetComponent<CameraRig>();
        if (rig == null) rig = cam.gameObject.AddComponent<CameraRig>();
    }

    static Font GetFont()
    {
#if UNITY_2022_2_OR_NEWER
        return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
#else
        return Resources.GetBuiltinResource<Font>("Arial.ttf");
#endif
    }

    // Play mode-e Destroy, Editor mode-e DestroyImmediate
    static void Kill(Object o)
    {
        if (o == null) return;
        if (Application.isPlaying) Destroy(o);
        else DestroyImmediate(o);
    }

    void LoadLevel(int i)
    {
        int n = LevelData.Levels.Length;
        levelIndex = ((i % n) + n) % n;

        state = GameState.Parse(LevelData.Levels[levelIndex].rows, StartHearts);
        history.Clear();

        BuildStatic();
        BuildPlayer();
        Refresh();
        rig.Setup(new Vector3((state.W - 1) / 2f, 0f, (state.H - 1) / 2f), Mathf.Max(state.W, state.H) + 1, player);
    }

    // ------------------------------------------------------------ input / loop

    void Update()
    {
        HandleInput();

        player.position = Vector3.MoveTowards(player.position, playerTarget, 14f * Time.deltaTime);
        player.rotation = Quaternion.Slerp(player.rotation, playerRot, 15f * Time.deltaTime);

        foreach (var s in spinners) if (s != null) s.Rotate(0f, 90f * Time.deltaTime, 0f);
        foreach (var b in billboards) if (b != null) b.rotation = rig.transform.rotation;
    }

    void HandleInput()
    {
        if (GameInput.Down(KeyCode.R)) { LoadLevel(levelIndex); return; }
        if (GameInput.Down(KeyCode.Z)) { Undo(); return; }
        if (GameInput.Down(KeyCode.N)) { LoadLevel(levelIndex + 1); return; } // skip (test-er jonno)
        if (GameInput.Down(KeyCode.P)) { LoadLevel(levelIndex - 1); return; }

        if (state.won)
        {
            if (GameInput.Down(KeyCode.Space)) LoadLevel(levelIndex + 1);
            return;
        }
        if (state.hearts <= 0) return;

        Vector2Int d = Vector2Int.zero;
        if (GameInput.Down(KeyCode.W) || GameInput.Down(KeyCode.UpArrow)) d = Vector2Int.up;
        else if (GameInput.Down(KeyCode.S) || GameInput.Down(KeyCode.DownArrow)) d = Vector2Int.down;
        else if (GameInput.Down(KeyCode.A) || GameInput.Down(KeyCode.LeftArrow)) d = Vector2Int.left;
        else if (GameInput.Down(KeyCode.D) || GameInput.Down(KeyCode.RightArrow)) d = Vector2Int.right;

        if (d != Vector2Int.zero) Move(d);
    }

    void Move(Vector2Int d)
    {
        GameState snapshot = state.Clone();
        if (!state.TryMove(d)) return;

        history.Push(snapshot);
        playerRot = Quaternion.LookRotation(new Vector3(d.x, 0f, d.y));
        Refresh();
    }

    void Undo()
    {
        if (history.Count == 0) return;
        state = history.Pop();
        Refresh();
    }

    // ------------------------------------------------------------ building visuals

    static Vector3 Cell(Vector2Int p) { return new Vector3(p.x, 0f, p.y); }

    Material Mat(Color c)
    {
        Material m;
        if (!matCache.TryGetValue(c, out m))
        {
            m = new Material(baseMat);
            m.color = c;
            matCache[c] = m;
        }
        return m;
    }

    GameObject Cube(Transform parent, Vector3 localPos, Vector3 scale, Color c)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Kill(g.GetComponent<Collider>());
        g.transform.SetParent(parent, false);
        g.transform.localPosition = localPos;
        g.transform.localScale = scale;
        g.GetComponent<MeshRenderer>().sharedMaterial = Mat(c);
        return g;
    }

    static void Clear(Transform root)
    {
        for (int i = root.childCount - 1; i >= 0; i--) Kill(root.GetChild(i).gameObject);
    }

    // Jegulo kokhono bodlay na: floor, dewal, fence, ice
    void BuildStatic()
    {
        Clear(staticRoot);

        Color stoneA = new Color(0.74f, 0.74f, 0.75f), stoneB = new Color(0.64f, 0.64f, 0.66f);
        Color oakA = new Color(0.74f, 0.54f, 0.29f), oakB = new Color(0.66f, 0.47f, 0.24f);
        Color wallA = new Color(0.62f, 0.45f, 0.23f), wallB = new Color(0.56f, 0.40f, 0.20f);
        Color ice = new Color(0.62f, 0.86f, 1f);

        for (int x = 0; x < state.W; x++)
            for (int y = 0; y < state.H; y++)
            {
                Tile t = state.tiles[x, y];
                bool even = ((x + y) & 1) == 0;

                if (t == Tile.Wall)
                {
                    // Camera-r kachher dewal (x==0 ba y==0) chhoto, jate bhitor-er switch/block dekha jay
                    float wh = (x == 0 || y == 0) ? 0.35f : 1.5f;
                    Cube(staticRoot, new Vector3(x, wh / 2f, y), new Vector3(1f, wh, 1f), even ? wallA : wallB);
                    continue;
                }

                Color floor = even ? stoneA : oakA;
                if (!even && t != Tile.Ice) floor = oakB;
                if (t == Tile.Ice) floor = ice;
                Cube(staticRoot, new Vector3(x, -0.1f, y), new Vector3(1f, 0.2f, 1f), floor);

                if (t == Tile.Fence) BuildFence(x, y);
            }
    }

    void BuildFence(int x, int y)
    {
        Color c = new Color(0.55f, 0.38f, 0.18f);
        Cube(staticRoot, new Vector3(x, 0.45f, y), new Vector3(0.22f, 0.9f, 0.22f), c);

        foreach (var d in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
        {
            int nx = x + d.x, ny = y + d.y;
            if (!state.In(nx, ny)) continue;
            Tile nt = state.tiles[nx, ny];
            if (nt != Tile.Fence && nt != Tile.Wall) continue;

            Vector3 mid = new Vector3(x + d.x * 0.25f, 0f, y + d.y * 0.25f);
            Vector3 sz = d.x != 0 ? new Vector3(0.5f, 0.1f, 0.1f) : new Vector3(0.1f, 0.1f, 0.5f);
            Cube(staticRoot, mid + Vector3.up * 0.3f, sz, c);
            Cube(staticRoot, mid + Vector3.up * 0.65f, sz, c);
        }
    }

    // Jegulo prottek move-e bodlay: block, key, plate, spike, lock, door
    void Refresh()
    {
        Clear(dynRoot);
        spinners.Clear();
        billboards.Clear();

        bool open = state.GoalOpen();

        for (int x = 0; x < state.W; x++)
            for (int y = 0; y < state.H; y++)
            {
                switch (state.tiles[x, y])
                {
                    case Tile.StonePlate:
                        BuildPlate(x, y, new Color(0.80f, 0.43f, 0.28f), state.blocks[x, y] == Block.Stone);
                        break;
                    case Tile.CratePlate:
                        BuildPlate(x, y, new Color(0.20f, 0.85f, 0.40f), state.blocks[x, y] == Block.Crate);
                        break;
                    case Tile.Spike:
                        BuildSpike(x, y);
                        break;
                    case Tile.Lock:
                        Cube(dynRoot, new Vector3(x, 0.5f, y), new Vector3(0.95f, 1f, 0.95f), new Color(0.85f, 0.7f, 0.15f));
                        Cube(dynRoot, new Vector3(x, 0.5f, y), new Vector3(0.3f, 0.3f, 0.97f), new Color(0.25f, 0.2f, 0.05f));
                        Cube(dynRoot, new Vector3(x, 0.5f, y), new Vector3(0.97f, 0.3f, 0.3f), new Color(0.25f, 0.2f, 0.05f));
                        break;
                    case Tile.Goal:
                        BuildDoor(x, y, open);
                        break;
                }

                if (state.blocks[x, y] == Block.Stone)
                {
                    Cube(dynRoot, new Vector3(x, 0.43f, y), new Vector3(0.84f, 0.84f, 0.84f), new Color(0.60f, 0.60f, 0.63f));
                    Cube(dynRoot, new Vector3(x, 0.86f, y), new Vector3(0.7f, 0.04f, 0.7f), new Color(0.74f, 0.74f, 0.77f));
                }
                else if (state.blocks[x, y] == Block.Crate)
                {
                    Cube(dynRoot, new Vector3(x, 0.43f, y), new Vector3(0.84f, 0.84f, 0.84f), new Color(0.68f, 0.47f, 0.22f));
                    Cube(dynRoot, new Vector3(x, 0.43f, y), new Vector3(0.87f, 0.12f, 0.87f), new Color(0.40f, 0.26f, 0.12f));
                    Cube(dynRoot, new Vector3(x, 0.86f, y), new Vector3(0.7f, 0.04f, 0.7f), new Color(0.82f, 0.62f, 0.32f));
                }

                if (state.keys[x, y])
                {
                    var k = Cube(dynRoot, new Vector3(x, 0.45f, y), new Vector3(0.28f, 0.28f, 0.28f), new Color(1f, 0.85f, 0.1f));
                    k.transform.rotation = Quaternion.Euler(45f, 45f, 0f);
                    spinners.Add(k.transform);
                }
            }

        playerTarget = Cell(state.player);
    }

    void BuildPlate(int x, int y, Color frame, bool pressed)
    {
        Cube(dynRoot, new Vector3(x, 0.03f, y), new Vector3(0.96f, 0.06f, 0.96f), frame);
        Cube(dynRoot, new Vector3(x, 0.07f, y), new Vector3(0.6f, 0.06f, 0.6f),
            pressed ? new Color(0.6f, 1f, 0.4f) : new Color(0.25f, 0.25f, 0.28f));
    }

    void BuildSpike(int x, int y)
    {
        Cube(dynRoot, new Vector3(x, 0.03f, y), new Vector3(0.92f, 0.06f, 0.92f), new Color(0.35f, 0.07f, 0.07f));
        Color metal = new Color(0.82f, 0.82f, 0.88f);
        foreach (float ox in new[] { -0.22f, 0.22f })
            foreach (float oz in new[] { -0.22f, 0.22f })
                Cube(dynRoot, new Vector3(x + ox, 0.2f, y + oz), new Vector3(0.12f, 0.4f, 0.12f), metal);
    }

    void BuildDoor(int x, int y, bool open)
    {
        Color wood = new Color(0.36f, 0.22f, 0.10f);
        if (!open)
        {
            Cube(dynRoot, new Vector3(x, 0.75f, y), new Vector3(1f, 1.5f, 1f), wood);
            Cube(dynRoot, new Vector3(x, 0.6f, y), new Vector3(0.8f, 1.1f, 1.02f), new Color(0.5f, 0.32f, 0.15f));
        }
        else
        {
            Cube(dynRoot, new Vector3(x, 0.02f, y), new Vector3(0.9f, 0.04f, 0.9f), new Color(1f, 0.95f, 0.6f));
            Cube(dynRoot, new Vector3(x - 0.45f, 0.75f, y), new Vector3(0.15f, 1.5f, 1f), wood);
            Cube(dynRoot, new Vector3(x + 0.45f, 0.75f, y), new Vector3(0.15f, 1.5f, 1f), wood);
            Cube(dynRoot, new Vector3(x, 1.4f, y), new Vector3(1f, 0.2f, 1f), wood);
        }

        var go = new GameObject("GoalSign");
        go.transform.SetParent(dynRoot, false);
        go.transform.position = new Vector3(x, 1.95f, y);
        var tm = go.AddComponent<TextMesh>();
        if (signFont != null)
        {
            tm.font = signFont;
            go.GetComponent<MeshRenderer>().sharedMaterial = signFont.material;
        }
        tm.text = "GOAL";
        tm.fontSize = 64;
        tm.characterSize = 0.1f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.color = open ? new Color(0.5f, 1f, 0.5f) : Color.white;
        billboards.Add(go.transform);
    }

    void BuildPlayer()
    {
        if (player != null) Kill(player.gameObject);
        player = new GameObject("Player").transform;
        player.SetParent(transform, false);

        Vector3 p = Cell(state.player);
        player.position = p;
        playerTarget = p;
        playerRot = Quaternion.identity;
        player.rotation = playerRot;

        Color shirt = new Color(0.10f, 0.72f, 0.76f), skin = new Color(0.78f, 0.56f, 0.42f);
        Color hair = new Color(0.22f, 0.13f, 0.08f), pants = new Color(0.33f, 0.22f, 0.40f);

        Cube(player, new Vector3(0f, 0.62f, 0f), new Vector3(0.42f, 0.5f, 0.24f), shirt);   // body
        Cube(player, new Vector3(0f, 1.05f, 0f), new Vector3(0.36f, 0.36f, 0.36f), skin);   // head
        Cube(player, new Vector3(0f, 1.17f, -0.01f), new Vector3(0.38f, 0.14f, 0.38f), hair); // hair
        Cube(player, new Vector3(-0.1f, 0.18f, 0f), new Vector3(0.18f, 0.36f, 0.2f), pants);  // legs
        Cube(player, new Vector3(0.1f, 0.18f, 0f), new Vector3(0.18f, 0.36f, 0.2f), pants);
        Cube(player, new Vector3(-0.29f, 0.62f, 0.1f), new Vector3(0.14f, 0.42f, 0.14f), skin); // arms (samne)
        Cube(player, new Vector3(0.29f, 0.62f, 0.1f), new Vector3(0.14f, 0.42f, 0.14f), skin);
    }

    // ------------------------------------------------------------ HUD (OnGUI, Canvas lagbe na)

    void Shadow(Rect r, string s, Color c)
    {
        labelStyle.normal.textColor = Color.black;
        GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), s, labelStyle);
        labelStyle.normal.textColor = c;
        GUI.Label(r, s, labelStyle);
    }

    void DrawHearts(float x, float y, int px)
    {
        for (int i = 0; i < StartHearts; i++)
        {
            GUI.color = i < state.hearts ? new Color(0.9f, 0.1f, 0.12f) : new Color(0.2f, 0.2f, 0.2f);
            for (int r = 0; r < HeartShape.Length; r++)
                for (int c = 0; c < HeartShape[r].Length; c++)
                    if (HeartShape[r][c] == 'X')
                        GUI.DrawTexture(new Rect(x + i * 9 * px + c * px, y + r * px, px, px), Texture2D.whiteTexture);
        }
        GUI.color = Color.white;
    }

    void OnGUI()
    {
        if (state == null) return;
        if (labelStyle == null) labelStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, wordWrap = false };

        int fs = Mathf.Max(14, Mathf.RoundToInt(Screen.height * 0.035f));
        labelStyle.fontSize = fs;
        float pad = 20f, w = Screen.width, h = Screen.height, lh = fs * 1.5f;
        LevelInfo info = LevelData.Levels[levelIndex];

        labelStyle.alignment = TextAnchor.UpperLeft;
        Shadow(new Rect(pad, 8, w * 0.5f, lh), "LEVEL " + (levelIndex + 1).ToString("00") + " - " + info.name, Color.white);
        DrawHearts(pad, 8 + lh + 4, Mathf.Max(3, Mathf.RoundToInt(fs * 0.22f)));

        labelStyle.alignment = TextAnchor.UpperCenter;
        Shadow(new Rect(0, 8, w, lh), "MOVES: " + state.moves.ToString("00"), Color.white);

        labelStyle.alignment = TextAnchor.UpperRight;
        Shadow(new Rect(w * 0.4f, 8, w * 0.6f - pad, lh), "OBJECTIVE: " + info.objective, Color.white);
        Shadow(new Rect(w * 0.4f, 8 + lh, w * 0.6f - pad, lh), "KEYS: " + state.keyCount, new Color(1f, 0.85f, 0.2f));

        labelStyle.alignment = TextAnchor.LowerLeft;
        labelStyle.fontSize = Mathf.RoundToInt(fs * 0.7f);
        Shadow(new Rect(pad, h - lh - 10, w, lh),
            "[WASD/ARROWS] MOVE   [Z] UNDO   [R] RESTART   [C] VIEW: " + rig.mode.ToString().ToUpper() + "   [N/P] SKIP LEVEL",
            new Color(0.9f, 0.9f, 0.9f));
        labelStyle.fontSize = fs;

        string msg = null;
        if (state.won) msg = "LEVEL COMPLETE!  MOVES: " + state.moves + "\nPRESS SPACE FOR NEXT LEVEL";
        else if (state.hearts <= 0) msg = "OUCH! OUT OF HEARTS\nPRESS R TO RESTART OR Z TO UNDO";

        if (msg != null)
        {
            var box = new Rect(0, h * 0.4f, w, h * 0.2f);
            GUI.color = new Color(0f, 0f, 0f, 0.6f);
            GUI.DrawTexture(box, Texture2D.whiteTexture);
            GUI.color = Color.white;
            labelStyle.alignment = TextAnchor.MiddleCenter;
            Shadow(box, msg, new Color(1f, 0.9f, 0.3f));
        }
    }
}
