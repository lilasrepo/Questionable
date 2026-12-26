using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;

namespace Genesis;

// Settings rows come from Ocelot, the easing from WrathCombo. See THIRD-PARTY.md.
public static class Widgets
{
    private static readonly Dictionary<uint, float> Eased = [];
    private static readonly Dictionary<uint, float> RowHeights = [];
    private static float Inset { get; set; }

    private static float Scale => ImGuiHelpers.GlobalScale;

    private static Vector2 SwitchSize => new Vector2(34f, 20f) * Scale;

    private static float Rounding => 2f * Scale;

    public static float Available => ImGui.GetContentRegionAvail().X - Inset;

    public static float CardPadding => 12f * Scale;

    public static float CardGap => 8f * Scale;

    // Cards can't be nested: ImGui allows only one split of a window's draw list at a time.
    public static CardScope Card(string? title = null, bool highlighted = false) => new(title, highlighted);

    // Cards next to each other, each as tall as the tallest one was in the last frame.
    public static void CardRow(string id, params (float Width, bool Highlighted, Action Draw)[] cards)
    {
        var key = ImGui.GetID(id);
        var minHeight = RowHeights.GetValueOrDefault(key);
        var start = ImGui.GetCursorPos();
        var left = start.X;
        var bottom = start.Y;
        var tallest = 0f;
        for (var index = 0; index < cards.Length; index++)
        {
            var (width, highlighted, draw) = cards[index];
            using var cardId = ImRaii.PushId($"{id}{index}");
            ImGui.SetCursorPos(new Vector2(left, start.Y));
            var card = new CardScope(null, highlighted, width, minHeight);
            using (card)
            {
                draw();
            }

            tallest = Math.Max(tallest, card.Height);
            bottom = Math.Max(bottom, ImGui.GetCursorPosY());
            left += width + CardGap;
        }

        RowHeights[key] = tallest;
        ImGui.SetCursorPos(start with { Y = bottom - ImGui.GetStyle().ItemSpacing.Y });
        ImGui.Dummy(Vector2.Zero);
    }

    public static void SettingRow(string label, Vector2 controlSize, Action control, string? help = null) =>
        SettingRow(label, controlSize, _ =>
        {
            control();
            return false;
        }, help);

    // A one-column table stops full-width controls (tables, separators, -1 widths) at the card's right edge.
    public static void Fit(string id, Action content)
    {
        var outer = Inset;
        var padding = ImRaii.PushStyle(ImGuiStyleVar.CellPadding, Vector2.Zero);
        using var table = ImRaii.Table(id, 1, ImGuiTableFlags.NoSavedSettings, new Vector2(Available, 0f));
        padding.Dispose();
        if (!table)
        {
            return;
        }

        ImGui.TableNextColumn();
        Inset = 0f;
        ImGui.PushTextWrapPos(-1f);
        try
        {
            content();
        }
        finally
        {
            ImGui.PopTextWrapPos();
            Inset = outer;
        }
    }

    public static bool Switch(string id, ref bool value)
    {
        using var pushed = ImRaii.PushId(id);
        var clicked = Toggle(SwitchSize, value);
        value ^= clicked;
        return clicked;
    }

    public static bool SwitchRow(string label, ref bool value, string? help = null, string? warning = null, string? disabledHelp = null)
    {
        var on = value;
        var changed = SettingRow(label, SwitchSize, labelClicked => Toggle(SwitchSize, on) || labelClicked, help, warning, disabledHelp);
        value ^= changed;
        return changed;
    }

    // A tick box with its label. For an option inside something; use SwitchRow for a setting on its own.
    public static bool Check(string label, ref bool value, string? help = null) => TickBox(label, ref value, help, -1f);

    // The same on its own line, where a long label wraps.
    public static bool CheckRow(string label, ref bool value, string? help = null, string? warning = null, string? disabledHelp = null)
    {
        var indent = 26f * Scale;
        var helpWidth = help is null ? 0f : ImGui.GetFontSize() + ImGui.GetStyle().ItemInnerSpacing.X;
        var clicked = TickBox(label, ref value, help, Math.Max(60f * Scale, Available - helpWidth - indent), disabledHelp);
        if (warning is not null)
        {
            var left = ImGui.GetCursorPosX();
            ImGui.PushTextWrapPos(left + Available);
            ImGui.SetCursorPos(new Vector2(left + indent, ImGui.GetCursorPosY() - ImGui.GetStyle().ItemSpacing.Y));
            ImGui.TextColored(Theme.Colors.Muted, warning);
            ImGui.PopTextWrapPos();
        }

        return clicked;
    }

    // One of a few choices, of which only one can be on. True when clicked.
    public static bool Radio(string label, bool selected, string? help = null) => TickBox(label, ref selected, help, -1f, round: true);

    private static bool TickBox(string label, ref bool value, string? help, float wrapWidth, string? disabledHelp = null, bool round = false)
    {
        using var id = ImRaii.PushId(label);
        var box = 18f * Scale;
        var gap = 8f * Scale;
        var textSize = ImGui.CalcTextSize(label, false, wrapWidth);
        var textTop = Math.Max(0f, ((24f * Scale) - ImGui.GetTextLineHeight()) / 2f);
        var height = textSize.Y + (textTop * 2f);
        var pos = ImGui.GetCursorScreenPos();
        var clicked = ImGui.InvisibleButton("##check", new Vector2(box + gap + textSize.X, height));
        var hovered = ImGui.IsItemHovered();
        value ^= clicked;

        var colors = Theme.Colors;
        var drawList = ImGui.GetWindowDrawList();
        var min = pos + new Vector2(0f, textTop + ((ImGui.GetTextLineHeight() - box) / 2f));
        var max = min + new Vector2(box);
        var rounding = Rounding;
        if (round)
        {
            var center = min + new Vector2(box / 2f);
            var ring = value ? colors.Accent.Main : colors.Muted;
            drawList.AddCircle(center, (box / 2f) - (0.5f * Scale), ToU32(hovered ? colors.Text : ring));
            if (value)
            {
                drawList.AddCircleFilled(center, box * 0.28f, ToU32(colors.Accent.Main));
            }
        }
        else if (value)
        {
            drawList.AddRectFilled(min, max, ToU32(hovered ? colors.Accent.Bright : colors.Accent.Main), rounding);
            DrawTick(drawList, min, box, colors.OnAccent);
        }
        else
        {
            drawList.AddRect(min, max, ToU32(hovered ? colors.Text : colors.Muted), rounding);
        }

        drawList.AddText(ImGui.GetFont(), ImGui.GetFontSize(), pos + new Vector2(box + gap, textTop), ToU32(colors.Text), label, Math.Max(0f, wrapWidth));
        HelpMarker(help, disabledHelp, textTop);
        return clicked;
    }

    private static void DrawTick(ImDrawListPtr drawList, Vector2 min, float size, Vector4 color)
    {
        var bend = min + new Vector2(size * 0.42f, size * 0.72f);
        drawList.AddLine(min + new Vector2(size * 0.22f, size * 0.52f), bend, ToU32(color), 2f * Scale);
        drawList.AddLine(bend, min + new Vector2(size * 0.78f, size * 0.28f), ToU32(color), 2f * Scale);
    }

    // One row per thing, one column per stage, each cell a Block. drawRow gets the row and its height,
    // starts in the first column and calls ImGui.TableNextColumn before each cell. A second line in a column name is muted.
    public static void BlockGrid(string id, float firstWidth, IReadOnlyList<string> columns, int rows, Action<int, float> drawRow, float lastWidth = 0f, int selectedColumn = -1, float minColumnWidth = 0f)
    {
        var padding = ImGui.GetStyle().CellPadding with { Y = 2f * Scale };
        using var cellPadding = ImRaii.PushStyle(ImGuiStyleVar.CellPadding, padding);
        var rowHeight = ImGui.GetTextLineHeight() + (4f * Scale);
        var headerHeight = rowHeight;
        var widest = 0f;
        var widths = new float[columns.Count];
        for (var i = 0; i < widths.Length; i++)
        {
            var size = ImGui.CalcTextSize(columns[i]);
            widths[i] = Math.Max(size.X, Math.Max(minColumnWidth, ImGui.GetFontSize() * 3f));
            widest = Math.Max(widest, widths[i]);
            headerHeight = Math.Max(headerHeight, size.Y);
        }

        var available = ImGui.GetContentRegionAvail();
        var count = columns.Count + (lastWidth > 0f ? 2 : 1);
        var room = Available - firstWidth - lastWidth - (padding.X * 2f * count);
        if (widest * widths.Length <= room)
        {
            Array.Fill(widths, widest);
        }

        var fits = widths.Sum() <= room;
        var height = headerHeight + (rows * rowHeight) + ((rows + 1) * padding.Y * 2f) + (fits ? 0f : ImGui.GetStyle().ScrollbarSize);
        // ImGui asserts while a table with a fraction in its height scrolls out of view.
        var limit = MathF.Floor(available.Y * 0.55f);
        var scrolls = !fits || height > limit;
        var flags = ImGuiTableFlags.NoSavedSettings
            | (fits ? ImGuiTableFlags.None : ImGuiTableFlags.ScrollX | ImGuiTableFlags.SizingFixedFit)
            | (scrolls ? ImGuiTableFlags.ScrollY : ImGuiTableFlags.None);
        using var table = ImRaii.Table($"{id}{fits}{scrolls}", count, flags, new Vector2(Available, scrolls ? Math.Min(MathF.Floor(height), limit) : 0f));
        if (!table)
        {
            return;
        }

        if (scrolls)
        {
            ImGui.TableSetupScrollFreeze(1, 1);
        }

        ImGui.TableSetupColumn("##first", ImGuiTableColumnFlags.WidthFixed, firstWidth);
        for (var i = 0; i < widths.Length; i++)
        {
            ImGui.TableSetupColumn(columns[i], fits ? ImGuiTableColumnFlags.WidthStretch : ImGuiTableColumnFlags.WidthFixed, widths[i]);
        }

        if (lastWidth > 0f)
        {
            ImGui.TableSetupColumn("##last", ImGuiTableColumnFlags.WidthFixed, lastWidth);
        }

        ImGui.TableNextRow();
        ImGui.TableNextColumn();
        for (var i = 0; i < columns.Count; i++)
        {
            var column = columns[i];
            ImGui.TableNextColumn();
            var lines = column.Split('\n');
            var center = ImGui.GetCursorScreenPos() + new Vector2(ImGui.GetContentRegionAvail().X / 2f, 0f);
            for (var line = 0; line < lines.Length; line++)
            {
                var pos = center + new Vector2(ImGui.CalcTextSize(lines[line]).X / -2f, line * ImGui.GetTextLineHeight());
                var color = i == selectedColumn && line == 0 ? Theme.Colors.Accent.Main : Theme.Colors.Muted;
                ImGui.GetWindowDrawList().AddText(pos, ToU32(color), lines[line]);
            }

            ImGui.Dummy(new Vector2(1f, ImGui.GetTextLineHeight() * lines.Length));
        }

        for (var row = 0; row < rows; row++)
        {
            ImGui.TableNextRow();
            ImGui.TableNextColumn();
            using var rowId = ImRaii.PushId(row);
            drawRow(row, rowHeight);
        }
    }

    // A clickable cell as wide as its column. No color means nothing going on. Fraction is a line under the text,
    // not a fill behind it: accent text would not be readable on that.
    // Done is a misty grey with a tick in the accent, and ignores color and fraction.
    public static bool Block(string id, string text, float height, Vector4? color = null, float fraction = 0f, bool selected = false, bool done = false)
    {
        var clicked = ImGui.InvisibleButton(id, new Vector2(Math.Max(1f, ImGui.GetContentRegionAvail().X), height));
        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        var colors = Theme.Colors;
        var rounding = Rounding;
        var drawList = ImGui.GetWindowDrawList();
        var fill = done ? colors.Text with { W = 0.2f } : color is { } tint ? tint with { W = 0.18f } : colors.Panel;
        drawList.AddRectFilled(min, max, ToU32(fill), rounding);
        if (ImGui.IsItemHovered())
        {
            drawList.AddRectFilled(min, max, ToU32(colors.ControlHover with { W = 0.4f }), rounding);
        }

        if (selected)
        {
            drawList.AddRect(min, max, ToU32(colors.Accent.Bright), rounding);
        }

        var textSize = ImGui.CalcTextSize(text);
        var room = max.X - min.X - (8f * Scale);
        if (textSize.X > room)
        {
            if (ImGui.IsItemHovered())
            {
                ImGui.SetTooltip(text);
            }

            var length = text.Length;
            while (length > 0 && ImGui.CalcTextSize($"{text[..length]}...").X > room)
            {
                length--;
            }

            text = $"{text[..length]}...";
            textSize = ImGui.CalcTextSize(text);
        }

        if (done)
        {
            var tick = ImGui.GetTextLineHeight();
            var gap = text.Length > 0 ? 4f * Scale : 0f;
            var left = (min.X + max.X - textSize.X - gap - tick) / 2f;
            drawList.AddText(new Vector2(left, (min.Y + max.Y - textSize.Y) / 2f), ToU32(colors.Muted), text);
            DrawTick(drawList, new Vector2(left + textSize.X + gap, (min.Y + max.Y - tick) / 2f), tick, colors.Accent.Main);
            return clicked;
        }

        var textPos = (min + max - textSize) / 2f;
        if (fraction > 0f)
        {
            var from = new Vector2(min.X + (4f * Scale), max.Y - (5f * Scale));
            var to = new Vector2(max.X - (4f * Scale), max.Y - (3f * Scale));
            drawList.AddRectFilled(from, to, ToU32(colors.Control));
            drawList.AddRectFilled(from, to with { X = from.X + ((to.X - from.X) * Math.Min(1f, fraction)) }, ToU32(color ?? colors.Muted));
            textPos.Y -= 2f * Scale;
        }

        drawList.AddText(textPos, ToU32(color ?? colors.Muted), text);
        return clicked;
    }

    public static bool NumberRow(
        string label, ref int value, int min, int max, int step = 1, string format = "%d", string? help = null, string? disabledHelp = null)
    {
        var number = value;
        NumberRow(
            label, format, number > min, number < max, direction => number += direction * step,
            () => ImGui.DragInt("##value", ref number, 0.2f, min, max, format, ImGuiSliderFlags.AlwaysClamp), help, disabledHelp);
        number = Math.Clamp(number, min, max);
        var changed = number != value;
        value = number;
        return changed;
    }

    public static bool NumberRow(
        string label, ref float value, float min, float max, float step, string format, string? help = null, string? disabledHelp = null)
    {
        var number = value;
        NumberRow(
            label, format, number > min, number < max, direction => number += direction * step,
            () => ImGui.DragFloat("##value", ref number, 0.2f * step, min, max, format, ImGuiSliderFlags.AlwaysClamp), help, disabledHelp);
        number = Math.Clamp(number, min, max);
        var changed = number != value;
        value = number;
        return changed;
    }

    // A combo cuts its picked value off instead of wrapping it, so one that doesn't fit beside the label goes below it.
    public static void ComboRow(string label, string preview, Action options, string? help = null, string? disabledHelp = null)
    {
        var height = ImGui.GetFrameHeight();
        var needed = ImGui.CalcTextSize(preview).X + height + (ImGui.GetStyle().FramePadding.X * 2f);
        var width = Math.Max(needed, Math.Min(280f * Scale, Available * 0.5f));
        if (width <= Available * 0.6f)
        {
            SettingRow(label, new Vector2(width, height), _ => Combo(width), help, null, disabledHelp);
            return;
        }

        using var id = ImRaii.PushId(label);
        ImGui.TextWrapped(label);
        HelpMarker(help, disabledHelp);
        Combo(Available);

        bool Combo(float comboWidth)
        {
            ImGui.SetNextItemWidth(comboWidth);
            using var combo = ImRaii.Combo("##value", preview);
            if (combo)
            {
                options();
            }

            return false;
        }
    }

    public static bool CanDraw(string text)
    {
        var font = ImGui.GetFont();
        foreach (var character in text)
        {
            unsafe
            {
                if (character > 0x7F && font.FindGlyphNoFallback(character) == null)
                {
                    return false;
                }
            }
        }

        return true;
    }

    // Dalamud only loads Korean and Chinese glyphs when it uses that language itself: without the samples check the window is all boxes.
    public static string? LanguageRow(
        string label, string automatic, string current, IReadOnlyList<(string Code, string Name, string EnglishName)> languages,
        Func<string, IEnumerable<string>> samples, string? help = null)
    {
        string? picked = null;
        var selected = languages.FirstOrDefault(language => language.Code == current);
        var preview = selected.Code is null ? automatic : CanDraw(selected.Name) ? selected.Name : selected.EnglishName;
        ComboRow(label, preview, () =>
        {
            if (ImGui.Selectable(automatic, selected.Code is null))
            {
                picked = string.Empty;
            }

            foreach (var (code, name, _) in languages)
            {
                if (CanDraw(name) && samples(code).All(CanDraw) && ImGui.Selectable(name, code == current))
                {
                    picked = code;
                }
            }
        }, help);
        return picked;
    }

    public static void TextWrapped(string text, Vector4 color)
    {
        using var pushed = ImRaii.PushColor(ImGuiCol.Text, color);
        ImGui.TextWrapped(text);
    }

    public static void Tooltip(string text, ImGuiHoveredFlags flags = ImGuiHoveredFlags.None)
    {
        if (ImGui.IsItemHovered(flags))
        {
            DrawTooltip(text);
        }
    }

    private static void DrawTooltip(string text)
    {
        using var tooltip = ImRaii.Tooltip();
        ImGui.PushTextWrapPos(ImGui.GetFontSize() * 26f);
        ImGui.TextUnformatted(text);
        ImGui.PopTextWrapPos();
    }

    public static float ThemeDotsWidth => ImGui.GetFontSize() * (Theme.PunishAccent is null ? 2f : 3f);

    public static bool ThemeDots(Func<ThemeChoice, string>? tooltip = null)
    {
        var before = Theme.Choice;
        var size = new Vector2(ImGui.GetFontSize(), ImGui.GetFrameHeight() - (10f * Scale));
        Dot(ThemeChoice.Kage, Theme.DefaultAccent);
        if (Theme.PunishAccent is { } punish)
        {
            Dot(ThemeChoice.Punish, punish);
        }

        Dot(ThemeChoice.Dalamud, new Vector4(0.55f, 0.75f, 1f, 1f));
        ImGui.NewLine();
        return Theme.Choice != before;

        void Dot(ThemeChoice choice, Vector4 color)
        {
            if (ImGui.InvisibleButton($"##theme_{choice}", size))
            {
                Theme.Choice = choice;
            }

            var center = (ImGui.GetItemRectMin() + ImGui.GetItemRectMax()) / 2f;
            var drawList = ImGui.GetWindowDrawList();
            drawList.AddCircleFilled(center, 4.5f * Scale, ToU32(color));
            if (Theme.Choice == choice)
            {
                drawList.AddCircle(center, 6.5f * Scale, ToU32(Theme.Colors.Text), 0, 1.5f * Scale);
            }

            if (ImGui.IsItemHovered())
            {
                ImGui.SetTooltip(tooltip?.Invoke(choice) ?? $"{ThemeName(choice)} theme");
            }

            ImGui.SameLine(0f, 0f);
        }
    }

    public static bool ThemeDotsRight(Func<ThemeChoice, string>? tooltip = null)
    {
        var start = ImGui.GetCursorPos();
        ImGui.SetCursorPos(start + new Vector2(Available - ThemeDotsWidth, 5f * Scale));
        var changed = ThemeDots(tooltip);
        ImGui.SetCursorPos(start);
        return changed;
    }

    private static string ThemeName(ThemeChoice choice) => choice == ThemeChoice.Kage && !Theme.IsKage ? "Default" : choice.ToString();

    public static void HelpMarker(string? text, string? disabledText = null, float offsetY = 0f)
    {
        if (text is null)
        {
            return;
        }

        ImGui.SameLine(0f, ImGui.GetStyle().ItemInnerSpacing.X);
        ImGui.SetCursorPosY(ImGui.GetCursorPosY() + offsetY);
        using (ImRaii.PushFont(UiBuilder.IconFont))
        {
            ImGui.TextColored(Theme.Colors.Muted, FontAwesomeIcon.QuestionCircle.ToIconString());
        }

        if (ImGui.IsItemHovered(ImGuiHoveredFlags.AllowWhenDisabled))
        {
            DrawTooltip(ImGui.IsItemHovered() ? text : disabledText ?? text);
        }
    }

    // The name of a page, or one number that matters most.
    public static void Title(string text, Vector4 color)
    {
        using var font = Theme.PushTitleFont();
        ImGui.TextColored(color, text);
    }

    public static float TitleWidth(string text)
    {
        using var font = Theme.PushTitleFont();
        return ImGui.CalcTextSize(text).X;
    }

    // The heading of a group of settings, a list or numbers. A card is only for the details of what the user picked, or a warning.
    public static void Section(string title)
    {
        ImGui.Dummy(new Vector2(0f, 6f * Scale));
        DrawTitle(title, Theme.Colors.Accent.Heading, ImGui.GetCursorScreenPos().X + Available);
    }

    // A Section that folds, for what is rarely needed. Returns true while it is open. The part after ## is only the id, as in ImGui.
    public static bool FoldSection(string title, bool openAtFirst = false)
    {
        ImGui.Dummy(new Vector2(0f, 6f * Scale));
        var id = ImGui.GetID(title);
        var storage = ImGui.GetStateStorage();
        var open = storage.GetBool(id, openAtFirst);
        var pos = ImGui.GetCursorScreenPos();
        var right = pos.X + Available;
        var line = ImGui.GetTextLineHeight();
        if (ImGui.InvisibleButton(title, new Vector2(Math.Max(1f, Available), line)))
        {
            open = !open;
            storage.SetBool(id, open);
        }

        var color = ImGui.IsItemHovered() ? Theme.Colors.Accent.Main : Theme.Colors.Accent.Heading;
        var center = pos + new Vector2(5f * Scale, line / 2f);
        var across = 4f * Scale;
        var along = 3f * Scale;
        var drawList = ImGui.GetWindowDrawList();
        if (open)
        {
            drawList.AddTriangleFilled(center + new Vector2(-across, -along), center + new Vector2(across, -along), center + new Vector2(0f, along), ToU32(color));
        }
        else
        {
            drawList.AddTriangleFilled(center + new Vector2(-along, -across), center + new Vector2(along, 0f), center + new Vector2(-along, across), ToU32(color));
        }

        ImGui.SetCursorScreenPos(pos + new Vector2(16f * Scale, 0f));
        var idStart = title.IndexOf("##", StringComparison.Ordinal);
        DrawTitle(idStart < 0 ? title : title[..idStart], color, right);
        return open;
    }

    private static void DrawTitle(string title, Vector4 color, float right)
    {
        ImGui.TextColored(color, title);
        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        var start = new Vector2(max.X + (10f * Scale), MathF.Round(min.Y + (ImGui.GetTextLineHeight() / 2f)));
        if (start.X < right)
        {
            ImGui.GetWindowDrawList().AddLine(start, start with { X = right }, ToU32(Theme.Colors.Muted with { W = 0.35f }));
        }

        ImGui.Spacing();
    }

    public static void Bar(float fraction, float width, Vector4 color)
    {
        var size = new Vector2(width, MathF.Round(3f * Scale));
        var pos = ImGui.GetCursorScreenPos();
        ImGui.Dummy(size);
        pos = new Vector2(MathF.Round(pos.X), MathF.Round(pos.Y));
        var drawList = ImGui.GetWindowDrawList();
        drawList.AddRectFilled(pos, pos + size, ToU32(Theme.Colors.Track));
        if (fraction > 0f)
        {
            drawList.AddRectFilled(pos, pos + size with { X = Math.Max(size.Y, width * Math.Min(fraction, 1f)) }, ToU32(color));
        }
    }

    public static void IconTile(FontAwesomeIcon icon, float size, bool active = false)
    {
        var pos = ImGui.GetCursorScreenPos();
        ImGui.Dummy(new Vector2(size));
        DrawIconTile(icon, pos, size, active ? 1f : 0f);
    }

    public static void DrawIconTile(FontAwesomeIcon icon, Vector2 pos, float size, float active)
    {
        var colors = Theme.Colors;
        var drawList = ImGui.GetWindowDrawList();
        var glyph = icon.ToIconString();
        using (ImRaii.PushFont(UiBuilder.IconFont))
        {
            var fontSize = Math.Min(ImGui.GetFontSize(), size * 0.55f);
            var glyphSize = ImGui.CalcTextSize(glyph) * (fontSize / ImGui.GetFontSize());
            drawList.AddText(
                UiBuilder.IconFont, fontSize, pos + ((new Vector2(size) - glyphSize) / 2f),
                ToU32(Vector4.Lerp(colors.Muted, colors.Accent.Main, active)), glyph);
        }
    }

    public static void Highlight(string text, float width)
    {
        var padding = ImGuiHelpers.ScaledVector2(10f, 6f);
        var pos = ImGui.GetCursorScreenPos();
        var size = new Vector2(width, ImGui.CalcTextSize(text, false, width - (padding.X * 2f)).Y + (padding.Y * 2f));
        var drawList = ImGui.GetWindowDrawList();
        drawList.AddRectFilled(pos, pos + size, ToU32(Theme.Colors.Accent.Main with { W = 0.14f }), ImGui.GetStyle().FrameRounding);
        drawList.AddText(
            ImGui.GetFont(), ImGui.GetFontSize(), pos + padding, ToU32(Theme.Colors.Accent.Bright), text, width - (padding.X * 2f));
        ImGui.Dummy(size);
    }

    public static bool PrimaryButton(string label)
    {
        var accent = Theme.Colors.Accent;
        using var colors = ImRaii.PushColor(ImGuiCol.Button, accent.Main)
            .Push(ImGuiCol.ButtonHovered, accent.Bright)
            .Push(ImGuiCol.ButtonActive, accent.Dark)
            .Push(ImGuiCol.Text, Theme.Colors.OnAccent);
        return ImGui.Button(label);
    }

    public static bool DangerButton(string label)
    {
        var red = Theme.Danger;
        using var colors = ImRaii.PushColor(ImGuiCol.Button, red with { W = 0.20f })
            .Push(ImGuiCol.ButtonHovered, red with { W = 0.32f })
            .Push(ImGuiCol.ButtonActive, red with { W = 0.45f })
            .Push(ImGuiCol.Text, Vector4.Lerp(red, Theme.Colors.Text, 0.35f));
        return ImGui.Button(label);
    }

    public static bool ChoiceButton(string label, bool selected, Vector4 text)
    {
        var accent = Theme.Colors.Accent.Main;
        using var colors = ImRaii.PushColor(ImGuiCol.Button, selected ? accent with { W = 0.18f } : Theme.Colors.Panel)
            .Push(ImGuiCol.Border, accent, selected)
            .Push(ImGuiCol.Text, text);
        return ImGui.Button(label);
    }

    public static float ChipWidth(string text) => ImGui.CalcTextSize(text).X + (13f * Scale);

    public static void Chip(string text, Vector4 color)
    {
        var pos = ImGui.GetCursorScreenPos();
        var line = ImGui.GetTextLineHeight();
        ImGui.Dummy(new Vector2(ChipWidth(text), line + (4f * Scale)));
        var block = MathF.Round(7f * Scale);
        var min = new Vector2(MathF.Round(pos.X), MathF.Round(pos.Y + (2f * Scale) + ((line - block) / 2f)));
        var drawList = ImGui.GetWindowDrawList();
        drawList.AddRectFilled(min, min + new Vector2(block), ToU32(color));
        drawList.AddText(pos + new Vector2(13f * Scale, 2f * Scale), ToU32(color), text);
    }

    // Draws only the row; the caller puts its content on top and sets the cursor back.
    public static bool ListRow(string id, float height, bool selected)
    {
        var pos = ImGui.GetCursorScreenPos();
        var size = new Vector2(Available, height);
        var clicked = ImGui.InvisibleButton(id, size);
        var hover = Ease(id, ImGui.IsItemHovered());
        var accent = Theme.Colors.Accent.Main;
        var drawList = ImGui.GetWindowDrawList();
        // An accent tint turns muddy on Kage's cool near-black, so there selected is a neutral fill.
        var selectedFill = Theme.Choice == ThemeChoice.Kage ? Theme.Colors.Text with { W = 0.10f } : accent with { W = 0.18f };
        drawList.AddRectFilled(pos, pos + size, ToU32(selected ? selectedFill : Theme.Colors.Text with { W = 0.05f * hover }), Rounding);
        return clicked;
    }

    // Side by side, or below each other once a column would be narrower than minWidth.
    public static void Columns(float minWidth, params Action[] columns)
    {
        var gap = 20f * Scale;
        var width = (Available - (gap * (columns.Length - 1))) / columns.Length;
        if (width < minWidth * Scale)
        {
            foreach (var column in columns)
            {
                column();
            }

            return;
        }

        var start = ImGui.GetCursorPos();
        var bottom = start.Y;
        var outer = Inset;
        for (var index = 0; index < columns.Length; index++)
        {
            ImGui.SetCursorPos(start + new Vector2(index * (width + gap), 0f));
            ImGui.BeginGroup();
            Inset = ImGui.GetContentRegionAvail().X - width;
            ImGui.PushTextWrapPos(ImGui.GetCursorPosX() + width);
            columns[index]();
            ImGui.PopTextWrapPos();
            ImGui.EndGroup();
            bottom = Math.Max(bottom, ImGui.GetCursorPosY());
        }

        Inset = outer;
        ImGui.SetCursorPos(start with { Y = bottom });
        ImGui.Dummy(Vector2.Zero);
    }

    public static ImRaii.IEndObject Tab(string label)
    {
        var tab = ImRaii.TabItem(label);
        if (tab)
        {
            TabUnderline();
        }

        return tab;
    }

    public static void TabUnderline()
    {
        var min = ImGui.GetItemRectMin();
        var max = ImGui.GetItemRectMax();
        ImGui.GetWindowDrawList().AddRectFilled(min with { Y = max.Y - (2f * Scale) }, max, ToU32(Theme.Colors.Accent.Main));
    }

    private static void NumberRow(
        string label, string format, bool canLower, bool canRaise, Action<int> move, Action drag, string? help, string? disabledHelp)
    {
        var button = ImGui.GetFrameHeight();
        var gap = 2f * Scale;
        var word = format.Contains('%', StringComparison.Ordinal) ? 0f : ImGui.CalcTextSize(format).X;
        var field = Math.Max(ImGui.CalcTextSize("00000").X, word) + (ImGui.GetStyle().FramePadding.X * 2f);
        SettingRow(label, new Vector2((button + gap) * 2f + field, button), _ =>
        {
            if (StepButton("-", button, canLower))
            {
                move(-1);
            }

            ImGui.SameLine(0f, gap);
            ImGui.SetNextItemWidth(field);
            drag();
            ImGui.SameLine(0f, gap);
            if (StepButton("+", button, canRaise))
            {
                move(1);
            }

            return false;
        }, help, null, disabledHelp);
    }

    private static bool SettingRow(
        string label, Vector2 controlSize, Func<bool, bool> control, string? help, string? warning = null, string? disabledHelp = null)
    {
        using var id = ImRaii.PushId(label);
        var start = ImGui.GetCursorPos();
        var available = Available;
        var helpWidth = help is null ? 0f : ImGui.GetFontSize() + ImGui.GetStyle().ItemInnerSpacing.X;
        var labelWidth = Math.Max(60f * Scale, available - controlSize.X - helpWidth - (12f * Scale));
        var textHeight = ImGui.CalcTextSize(label, false, labelWidth).Y;
        var height = Math.Max(textHeight, Math.Max(controlSize.Y, ImGui.GetFrameHeight()));

        ImGui.SetCursorPosY(start.Y + ((height - textHeight) / 2f));
        ImGui.PushTextWrapPos(start.X + labelWidth);
        ImGui.TextUnformatted(label);
        ImGui.PopTextWrapPos();
        var labelClicked = ImGui.IsItemClicked();
        HelpMarker(help, disabledHelp);

        ImGui.SetCursorPos(new Vector2(start.X + available - controlSize.X, start.Y + ((height - controlSize.Y) / 2f)));
        var changed = control(labelClicked);

        ImGui.SetCursorPos(new Vector2(start.X, start.Y + height));
        if (warning is not null)
        {
            ImGui.PushTextWrapPos(start.X + available - controlSize.X - (12f * Scale));
            ImGui.TextColored(Theme.Colors.Muted, warning);
            ImGui.PopTextWrapPos();
        }

        ImGui.Dummy(Vector2.Zero);
        return changed;
    }

    private static bool StepButton(string glyph, float size, bool enabled)
    {
        using var disabled = ImRaii.Disabled(!enabled);
        ImGui.PushButtonRepeat(true);
        var pressed = ImGui.Button(glyph, new Vector2(size));
        ImGui.PopButtonRepeat();
        return pressed;
    }

    private static bool Toggle(Vector2 size, bool on)
    {
        var pos = ImGui.GetCursorScreenPos();
        var clicked = ImGui.InvisibleButton("##toggle", size);
        var hover = Ease("hover", ImGui.IsItemHovered());
        var progress = Ease("on", on);
        var colors = Theme.Colors;
        var drawList = ImGui.GetWindowDrawList();
        var radius = size.Y / 2f;
        var off = Vector4.Lerp(colors.Control, colors.ControlActive, hover);
        drawList.AddRectFilled(pos, pos + size, ToU32(Vector4.Lerp(off, colors.Accent.Main, progress)), radius);
        drawList.AddRect(pos, pos + size, ToU32(colors.Muted with { W = 0.6f * (1f - progress) }), radius);
        drawList.AddCircleFilled(
            pos + new Vector2(radius + ((size.X - size.Y) * progress), radius),
            radius - (3f * Scale),
            ToU32(Vector4.Lerp(colors.Muted, colors.OnAccent, progress)));
        return clicked;
    }

    private static float Ease(string id, bool on)
    {
        var key = ImGui.GetID(id);
        var target = on ? 1f : 0f;
        var value = Eased.GetValueOrDefault(key, target);
        value += (target - value) * (1f - MathF.Exp(-18f * Math.Min(ImGui.GetIO().DeltaTime, 0.1f)));
        if (MathF.Abs(target - value) < 0.005f)
        {
            value = target;
        }

        Eased[key] = value;
        return value;
    }

    private static uint ToU32(Vector4 color) => ImGui.GetColorU32(color);

    public sealed class CardScope : IDisposable
    {
        private readonly Vector2 min;
        private readonly float width;
        private readonly float minHeight;
        private readonly float outerInset = Inset;
        private readonly bool highlighted;
        private readonly float padding = CardPadding;

        internal float Height { get; private set; }

        internal CardScope(string? title, bool highlighted = false, float? fixedWidth = null, float minHeight = 0f)
        {
            this.highlighted = highlighted;
            this.minHeight = minHeight;
            min = ImGui.GetCursorScreenPos();
            width = fixedWidth ?? Available;
            var drawList = ImGui.GetWindowDrawList();
            drawList.ChannelsSplit(2);
            drawList.ChannelsSetCurrent(1);
            ImGui.SetCursorScreenPos(min + new Vector2(padding));
            ImGui.BeginGroup();
            Inset = ImGui.GetContentRegionAvail().X - width + (padding * 2f);
            ImGui.PushTextWrapPos(ImGui.GetCursorPosX() + width - (padding * 2f));
            if (title is not null)
            {
                DrawTitle(title, highlighted ? Theme.Colors.Accent.Bright : Theme.Colors.Accent.Heading, min.X + width - padding);
            }
        }

        public void Dispose()
        {
            ImGui.PopTextWrapPos();
            Inset = outerInset;
            ImGui.EndGroup();
            Height = ImGui.GetItemRectMax().Y + padding - min.Y;
            var max = min + new Vector2(width, Math.Max(Height, minHeight));
            var drawList = ImGui.GetWindowDrawList();
            drawList.ChannelsSetCurrent(0);
            drawList.AddRectFilled(min, max, ToU32(Theme.Colors.Panel), Rounding);
            if (highlighted)
            {
                drawList.AddRect(min, max, ToU32(Theme.Colors.Accent.Main), Rounding);
            }

            drawList.ChannelsMerge();
            ImGui.SetCursorScreenPos(new Vector2(min.X, max.Y));
            ImGui.Dummy(new Vector2(width, 5f * Scale));
        }
    }
}
