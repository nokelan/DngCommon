namespace DngCommon;

/// <summary>
/// 전역 디자인 토큰 — 모든 DngCommon 컨트롤이 이 값을 참조.
/// 런타임에 프로퍼티를 바꾸면 다음 Invalidate() 시 즉시 반영됩니다.
/// </summary>
public static class DngTheme
{
    // ── Accent ──────────────────────────────────────────────────────────
    public static Color Accent        { get; set; } = Color.FromArgb(67,  97,  238);
    public static Color AccentHover   { get; set; } = Color.FromArgb(55,  84,  222);
    public static Color AccentPressed { get; set; } = Color.FromArgb(42,  68,  200);
    public static Color AccentLight   { get; set; } = Color.FromArgb(235, 239, 255);

    // ── Surface ──────────────────────────────────────────────────────────
    public static Color Surface       { get; set; } = Color.White;
    public static Color SurfaceAlt    { get; set; } = Color.FromArgb(250, 251, 254);
    public static Color Border        { get; set; } = Color.FromArgb(200, 205, 220);
    public static Color DividerColor  { get; set; } = Color.FromArgb(224, 225, 232);

    // ── Text ──────────────────────────────────────────────────────────────
    public static Color TextPrimary   { get; set; } = Color.FromArgb(30,  41,  59);
    public static Color TextSecondary { get; set; } = Color.FromArgb(100, 116, 139);
    public static Color TextDisabled  { get; set; } = Color.FromArgb(180, 188, 204);

    // ── Grid ──────────────────────────────────────────────────────────────
    public static Color GridHeaderBack   { get; set; } = Color.FromArgb(242, 243, 246);
    public static Color GridHeaderFore   { get; set; } = Color.FromArgb(40,  50,  72);
    public static Color GridHeaderBorder { get; set; } = Color.FromArgb(190, 196, 214);
    public static Color GridHeaderHover  { get; set; } = Color.FromArgb(230, 233, 244);
    public static Color GridLine         { get; set; } = Color.FromArgb(224, 225, 232);
    public static Color GridRowAlt       { get; set; } = Color.FromArgb(250, 251, 254);
    public static Color GridSelectBack   { get; set; } = Color.FromArgb(220, 231, 255);
    public static Color GridSelectFore   { get; set; } = Color.FromArgb(20,  40,  80);
    public static Color GridRowHeader    { get; set; } = Color.FromArgb(245, 246, 250);

    // ── SideNav ───────────────────────────────────────────────────────────
    public static Color NavBack      { get; set; } = Color.FromArgb(30,  41,  59);
    public static Color NavHeader    { get; set; } = Color.FromArgb(22,  30,  46);
    public static Color NavSeparator { get; set; } = Color.FromArgb(50,  65,  90);
    public static Color NavText      { get; set; } = Color.FromArgb(148, 163, 184);

    // ── Button palettes (Face, Hover, Pressed, Border, Text) ─────────────
    public static (Color Face, Color Hover, Color Pressed, Color Border, Color Text) BtnPrimary
        { get; set; } = (Color.FromArgb(67, 97, 238), Color.FromArgb(55, 84, 222), Color.FromArgb(42, 68, 200),
                         Color.FromArgb(55, 84, 222), Color.White);

    public static (Color Face, Color Hover, Color Pressed, Color Border, Color Text) BtnSuccess
        { get; set; } = (Color.FromArgb(22, 163, 74), Color.FromArgb(15, 145, 62), Color.FromArgb(10, 122, 50),
                         Color.FromArgb(15, 145, 62), Color.White);

    public static (Color Face, Color Hover, Color Pressed, Color Border, Color Text) BtnDanger
        { get; set; } = (Color.FromArgb(220, 38, 38), Color.FromArgb(200, 25, 25), Color.FromArgb(175, 15, 15),
                         Color.FromArgb(200, 25, 25), Color.White);

    public static (Color Face, Color Hover, Color Pressed, Color Border, Color Text) BtnWarning
        { get; set; } = (Color.FromArgb(245, 158, 11), Color.FromArgb(225, 140, 0), Color.FromArgb(200, 120, 0),
                         Color.FromArgb(225, 140, 0), Color.White);

    public static (Color Face, Color Hover, Color Pressed, Color Border, Color Text) BtnGhost
        { get; set; } = (Color.White, Color.FromArgb(240, 243, 252), Color.FromArgb(226, 231, 248),
                         Color.FromArgb(190, 198, 225), Color.FromArgb(67, 97, 238));

    public static (Color Face, Color Hover, Color Pressed, Color Border, Color Text) BtnDark
        { get; set; } = (Color.FromArgb(44, 55, 74), Color.FromArgb(56, 70, 96), Color.FromArgb(30, 40, 58),
                         Color.FromArgb(30, 40, 58), Color.White);

    public static (Color Face, Color Hover, Color Pressed, Color Border, Color Text) BtnSecondary
        { get; set; } = (Color.FromArgb(248, 249, 252), Color.FromArgb(234, 237, 248), Color.FromArgb(218, 223, 242),
                         Color.FromArgb(200, 205, 225), Color.FromArgb(55, 65, 90));
}
