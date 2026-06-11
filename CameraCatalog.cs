namespace VisionFormulaCalculator;

public sealed record CameraSpec(string Model, string Resolution, string PixelSize);

public static class CameraCatalog
{
    public static IReadOnlyList<CameraSpec> All { get; } =
    [
        new("OPT-CC1-M023-GG1-01", "1920*1200", "5.86*5.86"),
        new("OPT-CC1-C023-GG1-01", "1920*1200", "5.86*5.86"),
        new("OPT-CM300-GM-04", "2048*1536", "3.45*3.45"),
        new("OPT-CC300-GM-04", "2048*1536", "3.45*3.45"),
        new("OPT-CC1-M032-GG1-01", "2048*1536", "3.45*3.45"),
        new("OPT-CC1-C032-GG1-01", "2048*1536", "3.45*3.45"),
        new("OPT-CC500-GM-04", "2448*2048", "3.45*3.45"),
        new("OPT-CC1-C050-GG3-01", "2600*2160", "2.5*2.5"),
        new("OPT-CC1-C050-GG1-03", "2448*2048", "3.45*3.45"),
        new("OPT-CC1-C050-GG1-02", "2448*2048", "3.45*3.45"),
        new("OPT-CC1-M050-GG1-11", "2448*2048", "3.45*3.45"),
        new("OPT-CC1-M050-GG3-14", "2448*2048", "3.4*3.4"),
        new("OPT-CC1-C050-GG0-02", "2592*2048", "3.2*3.2"),

        new("OPT-CM900-GM-04", "4096*2160", "3.45*3.45"),
        new("OPT-CC900-GM-04", "4096*2160", "3.45*3.45"),
        new("OPT-CD1-M120-GG3-10", "4096*3072", "3.4*3.4"),
        new("OPT-CC1-C120-GG0-01", "4096*3072", "3.2*3.2"),
        new("OPT-CC1200-GM-16", "4096*3000", "3.45*3.45"),
        new("OPT-CM1200-GM-04", "4096*3000", "3.45*3.45"),
        new("OPT-CC1200-GM-04", "4096*3000", "3.45*3.45"),
        new("OPT-CD1-M250-GG3-10", "5120*5120", "2.5*2.5"),
        new("OPT-CC2500-GM-04", "5120*5120", "2.5*2.5")
    ];
}
