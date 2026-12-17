using Bunit;
using CJS.MudExtensions.Components;
using Microsoft.AspNetCore.Components;
using MudBlazor.Services;
using Xunit;

namespace CJS.MudExtensions.Tests;

public class MudIslandTests : BunitContext
{
    public MudIslandTests()
    {
        Services.AddMudServices();
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Theory]
    [InlineData(IslandLayout.FillAndScroll, new[] { "mud-cjs-island-fill", "mud-cjs-island-scroll" }, new[] { "mud-cjs-island-no-scroll" })]
    [InlineData(IslandLayout.FillNoScroll, new[] { "mud-cjs-island-fill", "mud-cjs-island-no-scroll" }, new[] { "mud-cjs-island-scroll" })]
    [InlineData(IslandLayout.Content, new string[0], new[] { "mud-cjs-island-fill", "mud-cjs-island-scroll", "mud-cjs-island-no-scroll" })]
    public void Layout_sets_the_matching_classes(IslandLayout layout, string[] expected, string[] unexpected)
    {
        var island = Render<MudIsland>(ps => ps.Add(p => p.Layout, layout)).Find(".mud-cjs-island");

        Assert.All(expected, c => Assert.Contains(c, island.ClassList));
        Assert.All(unexpected, c => Assert.DoesNotContain(c, island.ClassList));
    }

    [Fact]
    public void Defaults_to_FillAndScroll()
    {
        var island = Render<MudIsland>().Find(".mud-cjs-island");

        Assert.Contains("mud-cjs-island-scroll", island.ClassList);
    }

    [Fact]
    public void Header_and_footer_render_only_when_set()
    {
        var without = Render<MudIsland>(ps => ps.Add(p => p.ChildContent, Text("body")));
        Assert.Empty(without.FindAll(".mud-cjs-island-header"));
        Assert.Empty(without.FindAll(".mud-cjs-island-footer"));

        var with = Render<MudIsland>(ps => ps
            .Add(p => p.Header, Text("head"))
            .Add(p => p.ChildContent, Text("body"))
            .Add(p => p.Footer, Text("foot")));
        Assert.Equal("head", with.Find(".mud-cjs-island-header").TextContent);
        Assert.Equal("body", with.Find(".mud-cjs-island-body").TextContent);
        Assert.Equal("foot", with.Find(".mud-cjs-island-footer").TextContent);
    }

    [Fact]
    public void Region_classes_are_added_to_the_regions()
    {
        var cut = Render<MudIsland>(ps => ps
            .Add(p => p.Header, Text("head"))
            .Add(p => p.Footer, Text("foot"))
            .Add(p => p.HeaderClass, "h-extra")
            .Add(p => p.BodyClass, "b-extra")
            .Add(p => p.FooterClass, "f-extra"));

        Assert.Contains("h-extra", cut.Find(".mud-cjs-island-header").ClassList);
        Assert.Contains("b-extra", cut.Find(".mud-cjs-island-body").ClassList);
        Assert.Contains("f-extra", cut.Find(".mud-cjs-island-footer").ClassList);
    }

    [Fact]
    public void Class_style_and_padding_are_applied_to_the_island()
    {
        var island = Render<MudIsland>(ps => ps
            .Add(p => p.Class, "my-card")
            .Add(p => p.Style, "color: red")
            .Add(p => p.Padding, "16px")).Find(".mud-cjs-island");

        Assert.Contains("my-card", island.ClassList);
        var style = island.GetAttribute("style");
        Assert.Contains("padding:16px", style);
        Assert.Contains("color: red", style);
    }

    [Fact]
    public void Unmatched_attributes_are_passed_through()
    {
        var island = Render<MudIsland>(ps => ps
            .AddUnmatched("id", "leads")
            .AddUnmatched("data-test", "x")).Find(".mud-cjs-island");

        Assert.Equal("leads", island.Id);
        Assert.Equal("x", island.GetAttribute("data-test"));
    }

    private static RenderFragment Text(string text) => builder => builder.AddContent(0, text);
}
