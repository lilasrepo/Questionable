using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface;
using Dalamud.Interface.Textures.TextureWraps;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Utility.Raii;

namespace Genesis;

public sealed record MenuPage(string Group, string Id, string Label, FontAwesomeIcon Icon, bool Active = false);

// TooNarrow is the tooltip of the search icon in a window too narrow for the labels. Without it that icon is left out.
public sealed record MenuTexts(string Title, string Search, string NoResults, string Collapse, string Expand, string? TooNarrow = null);

// The pages of a window on the left, with a search box. It folds to icons, by hand or when the window is narrow.
public sealed class SideMenu(string id)
{
    public string Search = string.Empty;

    public bool Collapsed;

    public float NarrowWidth = 560f;

    private bool focusSearch;

    private static float Scale => ImGuiHelpers.GlobalScale;

    private static float RowHeight => ImGui.GetTextLineHeight() + (12f * Scale);

    private static float Gap => 7f * Scale;

    // Hits has the pages the search found, with the number shown behind each. Null shows every page.
    public void Draw(
        IReadOnlyList<MenuPage> pages, ref string selected, MenuTexts texts, IDalamudTextureWrap? logo = null,
        bool search = false, IReadOnlyDictionary<string, int>? hits = null)
    {
        var current = selected;
        if (pages.All(page => page.Id != current))
        {
            selected = pages[0].Id;
        }

        var narrow = ImGui.GetContentRegionAvail().X < NarrowWidth * Scale;
        var iconsOnly = Collapsed || narrow;
        if (iconsOnly)
        {
            Search = string.Empty;
            hits = null;
        }

        var labels = Math.Max(pages.Max(page => ImGui.CalcTextSize(page.Label).X), ImGui.CalcTextSize(texts.Collapse).X);
        var width = iconsOnly ? RowHeight + (8f * Scale) : Math.Max(170f * Scale, labels + RowHeight + (36f * Scale));
        DrawPanel(width);

        using (var menu = ImRaii.Child($"{id}Menu", new Vector2(width, 0f), false))
        {
            if (menu)
            {
                if (logo is not null || texts.Title.Length > 0)
                {
                    DrawTitle(texts.Title, logo, iconsOnly);
                }

                if (search)
                {
                    DrawSearch(texts, iconsOnly, narrow);
                }

                var below = narrow ? 0f : RowHeight + ImGui.GetStyle().ItemSpacing.Y;
                using (var list = ImRaii.Child($"{id}MenuList", new Vector2(0f, ImGui.GetContentRegionAvail().Y - below), false))
                {
                    if (list)
                    {
                        DrawPages(pages, ref selected, texts, iconsOnly, hits);
                    }
                }

                if (!narrow && Row(
                        "##collapse", Collapsed ? FontAwesomeIcon.AngleDoubleRight : FontAwesomeIcon.AngleDoubleLeft,
                        Collapsed ? texts.Expand : texts.Collapse, false, iconsOnly, RowHeight))
                {
                    Collapsed = !Collapsed;
                }
            }
        }

        ImGui.SameLine(0f, Gap * 2f);
    }

    // The rest of the window, next to the menu.
    public PageScope Page(string title, string version, string? description = null) => new(id, title, version, description);

    private void DrawSearch(MenuTexts texts, bool iconsOnly, bool narrow)
    {
        if (!iconsOnly)
        {
            ImGui.SetNextItemWidth(-1f);
            if (focusSearch)
            {
                ImGui.SetKeyboardFocusHere();
                focusSearch = false;
            }

            ImGui.InputTextWithHint($"##{id}Search", texts.Search, ref Search, 100, ImGuiInputTextFlags.AutoSelectAll);
            return;
        }

        var tooltip = narrow ? texts.TooNarrow : texts.Search;
        if (tooltip is not null && Row("##search", FontAwesomeIcon.Search, tooltip, false, true, RowHeight) && !narrow)
        {
            Collapsed = false;
            focusSearch = true;
        }
    }

    private static void DrawPages(
        IReadOnlyList<MenuPage> pages, ref string selected, MenuTexts texts, bool iconsOnly, IReadOnlyDictionary<string, int>? hits)
    {
        if (hits is { Count: 0 })
        {
            Widgets.TextWrapped(texts.NoResults, Theme.Colors.Muted);
        }

        using var spacing = ImRaii.PushStyle(ImGuiStyleVar.ItemSpacing, ImGui.GetStyle().ItemSpacing with { Y = 2f * Scale });
        var shown = pages.Where(page => hits is null || hits.ContainsKey(page.Id)).ToArray();
        var rowHeight = FittingRowHeight(shown, iconsOnly);
        var group = string.Empty;
        foreach (var page in shown)
        {
            if (page.Group != group)
            {
                group = page.Group;
                ImGui.Dummy(new Vector2(0f, 4f * Scale));
                if (iconsOnly)
                {
                    ImGui.Separator();
                }
                else
                {
                    ImGui.TextColored(Theme.Colors.Muted, group);
                }
            }

            if (Row(page.Id, page.Icon, page.Label, page.Id == selected, iconsOnly, rowHeight, hits?[page.Id].ToString(), page.Active))
            {
                selected = page.Id;
            }
        }
    }

    private static float FittingRowHeight(IReadOnlyCollection<MenuPage> pages, bool iconsOnly)
    {
        var line = ImGui.GetTextLineHeight();
        var gap = ImGui.GetStyle().ItemSpacing.Y;
        var groups = pages.Select(page => page.Group).Where(group => group.Length > 0).Distinct().Count();
        var headers = groups * ((4f * Scale) + (iconsOnly ? 1f : line) + (gap * 2f));
        var fit = ((ImGui.GetContentRegionAvail().Y + gap - headers) / Math.Max(1, pages.Count)) - gap;
        return Math.Clamp(MathF.Floor(fit), line, RowHeight);
    }

    private static bool Row(
        string id, FontAwesomeIcon icon, string label, bool selected, bool iconsOnly, float height, string? badge = null, bool active = false)
    {
        var pos = ImGui.GetCursorScreenPos();
        var size = new Vector2(ImGui.GetContentRegionAvail().X, height);
        var clicked = Widgets.ListRow(id, size.Y, selected);
        var hovered = ImGui.IsItemHovered();
        var color = ImGui.GetColorU32(selected ? Theme.Colors.Accent.Main : hovered ? Theme.Colors.Text : Theme.Colors.Muted);
        var drawList = ImGui.GetWindowDrawList();
        var glyph = icon.ToIconString();
        using (ImRaii.PushFont(UiBuilder.IconFont))
        {
            var box = new Vector2(iconsOnly ? size.X : RowHeight, size.Y);
            drawList.AddText(pos + ((box - ImGui.CalcTextSize(glyph)) / 2f), active ? ImGui.GetColorU32(Theme.Colors.Accent.Main) : color, glyph);
        }

        if (iconsOnly)
        {
            if (hovered)
            {
                Widgets.Tooltip(label);
            }

            return clicked;
        }

        var top = pos.Y + ((size.Y - ImGui.GetTextLineHeight()) / 2f);
        drawList.AddText(new Vector2(pos.X + RowHeight + (4f * Scale), top), color, label);
        if (badge is not null)
        {
            drawList.AddText(
                new Vector2(pos.X + size.X - ImGui.CalcTextSize(badge).X - (8f * Scale), top), ImGui.GetColorU32(Theme.Colors.Muted), badge);
        }

        return clicked;
    }

    private static void DrawTitle(string title, IDalamudTextureWrap? logo, bool iconsOnly)
    {
        var size = 28f * Scale;
        var pos = ImGui.GetCursorScreenPos();
        var width = ImGui.GetContentRegionAvail().X;
        var drawList = ImGui.GetWindowDrawList();
        var left = pos.X;
        if (logo is not null)
        {
            var min = iconsOnly ? pos with { X = pos.X + ((width - size) / 2f) } : pos;
            drawList.AddImage(logo.Handle, min, min + new Vector2(size));
            left += size + (8f * Scale);
        }

        if (!iconsOnly)
        {
            drawList.AddText(new Vector2(left, pos.Y + ((size - ImGui.GetTextLineHeight()) / 2f)), ImGui.GetColorU32(Theme.Colors.Text), title);
        }

        ImGui.Dummy(new Vector2(width, size));
    }

    // The window's own clip rect stops at its padding.
    private static void DrawPanel(float width)
    {
        var style = ImGui.GetStyle();
        var window = ImGui.GetWindowPos();
        var min = new Vector2(window.X + style.WindowBorderSize, window.Y + ImGui.GetCursorStartPos().Y - style.WindowPadding.Y);
        var max = new Vector2(ImGui.GetCursorScreenPos().X + width + Gap, window.Y + ImGui.GetWindowSize().Y - style.WindowBorderSize);
        var drawList = ImGui.GetWindowDrawList();
        drawList.PushClipRect(min, max + new Vector2(1f, 0f), false);
        drawList.AddRectFilled(min, max, ImGui.GetColorU32(ImGuiCol.TitleBg), style.WindowRounding, ImDrawFlags.RoundCornersBottomLeft);
        drawList.AddLine(new Vector2(max.X, min.Y), max, ImGui.GetColorU32(Theme.Colors.PanelBorder));
        drawList.PopClipRect();
    }

    public readonly struct PageScope : IDisposable
    {
        public bool Visible { get; }

        internal PageScope(string id, string title, string version, string? description)
        {
            ImGui.BeginGroup();
            var left = ImGui.GetCursorPosX();
            var right = left + ImGui.GetContentRegionAvail().X;
            var versionLeft = right - ImGui.CalcTextSize(version).X;
            Widgets.Title(title, Theme.Colors.Text);
            ImGui.SameLine();
            ImGui.SetCursorPosX(versionLeft);
            ImGui.TextColored(Theme.Colors.Muted, version);
            if (description is not null)
            {
                Widgets.TextWrapped(description, Theme.Colors.Muted);
            }

            ImGui.Separator();
            Visible = ImGui.BeginChild($"{id}Page", Vector2.Zero, false);
        }

        public void Dispose()
        {
            ImGui.EndChild();
            ImGui.EndGroup();
        }
    }
}
