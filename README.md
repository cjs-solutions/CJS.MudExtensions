# CJS.MudExtensions

MudBlazor extension components.

## Install

1. Add the NuGet package.
1. Ensure MudBlazor is set up (services + CSS + JS).

## Consumer Setup (Required)

Add the library stylesheet:

```html
<link href="_content/CJS.MudExtensions/cjs-mudextensions.css" rel="stylesheet" />
```

MudBlazor assets are also required for interactive components:

```html
<link href="_content/MudBlazor/MudBlazor.min.css" rel="stylesheet" />
<script src="_content/MudBlazor/MudBlazor.min.js"></script>
```

Register MudBlazor services:

```csharp
builder.Services.AddMudServices();
```

## Components

### `MudIsland`

Wrapper around `MudPaper` with an opt-in fill/scroll layout model, plus optional fixed `Header` and `Footer` regions.

```razor
<MudIsland Layout="FillAndScroll" Padding="16px" Elevation="3">
    ...
</MudIsland>

<MudIsland Layout="FillAndScroll">
    <Header>
        <MudText Typo="Typo.h6">Title</MudText>
    </Header>
    <ChildContent>
        ...scrolling body...
    </ChildContent>
    <Footer>
        <MudButton>Save</MudButton>
    </Footer>
</MudIsland>
```

The header and footer stay in place; only the body scrolls. Unmatched attributes (e.g. `id`, `data-*`) are passed through to the rendered element.

`Layout` values:
- `FillAndScroll` (default)
- `FillNoScroll`
- `Content`

### Data grids in an island

Place a `MudDataGrid` directly inside a `MudIsland`. The grid fills the island, only its rows scroll, and the toolbar and pager stay in place. The grid's own shadow is removed, since the island provides one. All `MudDataGrid` parameters, two-way bindings and `@ref` work as normal.

```razor
<MudIsland Layout="IslandLayout.FillAndScroll">
    <MudDataGrid T="MyRow" Items="Rows" Dense FixedHeader FixedFooter Class="mud-cjs-datagrid-compact">
        <ToolBarContent>...</ToolBarContent>
        <Columns>
            <PropertyColumn Property="x => x.Name" />
        </Columns>
        <PagerContent>
            <MudDataGridPager T="MyRow" />
        </PagerContent>
    </MudDataGrid>
</MudIsland>
```

The grid must be the direct child of the island body (not wrapped in another element).

Optional CSS classes:
- `mud-cjs-datagrid-compact` on the grid: single-line cells truncated with an ellipsis.
- `mud-cjs-island-datagrid-actions-header` / `mud-cjs-island-datagrid-actions-cell` on an action column (`HeaderClass` / `CellClass`), together with `StickyRight`: a narrow column with a solid background so scrolled cells don't show through.

### `MudIslandDataGrid<T>` (obsolete)

Obsolete since 2.6.0 and will be removed in 3.0. It only exposes a few `MudDataGrid` parameters; use the pattern above instead.

To migrate, replace

```razor
<MudIslandDataGrid T="MyRow" Items="Rows" IslandLayout="IslandLayout.FillAndScroll" Class="my-card">
    <Columns>...</Columns>
</MudIslandDataGrid>
```

with

```razor
<MudIsland Layout="IslandLayout.FillAndScroll" Class="my-card">
    <MudDataGrid T="MyRow" Items="Rows" Dense FixedHeader FixedFooter Class="mud-cjs-datagrid-compact"
                 HeaderClass="mud-cjs-island-datagrid-no-wrap">
        <Columns>...</Columns>
    </MudDataGrid>
</MudIsland>
```

`Dense`, `FixedHeader`, `FixedFooter` and the two classes reproduce the wrapper's defaults. Parameter mapping: `IslandLayout` becomes `Layout`; `Padding`, `Elevation`, `Outlined`, `Square`, `Class` and `Style` move to `MudIsland`; `InnerClass`/`InnerStyle` become the grid's `Class`/`Style`; `ReloadServerDataAsync()` becomes `ReloadServerData()` on a `@ref` to the grid.
