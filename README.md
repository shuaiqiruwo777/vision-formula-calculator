# 帅宇牌机器视觉参数计算器

这是一个基于 WPF 的帅宇牌机器视觉参数计算工具，可根据相机、传感器和镜头参数，自动计算焦距、FOV、工作距离、放大倍率及单像素精度。

## 主要功能

- 根据相机型号自动填写分辨率和像元尺寸。
- 根据分辨率或像元尺寸联动筛选可选相机型号。
- 相机目录只保留全局曝光（Global）且使用 GigE PoE 数据接口的型号。
- 当前内置 22 款相机，覆盖约 230W、300W、500W、900W、1200W、2500W 像素规格。
- 分辨率显示时同时标注像素级别，例如 `2448*2048|500W像素`。
- 根据像素数和像元尺寸计算传感器宽高、长边和短边。
- 支持只输入 FOV 短边，并按传感器比例自动换算 FOV 长边。
- 支持计算焦距 F、视野 FOV、工作距离 WD 和放大倍率 M。
- 显示成像倍率、倍率比和单像素精度。
- 分辨率和像元尺寸既可从下拉列表选择，也可手动输入。

## 环境要求

- Windows
- .NET 9 SDK

## 运行

```powershell
dotnet run --project .\VisionFormulaCalculator.csproj
```

## 输入格式

- 分辨率：`2448*2048`
- 像元尺寸：`3.45*3.45`
- 正方形像元也可以只输入一个数值，例如 `3.45`
- FOV、WD、F 应使用同一种长度单位，例如 `mm`

显示内容中的像素说明不会影响计算。例如选择 `2448*2048|500W像素` 时，程序实际使用的分辨率仍为 `2448*2048`。

## 打包

```powershell
dotnet publish .\VisionFormulaCalculator.csproj `
  -c Release `
  -r win-x64 `
  --self-contained true `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:DebugType=None `
  -p:DebugSymbols=false `
  -o .\publish\single-exe
```

生成的 `VisionFormulaCalculator.exe` 是 Windows x64 独立单文件版本，目标电脑通常不需要额外安装 .NET。
