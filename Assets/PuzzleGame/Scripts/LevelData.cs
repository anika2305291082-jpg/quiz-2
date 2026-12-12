// ---------------------------------------------------------------
//  LEVEL DATA  (notun level add korte ekhane notun LevelInfo jog koro)
//
//  Map legend:
//   #  Wall (kath-er dewal)        .  Khali floor
//   P  Player start                G  Goal door (shob plate dhaka hole khole)
//   S  Stone block (thela jay)     C  Crate (thela jay)
//   O  Stone plate (copper)        o  Crate plate (sobuj)
//   F  Fence (atke dey)            X  Spike (porle 1 heart jay; crate/stone dile bhore jay)
//   I  Ice (pichhle jay)           k  Key (tule nao)
//   L  Locked door (key lage)
//
//  Text-er prothom line = map-er upor-er dik.
// ---------------------------------------------------------------

public class LevelInfo
{
    public string name;
    public string objective;
    public string[] rows;

    public LevelInfo(string name, string objective, string[] rows)
    {
        this.name = name;
        this.objective = objective;
        this.rows = rows;
    }
}

public static class LevelData
{
    public static readonly LevelInfo[] Levels =
    {
        new LevelInfo("THE FIRST STEPS", "PUSH STONE TO SWITCH", new[]
        {
            "#####G###",
            "#.......#",
            "#.......#",
            "#..S....#",
            "#.P.....#",
            "#.....O.#",
            "#########"
        }),

        new LevelInfo("SLIPPERY FLOOR", "PUSH STONE TO SWITCH - WATCH THE ICE", new[]
        {
            "####G#####",
            "#........#",
            "#.IIII.O.#",
            "#.I....I.#",
            "#.I.S..I.#",
            "#P.......#",
            "##########"
        }),

        new LevelInfo("LOCKED AWAY", "FIND THE KEY - UNLOCK THE WAY", new[]
        {
            "#####G####",
            "#...F....#",
            "#.k.F.O..#",
            "#...L..S.#",
            "#FFFF....#",
            "#.P......#",
            "##########"
        }),

        new LevelInfo("MIND THE SPIKES", "FILL THE SPIKES WITH A CRATE", new[]
        {
            "#####G####",
            "#........#",
            "#...O....#",
            "#XXXXXXX.#",
            "#........#",
            "#.P.C.S..#",
            "#........#",
            "##########"
        }),

        new LevelInfo("FROZEN LAKE", "ICE + SPIKES = THINK TWICE", new[]
        {
            "#####G####",
            "#........#",
            "#..XXO...#",
            "#IIIIIII.#",
            "#.S..C...#",
            "#P.......#",
            "#........#",
            "##########"
        }),

        new LevelInfo("TWO KINDS OF PRESSURE", "STONE ON COPPER - CRATE ON GREEN", new[]
        {
            "#####G####",
            "#........#",
            "#.F..o...#",
            "#.F..F...#",
            "#.S..C.O.#",
            "#....F...#",
            "#.P......#",
            "##########"
        }),

        new LevelInfo("THE VAULT", "KEY, SPIKES AND TWO SWITCHES", new[]
        {
            "#####G####",
            "#........#",
            "#.O....o.#",
            "#FFLFF.XX#",
            "#........#",
            "#.k.S.C..#",
            "#P.......#",
            "##########"
        }),

        new LevelInfo("GRAND FINALE", "USE EVERYTHING YOU LEARNED", new[]
        {
            "#####G#####",
            "#....L....#",
            "#.O..F..o.#",
            "#....F....#",
            "#XXXXF..X.#",
            "#IIII.....#",
            "#.CS..C...#",
            "#P.......k#",
            "###########"
        })
    };
}
