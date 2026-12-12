using UnityEngine;

public enum Tile { Floor, Wall, Fence, Goal, Lock, Spike, Ice, StonePlate, CratePlate }
public enum Block { None, Stone, Crate }

// Game-er shob rule ekhane. Unity-r sathe kono sombondho nei (shudhu Vector2Int),
// tai Clone() diye Undo kora khub shohoj.
public class GameState
{
    public int W, H;
    public Tile[,] tiles;
    public Block[,] blocks;
    public bool[,] keys;
    public Vector2Int player;
    public int keyCount, moves, hearts;
    public bool won;

    public static GameState Parse(string[] rows, int hearts)
    {
        var s = new GameState();
        s.H = rows.Length;
        s.W = rows[0].Length;
        s.tiles = new Tile[s.W, s.H];
        s.blocks = new Block[s.W, s.H];
        s.keys = new bool[s.W, s.H];
        s.hearts = hearts;

        for (int r = 0; r < s.H; r++)
        {
            int y = s.H - 1 - r; // text-er upor = grid-er upor
            for (int x = 0; x < s.W; x++)
            {
                Tile t = Tile.Floor;
                switch (rows[r][x])
                {
                    case '#': t = Tile.Wall; break;
                    case 'F': t = Tile.Fence; break;
                    case 'G': t = Tile.Goal; break;
                    case 'L': t = Tile.Lock; break;
                    case 'X': t = Tile.Spike; break;
                    case 'I': t = Tile.Ice; break;
                    case 'O': t = Tile.StonePlate; break;
                    case 'o': t = Tile.CratePlate; break;
                    case 'S': s.blocks[x, y] = Block.Stone; break;
                    case 'C': s.blocks[x, y] = Block.Crate; break;
                    case 'k': s.keys[x, y] = true; break;
                    case 'P': s.player = new Vector2Int(x, y); break;
                }
                s.tiles[x, y] = t;
            }
        }
        return s;
    }

    public GameState Clone()
    {
        var c = (GameState)MemberwiseClone();
        c.tiles = (Tile[,])tiles.Clone();
        c.blocks = (Block[,])blocks.Clone();
        c.keys = (bool[,])keys.Clone();
        return c;
    }

    public bool In(int x, int y) { return x >= 0 && y >= 0 && x < W && y < H; }
    public bool In(Vector2Int p) { return In(p.x, p.y); }

    // Shob plate-e thik block thakle door khule jay
    public bool GoalOpen()
    {
        for (int x = 0; x < W; x++)
            for (int y = 0; y < H; y++)
            {
                if (tiles[x, y] == Tile.StonePlate && blocks[x, y] != Block.Stone) return false;
                if (tiles[x, y] == Tile.CratePlate && blocks[x, y] != Block.Crate) return false;
            }
        return true;
    }

    // true dey jodi move hoy. Na hole state kono bhabei bodlay na.
    public bool TryMove(Vector2Int dir)
    {
        if (won || hearts <= 0) return false;

        Vector2Int next = player + dir;
        if (!In(next)) return false;

        Tile t = tiles[next.x, next.y];
        if (t == Tile.Wall || t == Tile.Fence) return false;
        if (t == Tile.Goal && !GoalOpen()) return false;
        if (t == Tile.Lock && keyCount == 0) return false;

        if (blocks[next.x, next.y] != Block.None && !TryPush(next, dir)) return false;

        if (t == Tile.Lock)
        {
            keyCount--;
            tiles[next.x, next.y] = Tile.Floor;
        }

        Step(next);

        // Ice-e pichhle jabe jotokkhon na kichu te dhakka lage
        while (!won && hearts > 0 && tiles[player.x, player.y] == Tile.Ice)
        {
            Vector2Int n = player + dir;
            if (!In(n)) break;
            Tile nt = tiles[n.x, n.y];
            if (nt == Tile.Wall || nt == Tile.Fence || nt == Tile.Lock) break;
            if (nt == Tile.Goal && !GoalOpen()) break;
            if (blocks[n.x, n.y] != Block.None) break;
            Step(n);
        }

        moves++;
        return true;
    }

    bool TryPush(Vector2Int pos, Vector2Int dir)
    {
        Vector2Int b = pos + dir;
        if (!In(b)) return false;

        Tile bt = tiles[b.x, b.y];
        if (bt == Tile.Wall || bt == Tile.Fence || bt == Tile.Goal || bt == Tile.Lock) return false;
        if (blocks[b.x, b.y] != Block.None || keys[b.x, b.y]) return false;

        Block type = blocks[pos.x, pos.y];
        blocks[pos.x, pos.y] = Block.None;

        if (bt == Tile.Spike) tiles[b.x, b.y] = Tile.Floor; // block spike bhore dey, nijeo haray
        else blocks[b.x, b.y] = type;
        return true;
    }

    void Step(Vector2Int p)
    {
        player = p;
        if (keys[p.x, p.y]) { keys[p.x, p.y] = false; keyCount++; }
        if (tiles[p.x, p.y] == Tile.Spike) hearts--;
        if (tiles[p.x, p.y] == Tile.Goal && GoalOpen()) won = true;
    }
}
