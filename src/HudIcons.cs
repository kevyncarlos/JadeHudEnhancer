using UnityEngine;

namespace JadeHudEnhancer;

public static class HudIcons
{
    private static readonly string[] BagPattern =
    {
        "......XXXX......",
        ".....X....X.....",
        "....X......X....",
        "...XXXXXXXXXX...",
        "..X..........X..",
        "..X...XXXX...X..",
        "..X...X..X...X..",
        "..X...XXXX...X..",
        "..X..........X..",
        "..X..........X..",
        "..X..........X..",
        "..X..........X..",
        "..X..........X..",
        "...XXXXXXXXXX...",
        "................",
        "................"
    };

    private static readonly string[] SkillPattern =
    {
        "...........XXXX.",
        "..........XXXXX.",
        ".........XXXXX..",
        "........XXXXX...",
        ".......XXXXX....",
        "......XXXXX.....",
        ".....XXXXX......",
        "....XXXXX.......",
        "..XXXXXXX.......",
        "...XXXXX........",
        "..XXXX..........",
        ".XXXX.X.........",
        ".XXX...X........",
        ".XX.............",
        "................",
        "................"
    };

    private static readonly string[] StatsPattern =
    {
        "......XXXX......",
        ".....X....X.....",
        ".....X....X.....",
        "......XXXX......",
        "................",
        "....XXXXXXXX....",
        "...X........X...",
        "..X..........X..",
        "..X..........X..",
        "..X..........X..",
        "..X..........X..",
        "..X..........X..",
        "..XXXXXXXXXXXX..",
        "................",
        "................",
        "................"
    };

    private static readonly string[] MapPattern =
    {
        "................",
        "..XXXX....XXXX..",
        ".X....XXXX....X.",
        ".X....X..X....X.",
        ".X....X..X....X.",
        ".X....X..X....X.",
        ".X....X..X....X.",
        ".X....X..X....X.",
        ".X....X..X....X.",
        ".X....X..X....X.",
        ".X....X..X....X.",
        ".X....X..X....X.",
        ".XXXXX....XXXXX.",
        "................",
        "................",
        "................"
    };

    private static readonly string[] FriendsPattern =
    {
        "................",
        "...XXX....XXX...",
        "..X...X..X...X..",
        "...XXX....XXX...",
        "................",
        "..XXXXX..XXXXX..",
        ".X.....XX.....X.",
        ".X.....XX.....X.",
        ".X.....XX.....X.",
        ".X.....XX.....X.",
        ".X.....XX.....X.",
        ".XXXXXXXXXXXXXX.",
        "................",
        "................",
        "................",
        "................"
    };

    public static Sprite GetIcon(string key) => key switch
    {
        "B" => BuildSprite(BagPattern),
        "K" => BuildSprite(SkillPattern),
        "C" => BuildSprite(StatsPattern),
        "M" => BuildSprite(MapPattern),
        "O" => BuildSprite(FriendsPattern),
        _ => null
    };

    private static Sprite BuildSprite(string[] rows)
    {
        int h = rows.Length;
        int w = rows[0].Length;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.hideFlags = HideFlags.HideAndDontSave;

        var clear = new Color(0f, 0f, 0f, 0f);
        var fg = new Color(0.92f, 0.84f, 0.58f, 1f);

        for (int y = 0; y < h; y++)
        {
            var row = rows[h - 1 - y];
            for (int x = 0; x < w; x++)
            {
                tex.SetPixel(x, y, row[x] == 'X' ? fg : clear);
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f));
    }
}
