# 机器视觉参数计算器

这是一个 WPF 桌面小工具，用于根据机器视觉镜头选型中常见参数自动计算焦距、FOV、工作距离、放大倍率和单像素精度。

## 功能

- 根据像素数和像元尺寸自动计算传感器宽高、长边、短边。
- 支持只输入 FOV 短边，并按传感器比例自动换算 FOV 长边。
- 支持计算焦距 F、视野 FOV、工作距离 WD、放大倍率 M。
- 显示成像倍率、倍率比和单像素精度。
- 像素数和像元尺寸提供常用规格下拉选项，也可以手动输入。

## 运行

```powershell
dotnet run --project .\VisionFormulaCalculator.csproj
```

## 打包

```powershell
dotnet publish .\VisionFormulaCalculator.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -p:DebugSymbols=false -o .\publish\single-exe
```

生成的 `VisionFormulaCalculator.exe` 是 Windows x64 独立单文件运行版，目标电脑一般不需要额外安装 .NET。

## 输入格式

- 像素数：`5472*3648`
- 像元尺寸：`2.4*2.4`，正方形像元也可以只填 `2.4`
- FOV、WD、F 请使用同一种长度单位，例如 `mm`
