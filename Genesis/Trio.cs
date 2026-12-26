using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;

namespace Genesis;

// The base look: two main colors and one accent, split about 60/30/10. Base is the window, Surface the cards on it.
// Text, borders and controls are mixed from those, so nothing else gets picked by hand. See STYLE.md.
public sealed record Trio(Vector4 Base, Vector4 Surface, Vector4 Accent)
{
    // The one palette for every plugin: kage means shadow, so two near-blacks and violet as the only light.
    public static readonly Trio Kage = new(Rgb(0x0A, 0x0A, 0x0C), Rgb(0x1B, 0x1B, 0x1F), Rgb(0x9E, 0x73, 0xDF));

    public Look Look => Make();

    // White with a hint of the accent.
    public Vector4 Ink => Blend(Vector4.One, Accent, 0.08f);

    // From 0 (all Surface) to 1 (all Ink), in steps that look even to the eye.
    public Vector4 Mix(float ink) => Blend(Surface, Ink, ink);

    // WCAG contrast: 4.5 or more for text, 3 or more for icons and controls.
    public static float Contrast(Vector4 a, Vector4 b)
    {
        var (first, second) = (Luminance(a), Luminance(b));
        return (Math.Max(first, second) + 0.05f) / (Math.Min(first, second) + 0.05f);
    }

    private Look Make()
    {
        var ink = Ink;
        var hover = Mix(0.05f);
        var edge = Mix(0.09f);
        var control = Mix(0.11f);
        var controlHover = Mix(0.17f);
        var controlActive = Mix(0.23f);
        var edgeStrong = Mix(0.28f);
        var faint = Mix(0.45f);
        var muted = Mix(0.69f);
        var bright = Blend(Accent, ink, 0.2f);
        var pressed = Blend(Accent, Base, 0.1f);
        var onAccent = Contrast(Base, Accent) >= Contrast(ink, Accent) ? Base : ink;
        return new(
            new(new(Accent, bright, pressed, ink), onAccent, ink, muted, Surface, edge, control, controlHover, controlActive, control),
            [
                (ImGuiCol.Text, ink),
                (ImGuiCol.TextDisabled, muted),
                (ImGuiCol.TextSelectedBg, Accent with { W = 0.35f }),
                (ImGuiCol.WindowBg, Base with { W = 0.98f }),
                (ImGuiCol.ChildBg, Vector4.Zero),
                (ImGuiCol.PopupBg, Surface),
                (ImGuiCol.Border, edge),
                (ImGuiCol.BorderShadow, Vector4.Zero),
                (ImGuiCol.FrameBg, control),
                (ImGuiCol.FrameBgHovered, controlHover),
                (ImGuiCol.FrameBgActive, controlActive),
                (ImGuiCol.TitleBg, Base),
                (ImGuiCol.TitleBgActive, Base),
                (ImGuiCol.TitleBgCollapsed, Base),
                (ImGuiCol.MenuBarBg, Base),
                (ImGuiCol.ScrollbarBg, Vector4.Zero),
                (ImGuiCol.ScrollbarGrab, edgeStrong),
                (ImGuiCol.ScrollbarGrabHovered, faint),
                (ImGuiCol.ScrollbarGrabActive, muted),
                (ImGuiCol.CheckMark, Accent),
                (ImGuiCol.SliderGrab, Accent),
                (ImGuiCol.SliderGrabActive, bright),
                (ImGuiCol.Button, control),
                (ImGuiCol.ButtonHovered, controlHover),
                (ImGuiCol.ButtonActive, controlActive),
                (ImGuiCol.Header, control),
                (ImGuiCol.HeaderHovered, hover),
                (ImGuiCol.HeaderActive, controlHover),
                (ImGuiCol.Tab, Vector4.Zero),
                (ImGuiCol.TabHovered, hover),
                (ImGuiCol.TabActive, Vector4.Zero),
                (ImGuiCol.TabUnfocused, Vector4.Zero),
                (ImGuiCol.TabUnfocusedActive, Vector4.Zero),
                (ImGuiCol.Separator, edge),
                (ImGuiCol.SeparatorHovered, edgeStrong),
                (ImGuiCol.SeparatorActive, Accent),
                (ImGuiCol.ResizeGrip, Vector4.Zero),
                (ImGuiCol.ResizeGripHovered, edgeStrong),
                (ImGuiCol.ResizeGripActive, Accent),
                (ImGuiCol.PlotLines, Accent),
                (ImGuiCol.PlotLinesHovered, bright),
                (ImGuiCol.PlotHistogram, Accent),
                (ImGuiCol.PlotHistogramHovered, bright),
                (ImGuiCol.TableHeaderBg, Surface),
                (ImGuiCol.TableBorderStrong, edgeStrong),
                (ImGuiCol.TableBorderLight, edge),
                (ImGuiCol.TableRowBg, Vector4.Zero),
                (ImGuiCol.TableRowBgAlt, Surface with { W = 0.5f }),
                (ImGuiCol.DragDropTarget, Accent),
                (ImGuiCol.NavHighlight, Accent),
                (ImGuiCol.ModalWindowDimBg, Base with { W = 0.65f }),
            ]);
    }

    // OKLab instead of RGB: https://bottosson.github.io/posts/oklab/
    private static Vector4 Blend(Vector4 from, Vector4 to, float amount) =>
        FromLab(Vector3.Lerp(ToLab(from), ToLab(to), amount));

    private static Vector3 ToLab(Vector4 color)
    {
        var (r, g, b) = (ToLinear(color.X), ToLinear(color.Y), ToLinear(color.Z));
        var l = MathF.Cbrt((0.4122214708f * r) + (0.5363325363f * g) + (0.0514459929f * b));
        var m = MathF.Cbrt((0.2119034982f * r) + (0.6806995451f * g) + (0.1073969566f * b));
        var s = MathF.Cbrt((0.0883024619f * r) + (0.2817188376f * g) + (0.6299787005f * b));
        return new(
            (0.2104542553f * l) + (0.7936177850f * m) - (0.0040720468f * s),
            (1.9779984951f * l) - (2.4285922050f * m) + (0.4505937099f * s),
            (0.0259040371f * l) + (0.7827717662f * m) - (0.8086757660f * s));
    }

    private static Vector4 FromLab(Vector3 lab)
    {
        var l = Cube(lab.X + (0.3963377774f * lab.Y) + (0.2158037573f * lab.Z));
        var m = Cube(lab.X - (0.1055613458f * lab.Y) - (0.0638541728f * lab.Z));
        var s = Cube(lab.X - (0.0894841775f * lab.Y) - (1.2914855480f * lab.Z));
        return new(
            FromLinear((4.0767416621f * l) - (3.3077115913f * m) + (0.2309699292f * s)),
            FromLinear((-1.2684380046f * l) + (2.6097574011f * m) - (0.3413193965f * s)),
            FromLinear((-0.0041960863f * l) - (0.7034186147f * m) + (1.7076147010f * s)),
            1f);
    }

    private static float Luminance(Vector4 color) =>
        (0.2126f * ToLinear(color.X)) + (0.7152f * ToLinear(color.Y)) + (0.0722f * ToLinear(color.Z));

    private static float Cube(float value) => value * value * value;

    private static float ToLinear(float value) => value <= 0.04045f ? value / 12.92f : MathF.Pow((value + 0.055f) / 1.055f, 2.4f);

    private static float FromLinear(float value)
    {
        value = Math.Clamp(value, 0f, 1f);
        return value <= 0.0031308f ? value * 12.92f : (1.055f * MathF.Pow(value, 1f / 2.4f)) - 0.055f;
    }

    private static Vector4 Rgb(byte r, byte g, byte b) => new(r / 255f, g / 255f, b / 255f, 1f);
}
