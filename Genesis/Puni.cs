using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace Genesis;

// Warm greys with an orange accent.
public static class Puni
{
    public static readonly Accent Accent = new(
        Rgb(0xFD, 0x96, 0x42), Rgb(0xFF, 0xAE, 0x66), Rgb(0xA8, 0x61, 0x2B), Rgb(0xED, 0xEA, 0xE8));

    public static readonly Vector4 Warning = Rgb(0xF5, 0xD0, 0x42);

    public static readonly Vector4 AccentSoft = Accent.Main with { W = 0.16f };
    public static readonly Vector4 AccentFrom = Rgb(0xFF, 0x95, 0x43);
    public static readonly Vector4 AccentTo = Rgb(0xFF, 0x51, 0x6E);

    public static readonly Vector4 Text = Rgb(0xED, 0xEA, 0xE8);
    public static readonly Vector4 Muted = Rgb(0xA8, 0xA0, 0x9B);
    public static readonly Vector4 Faint = Rgb(0x75, 0x6C, 0x67);

    public static readonly Vector4 Dark = Rgb(0x0F, 0x0D, 0x0C);
    public static readonly Vector4 Window = Rgb(0x14, 0x12, 0x11);
    public static readonly Vector4 Panel = Rgb(0x22, 0x1F, 0x1E);
    public static readonly Vector4 PanelHover = Rgb(0x2A, 0x26, 0x25);
    public static readonly Vector4 PanelActive = Rgb(0x32, 0x2D, 0x2B);
    public static readonly Vector4 Edge = Rgb(0x3A, 0x31, 0x2E);
    public static readonly Vector4 EdgeStrong = Rgb(0x4A, 0x40, 0x3C);
    public static readonly Vector4 Control = Rgb(0x35, 0x30, 0x2D);
    public static readonly Vector4 ControlHover = Rgb(0x3F, 0x39, 0x36);
    public static readonly Vector4 ControlActive = Rgb(0x4A, 0x43, 0x40);

    public static readonly Look Look = new(
        new(Accent, Dark, Text, Muted, Panel, Edge, Control, ControlHover, ControlActive, Dark),
        [
            (ImGuiCol.Text, Text),
            (ImGuiCol.TextDisabled, Faint),
            (ImGuiCol.WindowBg, Window with { W = 0.96f }),
            (ImGuiCol.ChildBg, Vector4.Zero),
            (ImGuiCol.PopupBg, Panel),
            (ImGuiCol.Border, EdgeStrong),
            (ImGuiCol.BorderShadow, Vector4.Zero),
            (ImGuiCol.FrameBg, Control),
            (ImGuiCol.FrameBgHovered, ControlHover),
            (ImGuiCol.FrameBgActive, ControlActive),
            (ImGuiCol.TitleBg, Dark),
            (ImGuiCol.TitleBgActive, Dark),
            (ImGuiCol.TitleBgCollapsed, Dark),
            (ImGuiCol.MenuBarBg, Panel),
            (ImGuiCol.ScrollbarBg, Vector4.Zero),
            (ImGuiCol.ScrollbarGrab, EdgeStrong),
            (ImGuiCol.ScrollbarGrabHovered, Faint),
            (ImGuiCol.ScrollbarGrabActive, Muted),
            (ImGuiCol.CheckMark, Accent.Main),
            (ImGuiCol.SliderGrab, Accent.Main),
            (ImGuiCol.SliderGrabActive, Accent.Bright),
            (ImGuiCol.Button, Control),
            (ImGuiCol.ButtonHovered, ControlHover),
            (ImGuiCol.ButtonActive, ControlActive),
            (ImGuiCol.Header, AccentSoft),
            (ImGuiCol.HeaderHovered, PanelHover),
            (ImGuiCol.HeaderActive, PanelActive),
            (ImGuiCol.Tab, Vector4.Zero),
            (ImGuiCol.TabHovered, PanelHover),
            (ImGuiCol.TabActive, AccentSoft),
            (ImGuiCol.TabUnfocused, Vector4.Zero),
            (ImGuiCol.TabUnfocusedActive, AccentSoft),
            (ImGuiCol.Separator, Edge),
            (ImGuiCol.SeparatorHovered, EdgeStrong),
            (ImGuiCol.SeparatorActive, Accent.Main),
            (ImGuiCol.ResizeGrip, EdgeStrong),
            (ImGuiCol.ResizeGripHovered, Faint),
            (ImGuiCol.ResizeGripActive, Accent.Main),
            (ImGuiCol.PlotLines, Accent.Main),
            (ImGuiCol.PlotLinesHovered, Accent.Bright),
            (ImGuiCol.PlotHistogram, Accent.Dark),
            (ImGuiCol.PlotHistogramHovered, Accent.Main),
            (ImGuiCol.TableHeaderBg, Panel),
            (ImGuiCol.TableBorderStrong, EdgeStrong),
            (ImGuiCol.TableBorderLight, Edge),
            (ImGuiCol.TableRowBg, Vector4.Zero),
            (ImGuiCol.TableRowBgAlt, Panel with { W = 0.45f }),
            (ImGuiCol.TextSelectedBg, Accent.Main with { W = 0.35f }),
            (ImGuiCol.DragDropTarget, Accent.Bright),
            (ImGuiCol.ModalWindowDimBg, Dark with { W = 0.60f }),
        ]);

    private static Vector4 Rgb(byte r, byte g, byte b) => new(r / 255f, g / 255f, b / 255f, 1f);
}
