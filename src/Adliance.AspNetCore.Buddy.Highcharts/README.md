# Adliance.AspNetCore.Buddy.Highcharts

Strongly typed C# classes that map to the [Highcharts](https://www.highcharts.com/) chart options JSON, plus a small client for the
[Highcharts Export Server](https://github.com/highcharts/node-export-server) that renders charts to PNG, JPEG, PDF or SVG on the server side.
Serialization uses Newtonsoft.Json.

## Installation

```
dotnet add package Adliance.AspNetCore.Buddy.Highcharts
```

Target framework: `net8.0`. Depends on: `Newtonsoft.Json`, and the shared framework `Microsoft.AspNetCore.App` (so it is meant for ASP.NET Core apps).

## Setup

You only need DI setup if you want to render charts on the export server. Building and serializing chart objects works without any setup.

```csharp
using Adliance.AspNetCore.Buddy.Highcharts.Extensions;

// Option 1: bind from configuration (throws ArgumentNullException if the section is missing)
builder.Services.AddHighchartsServer(builder.Configuration.GetSection("Highcharts"));

// Option 2: pass settings directly
builder.Services.AddHighchartsServer(new HighchartsServerDefaultSettings { HighchartsServerUrl = "https://export.example.com" });

// Optional: health check (named "HighchartsServer")
builder.Services.AddHealthChecks().AddPdfCheck();
```

`appsettings.json`:

```json
{
  "Highcharts": {
    "HighchartsServerUrl": "https://export.example.com"
  }
}
```

| Key | Type | Default | Description |
|---|---|---|---|
| `HighchartsServerUrl` | string | `https://highcharts.adliance.dev` | Absolute URL of the export server. The request is POSTed to exactly this URL. |

All overloads register `HighchartsServer` as transient. The configuration overload reads the section once at startup and registers the result as a
singleton `IHighchartsServerSettings` (and as `IOptions<HighchartsServerDefaultSettings>`). The parameterless `AddHighchartsServer()` registers only
`HighchartsServer`; you must register your own `IHighchartsServerSettings` then.

## Usage

### Build a chart and serialize it

```csharp
using Adliance.AspNetCore.Buddy.Highcharts;
using Adliance.AspNetCore.Buddy.Highcharts.Extensions;

var chart = new Chart
{
    Options = new Options { Type = "spline", Animation = false, Width = 800, Height = 400 }, // serialized as "chart"
    Title = new Title { Text = "Monthly sales" },
    Credits = new Credits { Enabled = false },
    Legend = new Legend { Enabled = true },
    AxisX = new Axis { Title = new Title { Text = "Month" }, TickInterval = 1 },
    AxisY = new Axis
    {
        Title = new Title { Text = "EUR" },
        Plotlines = [new Plotline { Value = 100, Color = "#ff0000", Width = 2 }],
        Plotbands = [new Plotband { From = 0, To = 50, Color = "rgba(255, 0, 0, 0.1)", Label = new Label { Text = "Low" } }]
    },
    PlotOptions = new PlotOptions
    {
        Series = new PlotOptions.SeriesPlotOptions { Animation = false },
        Spline = new PlotOptions.SplinePlotOptions { Marker = new Marker { Enabled = true, Radius = 3 } }
    },
    Series =
    [
        new Series
        {
            Name = "2025",
            Color = "#2f7ed8",
            Data = [new DataPoint(1, 80), new DataPoint(2, 95), new DataPoint(3, 120, "March")]
        }
    ]
};

string json = chart.ToJson(); // compact; pass Newtonsoft.Json.Formatting.Indented for readable output
// {"chart":{"type":"spline","animation":false,"width":800,"height":400},"title":{"text":"Monthly sales"},...}
```

Properties left `null` are omitted from the JSON, so Highcharts uses its own defaults. In the browser, pass the JSON to
`Highcharts.chart("container", JSON.parse(json))`.

### Render a chart on the export server

```csharp
public class ReportService(HighchartsServer highchartsServer)
{
    public async Task<byte[]> RenderChartAsPng(Chart chart)
    {
        return await highchartsServer.Render(new HighchartsServerParameter
        {
            Chart = chart,     // serialized as "infile"
            Format = "png",    // "png" (default), "jpeg", "pdf" or "svg"; serialized as "type"
            Width = 800,
            Scale = 2
        });
    }
}
```

`Render` returns the raw bytes of the rendered file. It throws `System.Exception` (with status code and response body in the message) if the server
returns a non-success status code.

### Annotations

Annotations need the Highcharts `annotations` module, which the export server has to load explicitly:

```csharp
var chart = new Chart
{
    Series = [new Series { Data = [new DataPoint(1, 10), new DataPoint(2, 20)] }],
    Annotations =
    [
        new Annotation
        {
            Labels = [new Label { Text = "Peak", Point = new Label.LabelPoint(300, 50), Align = "left" }]
        }
    ]
};

var bytes = await highchartsServer.Render(new HighchartsServerParameter
{
    Chart = chart,
    Resources = new HighchartsServerParameter.ResourcesParameter
    {
        Files = "https://cdnjs.cloudflare.com/ajax/libs/highcharts/8.1.0/modules/annotations.js"
    }
});
```

## API overview

Namespace `Adliance.AspNetCore.Buddy.Highcharts`:

Chart options (each class documents the Highcharts option path it maps to):

- `Chart`: root options object (`chart`, `title`, `credits`, `exporting`, `legend`, `tooltip`, `xAxis`, `yAxis`, `plotOptions`, `series`, `annotations`).
- `Options`: the `chart` object (type, size, spacing, zoom, style), with nested `Options.ResetZoomButtonSettings`.
- `Title`, `Credits`, `Position`, `Exporting`, `Legend`, `Tooltip`: the corresponding top-level options.
- `Axis`: `xAxis` / `yAxis` options, with `Plotline` and `Plotband`.
- `Series` and `DataPoint`: series and their data points (always serialized as objects with `x`, `y`, `name`, `marker`).
- `PlotOptions` with `PlotOptions.SeriesPlotOptions` (`plotOptions.series`) and `PlotOptions.SplinePlotOptions` (`plotOptions.spline`).
- `Marker`, `States` / `States.State`, `Theme`, `Style`: shared nested option objects.
- `Annotation`, `Label`, `Label.LabelPoint`: annotation labels (`Label` is also used for axis labels and plot band labels).

Export server:

- `HighchartsServer`: renders a `HighchartsServerParameter` via HTTP POST and returns the file bytes.
- `HighchartsServerParameter` / `HighchartsServerParameter.ResourcesParameter`: the export server request body (`infile`, `type`, `width`, `scale`, `callback`, `resources`).
- `IHighchartsServerSettings` / `HighchartsServerDefaultSettings`: export server URL.
- `HighchartsServerHealthCheck`: ASP.NET Core health check that renders a test PDF.

Namespace `Adliance.AspNetCore.Buddy.Highcharts.Extensions`:

- `ChartExtensions.ToJson(...)`: serializes a `Chart` or `HighchartsServerParameter` with Newtonsoft.Json, ignoring `null` values.
- `BuddyServiceCollectionExtensions.AddHighchartsServer(...)`: DI registration.
- `HealthChecksBuilderExtensions.AddPdfCheck()`: registers `HighchartsServerHealthCheck`.

## Notes

- The classes cover only a small subset of Highcharts options. Anything not modelled here has to be added via a `Render` callback, or by
  post-processing the JSON.
- `Chart.Options` is serialized as `chart`, and `Chart.AxisX` / `Chart.AxisY` are serialized as single objects, so only one X and one Y axis are supported.
- Data points are always serialized as objects. Highcharts only accepts object points up to `turboThreshold` (default 1000) per series, so set
  `Series.TurboThreshold` (e.g. to `0`) for larger series.
- `Label.LabelPoint` has no `xAxis`/`yAxis` index, so Highcharts treats the annotation point's `x`/`y` as chart pixel coordinates, not axis values.
- The default server URL `https://highcharts.adliance.dev` is operated by Adliance. Set `HighchartsServerUrl` to your own export server instance.
- `HighchartsServer.Render` creates a new `HttpClient` per call (default 100 s timeout) and takes no `CancellationToken`.
- `HighchartsServerParameter.Callback` is sent verbatim; it must be a complete JavaScript function such as `function (chart) { ... }`.
- `HighchartsServerParameter.ResourcesParameter.JavaScript` is serialized as `Js` (capital J), while the export server documents `js`, so it may be ignored.
- `AddPdfCheck()` registers the Highcharts export server check despite its name. The check renders an empty 200 px PDF, loading the annotations module
  from cdnjs, and reports unhealthy if the response is smaller than 8000 bytes. It needs `HighchartsServer` registered.
- `Marker.EnabledTreshold` is misspelled in C#, but serialized correctly as `enabledThreshold`. `Marker.Color` is serialized as `marker.color`; Highcharts
  documents the marker fill as `fillColor`.
