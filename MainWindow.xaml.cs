using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace VisionFormulaCalculator;

public partial class MainWindow : Window
{
    private static readonly string[] AdditionalResolutions =
    [
        "1920*1080",
        "2592*1944",
        "3072*2048",
        "3840*2160",
        "5496*3672",
        "6000*4000"
    ];

    private static readonly string[] AdditionalPixelSizes =
    [
        "2*2",
        "2.74*2.74",
        "2.8*2.8",
        "3.76*3.76"
    ];

    private static readonly IReadOnlyDictionary<string, int> ResolutionPixelLabels =
        new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            ["720*540"] = 40,
            ["1280*1024"] = 130,
            ["1440*1080"] = 160,
            ["1624*1240"] = 200,
            ["1920*1080"] = 200,
            ["1920*1200"] = 230,
            ["2048*1200"] = 250,
            ["2048*1536"] = 300,
            ["2048*2048"] = 400,
            ["2432*2048"] = 500,
            ["2448*2048"] = 500,
            ["2592*1944"] = 500,
            ["2592*2048"] = 500,
            ["2600*2160"] = 500,
            ["3072*2048"] = 600,
            ["3840*2160"] = 800,
            ["3840*2748"] = 1000,
            ["3840*3000"] = 1200,
            ["4000*3000"] = 1200,
            ["4024*3036"] = 1200,
            ["4096*2160"] = 900,
            ["4096*3000"] = 1200,
            ["4096*3072"] = 1200,
            ["5120*5120"] = 2500,
            ["5472*3648"] = 2000,
            ["5496*3672"] = 2000,
            ["6000*4000"] = 2400
        };

    private bool _isReady;
    private bool _isUpdatingCameraSelectors;

    public MainWindow()
    {
        InitializeComponent();
        InitializeCameraSelectors();
        _isReady = true;
        CalculateAndRender();
    }

    private void InputTextChanged(object sender, TextChangedEventArgs e)
    {
        if (!_isReady || _isUpdatingCameraSelectors)
        {
            return;
        }

        if (sender is ComboBox comboBox
            && (comboBox == PixelResolutionComboBox || comboBox == PixelSizeComboBox))
        {
            HandleCameraParameterTextChanged(comboBox);
        }

        CalculateAndRender();
    }

    private void TargetSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isReady)
        {
            CalculateAndRender();
        }
    }

    private void CameraModelSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_isReady || _isUpdatingCameraSelectors)
        {
            return;
        }

        if (CameraModelComboBox.SelectedItem is not string model)
        {
            return;
        }

        CameraSpec? camera = CameraCatalog.All.FirstOrDefault(
            item => string.Equals(item.Model, model, StringComparison.OrdinalIgnoreCase));

        if (camera is null)
        {
            return;
        }

        _isUpdatingCameraSelectors = true;
        try
        {
            SetComboOptions(
                PixelResolutionComboBox,
                GetAllResolutions(),
                camera.Resolution,
                formatResolution: true);
            SetComboOptions(PixelSizeComboBox, GetAllPixelSizes(), camera.PixelSize);
        }
        finally
        {
            _isUpdatingCameraSelectors = false;
        }

        CalculateAndRender();
    }

    private void CameraParameterSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_isReady || _isUpdatingCameraSelectors || sender is not ComboBox comboBox)
        {
            return;
        }

        if (comboBox.SelectedItem is not string selectedValue)
        {
            CalculateAndRender();
            return;
        }

        if (comboBox == PixelResolutionComboBox)
        {
            string? resolution = NormalizeCatalogPair(selectedValue, allowSingleValue: false);
            if (resolution is not null)
            {
                ApplyResolutionFilter(resolution);
            }
        }
        else if (comboBox == PixelSizeComboBox)
        {
            ApplyPixelSizeFilter(selectedValue);
        }

        CalculateAndRender();
    }

    private void SampleButtonClick(object sender, RoutedEventArgs e)
    {
        _isUpdatingCameraSelectors = true;
        try
        {
            InitializeCameraSelectors();
            CameraModelComboBox.SelectedItem = "OPT-CC1-C050-GG1-03";
            SetComboOptions(
                PixelResolutionComboBox,
                GetAllResolutions(),
                "2448*2048",
                formatResolution: true);
            SetComboOptions(PixelSizeComboBox, GetAllPixelSizes(), "3.45*3.45");
            FovLongTextBox.Clear();
            FovShortTextBox.Text = "100";
            WorkingDistanceTextBox.Text = "500";
            FocalLengthTextBox.Clear();
            MagnificationTextBox.Clear();
            TargetComboBox.SelectedIndex = 1;
        }
        finally
        {
            _isUpdatingCameraSelectors = false;
        }

        CalculateAndRender();
    }

    private void ClearButtonClick(object sender, RoutedEventArgs e)
    {
        _isUpdatingCameraSelectors = true;
        try
        {
            InitializeCameraSelectors();
            FovLongTextBox.Clear();
            FovShortTextBox.Clear();
            WorkingDistanceTextBox.Clear();
            FocalLengthTextBox.Clear();
            MagnificationTextBox.Clear();
            TargetComboBox.SelectedIndex = 0;
        }
        finally
        {
            _isUpdatingCameraSelectors = false;
        }

        CalculateAndRender();
    }

    private void InitializeCameraSelectors()
    {
        bool wasUpdating = _isUpdatingCameraSelectors;
        _isUpdatingCameraSelectors = true;
        try
        {
            SetCameraModelOptions(CameraCatalog.All, null);
            SetComboOptions(
                PixelResolutionComboBox,
                GetAllResolutions(),
                null,
                formatResolution: true);
            SetComboOptions(PixelSizeComboBox, GetAllPixelSizes(), null);
        }
        finally
        {
            _isUpdatingCameraSelectors = wasUpdating;
        }
    }

    private static IEnumerable<string> GetAllResolutions()
    {
        return CameraCatalog.All
            .Select(camera => camera.Resolution)
            .Concat(AdditionalResolutions);
    }

    private static IEnumerable<string> GetAllPixelSizes()
    {
        return CameraCatalog.All
            .Select(camera => camera.PixelSize)
            .Concat(AdditionalPixelSizes);
    }

    private void ApplyResolutionFilter(string resolution)
    {
        List<CameraSpec> resolutionMatches = CameraCatalog.All
            .Where(camera => string.Equals(camera.Resolution, resolution, StringComparison.OrdinalIgnoreCase))
            .ToList();

        _isUpdatingCameraSelectors = true;
        try
        {
            List<string> pixelSizes = resolutionMatches
                .Select(camera => camera.PixelSize)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            string? currentPixelSize = NormalizeCatalogPair(PixelSizeComboBox.Text, allowSingleValue: true);
            string? selectedPixelSize = pixelSizes.Count == 1
                ? pixelSizes[0]
                : pixelSizes.FirstOrDefault(value => value == currentPixelSize);

            List<CameraSpec> filteredCameras = selectedPixelSize is null
                ? resolutionMatches
                : resolutionMatches
                    .Where(camera => camera.PixelSize == selectedPixelSize)
                    .ToList();

            string? currentModel = CameraModelComboBox.SelectedItem as string;
            string? selectedModel = filteredCameras.Any(camera => camera.Model == currentModel)
                ? currentModel
                : filteredCameras.Count == 1 ? filteredCameras[0].Model : null;

            SetCameraModelOptions(filteredCameras, selectedModel);
            SetComboOptions(
                PixelSizeComboBox,
                pixelSizes.Count > 0 ? pixelSizes : GetAllPixelSizes(),
                selectedPixelSize);
        }
        finally
        {
            _isUpdatingCameraSelectors = false;
        }
    }

    private void ApplyPixelSizeFilter(string pixelSize)
    {
        List<CameraSpec> pixelSizeMatches = CameraCatalog.All
            .Where(camera => string.Equals(camera.PixelSize, pixelSize, StringComparison.OrdinalIgnoreCase))
            .ToList();

        _isUpdatingCameraSelectors = true;
        try
        {
            List<string> resolutions = pixelSizeMatches
                .Select(camera => camera.Resolution)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            string? currentResolution = NormalizeCatalogPair(
                PixelResolutionComboBox.Text,
                allowSingleValue: false);
            string? selectedResolution = resolutions.Count == 1
                ? resolutions[0]
                : resolutions.FirstOrDefault(value => value == currentResolution);

            List<CameraSpec> filteredCameras = selectedResolution is null
                ? pixelSizeMatches
                : pixelSizeMatches
                    .Where(camera => camera.Resolution == selectedResolution)
                    .ToList();

            string? currentModel = CameraModelComboBox.SelectedItem as string;
            string? selectedModel = filteredCameras.Any(camera => camera.Model == currentModel)
                ? currentModel
                : filteredCameras.Count == 1 ? filteredCameras[0].Model : null;

            SetCameraModelOptions(filteredCameras, selectedModel);
            SetComboOptions(
                PixelResolutionComboBox,
                resolutions.Count > 0 ? resolutions : GetAllResolutions(),
                selectedResolution,
                formatResolution: true);
        }
        finally
        {
            _isUpdatingCameraSelectors = false;
        }
    }

    private void HandleCameraParameterTextChanged(ComboBox comboBox)
    {
        bool isResolution = comboBox == PixelResolutionComboBox;
        string? normalized = NormalizeCatalogPair(
            comboBox.Text,
            allowSingleValue: !isResolution);

        if (string.IsNullOrWhiteSpace(comboBox.Text))
        {
            string? otherValue = isResolution
                ? NormalizeCatalogPair(PixelSizeComboBox.Text, allowSingleValue: true)
                : NormalizeCatalogPair(PixelResolutionComboBox.Text, allowSingleValue: false);

            _isUpdatingCameraSelectors = true;
            try
            {
                SetCameraModelOptions(CameraCatalog.All, null);
                if (isResolution)
                {
                    SetComboOptions(PixelSizeComboBox, GetAllPixelSizes(), otherValue);
                }
                else
                {
                    SetComboOptions(
                        PixelResolutionComboBox,
                        GetAllResolutions(),
                        otherValue,
                        formatResolution: true);
                }
            }
            finally
            {
                _isUpdatingCameraSelectors = false;
            }

            return;
        }

        if (CameraModelComboBox.SelectedItem is string selectedModel)
        {
            CameraSpec? camera = CameraCatalog.All.FirstOrDefault(item => item.Model == selectedModel);
            string? expected = isResolution ? camera?.Resolution : camera?.PixelSize;

            if (!string.Equals(normalized, expected, StringComparison.OrdinalIgnoreCase))
            {
                CameraModelComboBox.SelectedIndex = -1;
            }
        }

        if (comboBox.SelectedItem is null && normalized is not null)
        {
            if (isResolution && CameraCatalog.All.Any(camera => camera.Resolution == normalized))
            {
                ApplyResolutionFilter(normalized);
            }
            else if (!isResolution && CameraCatalog.All.Any(camera => camera.PixelSize == normalized))
            {
                ApplyPixelSizeFilter(normalized);
            }
        }
    }

    private void SetCameraModelOptions(IEnumerable<CameraSpec> cameras, string? selectedModel)
    {
        List<string> models = cameras
            .Select(camera => camera.Model)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(model => model, StringComparer.OrdinalIgnoreCase)
            .ToList();

        CameraModelComboBox.ItemsSource = models;
        CameraModelComboBox.SelectedItem = selectedModel is not null && models.Contains(selectedModel)
            ? selectedModel
            : null;
    }

    private static void SetComboOptions(
        ComboBox comboBox,
        IEnumerable<string> values,
        string? selectedValue,
        bool formatResolution = false)
    {
        List<string> rawOptions = values
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(value => value, StringComparer.OrdinalIgnoreCase)
            .ToList();

        List<string> displayOptions = formatResolution
            ? rawOptions.Select(FormatResolutionDisplay).ToList()
            : rawOptions;

        comboBox.ItemsSource = displayOptions;
        string? matchingValue = selectedValue is null
            ? null
            : rawOptions.FirstOrDefault(value => string.Equals(
                value,
                selectedValue,
                StringComparison.OrdinalIgnoreCase));

        string? matchingDisplay = matchingValue is null
            ? null
            : formatResolution ? FormatResolutionDisplay(matchingValue) : matchingValue;

        comboBox.SelectedItem = matchingDisplay;
        comboBox.Text = matchingDisplay ?? string.Empty;
    }

    private static string FormatResolutionDisplay(string resolution)
    {
        if (!ResolutionPixelLabels.TryGetValue(resolution, out int tenThousandPixels))
        {
            string[] parts = resolution.Split('*');
            if (parts.Length == 2
                && int.TryParse(parts[0], out int width)
                && int.TryParse(parts[1], out int height))
            {
                double rawValue = width * (double)height / 10000;
                tenThousandPixels = (int)(Math.Round(
                    rawValue / 10,
                    MidpointRounding.AwayFromZero) * 10);
            }
        }

        return tenThousandPixels > 0
            ? $"{resolution}|{tenThousandPixels}W像素"
            : resolution;
    }

    private static string? NormalizeCatalogPair(string raw, bool allowSingleValue)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return null;
        }

        string normalized = raw.Split('|', 2)[0]
            .Trim()
            .Replace('×', '*')
            .Replace('＊', '*')
            .Replace('X', 'x')
            .Replace('，', ',')
            .Replace('；', ';');

        string[] parts = Regex
            .Split(normalized, @"[x\*\/\\,;\s]+")
            .Where(part => !string.IsNullOrWhiteSpace(part))
            .ToArray();

        if (parts.Length == 1 && allowSingleValue)
        {
            parts = [parts[0], parts[0]];
        }

        if (parts.Length != 2
            || !TryReadPositiveDouble(parts[0], out double first)
            || !TryReadPositiveDouble(parts[1], out double second))
        {
            return null;
        }

        return $"{FormatNumber(first)}*{FormatNumber(second)}";
    }

    private void CalculateAndRender()
    {
        List<string> errors = [];
        InputValues input = ReadInputs(errors);

        if (errors.Count > 0)
        {
            StatusTextBlock.Foreground = new SolidColorBrush(Color.FromRgb(214, 69, 69));
            StatusTextBlock.Text = string.Join("；", errors);
            PrimaryResultTextBlock.Text = "请修正输入";
            AllResultsTextBox.Text = "输入只能是大于 0 的数字。";
            return;
        }

        CalculationResult result = Solve(input);
        List<string> warnings = FindConsistencyWarnings(result);

        RenderStatus(input, warnings);
        RenderPrimaryResult(input, result);
        RenderAllResults(input, result, warnings);
    }

    private InputValues ReadInputs(List<string> errors)
    {
        PairEntry pixelResolution = ReadPositivePair(
            PixelResolutionComboBox,
            "像素数",
            errors,
            allowSingleValue: false,
            requireInteger: true);

        PairEntry pixelSize = ReadPositivePair(
            PixelSizeComboBox,
            "像元尺寸",
            errors,
            allowSingleValue: true,
            requireInteger: false);

        SensorDimensions? sensor = BuildSensorDimensions(pixelResolution, pixelSize);

        return new InputValues(
            pixelResolution,
            pixelSize,
            sensor,
            ReadPositiveNumber(FovLongTextBox, "FOV 长边", errors),
            ReadPositiveNumber(FovShortTextBox, "FOV 短边", errors),
            ReadPositiveNumber(WorkingDistanceTextBox, "工作距离 WD", errors),
            ReadPositiveNumber(FocalLengthTextBox, "焦距 F", errors),
            ReadPositiveNumber(MagnificationTextBox, "放大倍率 M", errors));
    }

    private static SensorDimensions? BuildSensorDimensions(PairEntry pixelResolution, PairEntry pixelSize)
    {
        if (pixelResolution.Value is null || pixelSize.Value is null)
        {
            return null;
        }

        double widthMm = pixelResolution.Value.First * pixelSize.Value.First / 1000;
        double heightMm = pixelResolution.Value.Second * pixelSize.Value.Second / 1000;

        return new SensorDimensions(widthMm, heightMm);
    }

    private static PairEntry ReadPositivePair(
        ComboBox comboBox,
        string label,
        List<string> errors,
        bool allowSingleValue,
        bool requireInteger)
    {
        string raw = comboBox.Text.Split('|', 2)[0].Trim();

        if (string.IsNullOrWhiteSpace(raw))
        {
            return new PairEntry(null, false);
        }

        string normalized = raw
            .Replace('×', '*')
            .Replace('＊', '*')
            .Replace('X', 'x')
            .Replace('，', ',')
            .Replace('；', ';');

        string[] parts = Regex
            .Split(normalized, @"[x\*\/\\,;\s]+")
            .Where(part => !string.IsNullOrWhiteSpace(part))
            .ToArray();

        if (parts.Length == 1 && allowSingleValue)
        {
            parts = [parts[0], parts[0]];
        }

        if (parts.Length != 2)
        {
            errors.Add($"{label} 请按 宽*高 输入，例如 5472*3648 或 2.4*2.4");
            return new PairEntry(null, true);
        }

        if (!TryReadPositiveDouble(parts[0], out double first)
            || !TryReadPositiveDouble(parts[1], out double second))
        {
            errors.Add($"{label} 必须是大于 0 的数字");
            return new PairEntry(null, true);
        }

        if (requireInteger && (!IsWholeNumber(first) || !IsWholeNumber(second)))
        {
            errors.Add($"{label} 必须是整数像素，例如 5472*3648");
            return new PairEntry(null, true);
        }

        return new PairEntry(new DimensionPair(first, second), true);
    }

    private static NumberEntry ReadPositiveNumber(TextBox textBox, string label, List<string> errors)
    {
        string raw = textBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(raw))
        {
            return new NumberEntry(null, false);
        }

        if (!TryReadPositiveDouble(raw, out double value))
        {
            errors.Add($"{label} 必须是大于 0 的数字");
            return new NumberEntry(null, true);
        }

        return new NumberEntry(value, true);
    }

    private static bool TryReadPositiveDouble(string raw, out double value)
    {
        string normalized = raw.Trim()
            .Replace('，', ',')
            .Replace('。', '.')
            .Replace('．', '.');

        if (normalized.Contains(',') && !normalized.Contains('.'))
        {
            normalized = normalized.Replace(',', '.');
        }
        else
        {
            normalized = normalized.Replace(",", string.Empty);
        }

        bool parsed = double.TryParse(
            normalized,
            NumberStyles.Float,
            CultureInfo.CurrentCulture,
            out value);

        if (!parsed)
        {
            parsed = double.TryParse(
                normalized,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out value);
        }

        return parsed && double.IsFinite(value) && value > 0;
    }

    private static bool IsWholeNumber(double value)
    {
        return Math.Abs(value - Math.Round(value)) < 0.000001;
    }

    private static CalculationResult Solve(InputValues input)
    {
        SensorDimensions? sensor = input.Sensor;
        double? hLong = sensor?.LongSideMm;
        double? hShort = sensor?.ShortSideMm;
        double? fovLong = input.FovLong.Value;
        double? fovShort = input.FovShort.Value;
        double? wd = input.Wd.Value;
        double? focalLength = input.FocalLength.Value;
        double? magnification = input.Magnification.Value;

        for (int i = 0; i < 10; i++)
        {
            bool changed = false;

            if (hLong.HasValue && hShort.HasValue)
            {
                double aspectRatio = hLong.Value / hShort.Value;

                if (!fovLong.HasValue && fovShort.HasValue)
                {
                    fovLong = fovShort.Value * aspectRatio;
                    changed = true;
                }

                if (!fovShort.HasValue && fovLong.HasValue)
                {
                    fovShort = fovLong.Value / aspectRatio;
                    changed = true;
                }
            }

            if (!fovLong.HasValue && wd.HasValue && hLong.HasValue && focalLength.HasValue)
            {
                fovLong = wd.Value * hLong.Value / focalLength.Value;
                changed = true;
            }

            if (!fovLong.HasValue && hLong.HasValue && magnification.HasValue)
            {
                fovLong = hLong.Value / magnification.Value;
                changed = true;
            }

            if (!fovShort.HasValue && wd.HasValue && hShort.HasValue && focalLength.HasValue)
            {
                fovShort = wd.Value * hShort.Value / focalLength.Value;
                changed = true;
            }

            if (!fovShort.HasValue && hShort.HasValue && magnification.HasValue)
            {
                fovShort = hShort.Value / magnification.Value;
                changed = true;
            }

            if (!wd.HasValue && focalLength.HasValue && magnification.HasValue)
            {
                wd = focalLength.Value / magnification.Value;
                changed = true;
            }

            if (!wd.HasValue && focalLength.HasValue && fovLong.HasValue && hLong.HasValue)
            {
                wd = focalLength.Value * fovLong.Value / hLong.Value;
                changed = true;
            }

            if (!wd.HasValue && focalLength.HasValue && fovShort.HasValue && hShort.HasValue)
            {
                wd = focalLength.Value * fovShort.Value / hShort.Value;
                changed = true;
            }

            if (!focalLength.HasValue && wd.HasValue && magnification.HasValue)
            {
                focalLength = wd.Value * magnification.Value;
                changed = true;
            }

            if (!focalLength.HasValue && wd.HasValue && hLong.HasValue && fovLong.HasValue)
            {
                focalLength = wd.Value * hLong.Value / fovLong.Value;
                changed = true;
            }

            if (!focalLength.HasValue && wd.HasValue && hShort.HasValue && fovShort.HasValue)
            {
                focalLength = wd.Value * hShort.Value / fovShort.Value;
                changed = true;
            }

            if (!magnification.HasValue && hLong.HasValue && fovLong.HasValue)
            {
                magnification = hLong.Value / fovLong.Value;
                changed = true;
            }

            if (!magnification.HasValue && hShort.HasValue && fovShort.HasValue)
            {
                magnification = hShort.Value / fovShort.Value;
                changed = true;
            }

            if (!magnification.HasValue && focalLength.HasValue && wd.HasValue)
            {
                magnification = focalLength.Value / wd.Value;
                changed = true;
            }

            if (!changed)
            {
                break;
            }
        }

        return new CalculationResult(sensor, fovLong, fovShort, wd, focalLength, magnification);
    }

    private static List<string> FindConsistencyWarnings(CalculationResult result)
    {
        List<string> warnings = [];
        SensorDimensions? sensor = result.Sensor;

        if (sensor is not null)
        {
            AddWarningIfDifferent(
                warnings,
                result.FovLong,
                result.FovShort * sensor.LongSideMm,
                sensor.ShortSideMm,
                "FOV 长边应按传感器比例由短边换算");

            AddWarningIfDifferent(
                warnings,
                result.Magnification,
                sensor.ShortSideMm,
                result.FovShort,
                "M 应等于 传感器短边 / FOV短边");

            AddWarningIfDifferent(
                warnings,
                result.Magnification,
                sensor.LongSideMm,
                result.FovLong,
                "M 应等于 传感器长边 / FOV长边");

            AddWarningIfDifferent(
                warnings,
                result.FocalLength,
                result.Wd * sensor.ShortSideMm,
                result.FovShort,
                "F 应等于 WD * 传感器短边 / FOV短边");

            AddWarningIfDifferent(
                warnings,
                result.FocalLength,
                result.Wd * sensor.LongSideMm,
                result.FovLong,
                "F 应等于 WD * 传感器长边 / FOV长边");
        }

        AddWarningIfDifferent(
            warnings,
            result.Magnification,
            result.FocalLength,
            result.Wd,
            "M 应等于 F / WD");

        return warnings;
    }

    private static void AddWarningIfDifferent(
        List<string> warnings,
        double? actual,
        double? numerator,
        double? denominator,
        string message)
    {
        if (!actual.HasValue || !numerator.HasValue || !denominator.HasValue)
        {
            return;
        }

        double expected = numerator.Value / denominator.Value;
        double tolerance = Math.Max(1, Math.Abs(expected)) * 0.000001;

        if (Math.Abs(actual.Value - expected) > tolerance)
        {
            warnings.Add($"{message}，当前数据不一致");
        }
    }

    private void RenderStatus(InputValues input, List<string> warnings)
    {
        int count = input.CountProvided();

        if (warnings.Count > 0)
        {
            StatusTextBlock.Foreground = new SolidColorBrush(Color.FromRgb(183, 121, 31));
            StatusTextBlock.Text = string.Join("；", warnings);
            return;
        }

        StatusTextBlock.Foreground = new SolidColorBrush(Color.FromRgb(47, 125, 116));

        if (count == 0)
        {
            StatusTextBlock.Text = "等待输入：例如填写 5472*3648、2.4*2.4、FOV短边、WD，就能求焦距 F。";
        }
        else if (input.PixelResolution.IsProvided != input.PixelSize.IsProvided)
        {
            StatusTextBlock.Text = "已读取部分输入；要计算传感器长短边，需要同时填写像素数和像元尺寸。";
        }
        else
        {
            StatusTextBlock.Text = "已根据当前输入自动计算；只填 FOV 短边时，会按传感器比例补出 FOV 长边。";
        }
    }

    private void RenderPrimaryResult(InputValues input, CalculationResult result)
    {
        string? targetKey = GetSelectedTargetKey();

        if (targetKey is null)
        {
            targetKey = FindFirstCalculatedValue(input, result);
        }

        PrimaryResultTextBlock.Text = targetKey is null
            ? "请输入更多数据"
            : GetPrimaryResultText(result, targetKey);
    }

    private static string GetPrimaryResultText(CalculationResult result, string key)
    {
        if (key == "SENSOR")
        {
            return result.Sensor is null
                ? "数据不足，无法计算传感器尺寸"
                : $"传感器长边 = {FormatNumber(result.Sensor.LongSideMm)} mm，短边 = {FormatNumber(result.Sensor.ShortSideMm)} mm";
        }

        double? value = GetValue(result, key);

        return value.HasValue
            ? $"{GetDisplayName(key)} = {FormatNumber(value.Value)}"
            : $"数据不足，无法计算 {GetDisplayName(key)}";
    }

    private void RenderAllResults(InputValues input, CalculationResult result, List<string> warnings)
    {
        StringBuilder builder = new();

        builder.AppendLine("传感器");
        builder.AppendLine($"相机型号     = {CameraModelComboBox.SelectedItem as string ?? "--"}");
        builder.AppendLine($"像素数       = {FormatPair(input.PixelResolution.Value)}  {GetSource(input.PixelResolution)}");
        builder.AppendLine($"像元尺寸(um) = {FormatPair(input.PixelSize.Value)}  {GetSource(input.PixelSize)}");

        if (result.Sensor is null)
        {
            builder.AppendLine("传感器宽/高  = --");
            builder.AppendLine("传感器长/短  = --");
        }
        else
        {
            builder.AppendLine($"传感器宽/高  = {FormatNumber(result.Sensor.WidthMm)} / {FormatNumber(result.Sensor.HeightMm)} mm");
            builder.AppendLine($"传感器长/短  = {FormatNumber(result.Sensor.LongSideMm)} / {FormatNumber(result.Sensor.ShortSideMm)} mm");
            builder.AppendLine($"长短边比例   = {FormatNumber(result.Sensor.AspectRatio)}");
        }

        builder.AppendLine();
        builder.AppendLine("当前结果");
        builder.AppendLine($"FOV长边 = {FormatValue(result.FovLong)}  {GetSource(input.FovLong)}");
        builder.AppendLine($"FOV短边 = {FormatValue(result.FovShort)}  {GetSource(input.FovShort)}");
        builder.AppendLine($"WD      = {FormatValue(result.Wd)}  {GetSource(input.Wd)}");
        builder.AppendLine($"F       = {FormatValue(result.FocalLength)}  {GetSource(input.FocalLength)}");
        builder.AppendLine($"M       = {FormatValue(result.Magnification)}X  {GetSource(input.Magnification)}");
        builder.AppendLine($"倍率比   = {FormatMagnificationRatio(result.Magnification)}");
        builder.AppendLine($"精度长边 = {FormatPixelAccuracy(result.FovLong, input.PixelResolution.Value?.LongSide)}");
        builder.AppendLine($"精度短边 = {FormatPixelAccuracy(result.FovShort, input.PixelResolution.Value?.ShortSide)}");

        builder.AppendLine();
        builder.AppendLine("计算关系");
        builder.AppendLine("传感器尺寸(mm) = 像素数 * 像元尺寸(um) / 1000");
        builder.AppendLine("F       = WD * 传感器短边 / FOV短边");
        builder.AppendLine("F       = WD * 传感器长边 / FOV长边");
        builder.AppendLine("FOV长边 = FOV短边 * 传感器长边 / 传感器短边");
        builder.AppendLine("M       = 传感器尺寸 / FOV = F / WD");
        builder.AppendLine("单像素精度 = FOV / 对应方向像素数");

        if (warnings.Count > 0)
        {
            builder.AppendLine();
            builder.AppendLine("提示");
            foreach (string warning in warnings)
            {
                builder.AppendLine($"- {warning}");
            }
        }

        AllResultsTextBox.Text = builder.ToString();
    }

    private static string? FindFirstCalculatedValue(InputValues input, CalculationResult result)
    {
        foreach (string key in new[] { "F", "FOV_SHORT", "FOV_LONG", "WD", "M", "SENSOR" })
        {
            if (key == "SENSOR")
            {
                if (result.Sensor is not null)
                {
                    return key;
                }

                continue;
            }

            if (!IsProvided(input, key) && GetValue(result, key).HasValue)
            {
                return key;
            }
        }

        return null;
    }

    private string? GetSelectedTargetKey()
    {
        return TargetComboBox.SelectedIndex switch
        {
            1 => "F",
            2 => "FOV_LONG",
            3 => "FOV_SHORT",
            4 => "WD",
            5 => "M",
            6 => "SENSOR",
            _ => null
        };
    }

    private static bool IsProvided(InputValues input, string key)
    {
        return key switch
        {
            "FOV_LONG" => input.FovLong.IsProvided,
            "FOV_SHORT" => input.FovShort.IsProvided,
            "WD" => input.Wd.IsProvided,
            "F" => input.FocalLength.IsProvided,
            "M" => input.Magnification.IsProvided,
            _ => false
        };
    }

    private static double? GetValue(CalculationResult result, string key)
    {
        return key switch
        {
            "FOV_LONG" => result.FovLong,
            "FOV_SHORT" => result.FovShort,
            "WD" => result.Wd,
            "F" => result.FocalLength,
            "M" => result.Magnification,
            _ => null
        };
    }

    private static string GetDisplayName(string key)
    {
        return key switch
        {
            "FOV_LONG" => "FOV 长边",
            "FOV_SHORT" => "FOV 短边",
            "WD" => "工作距离 WD",
            "F" => "焦距 F",
            "M" => "放大倍率 M",
            "SENSOR" => "传感器长短边",
            _ => key
        };
    }

    private static string GetSource(NumberEntry input)
    {
        return input.IsProvided ? "(输入)" : "(计算/待补充)";
    }

    private static string GetSource(PairEntry input)
    {
        return input.IsProvided ? "(输入)" : "(待补充)";
    }

    private static string FormatValue(double? value)
    {
        return value.HasValue ? FormatNumber(value.Value) : "--";
    }

    private static string FormatPair(DimensionPair? value)
    {
        return value is null
            ? "--"
            : $"{FormatNumber(value.First)} * {FormatNumber(value.Second)}";
    }

    private static string FormatPixelAccuracy(double? fov, double? pixelCount)
    {
        if (!fov.HasValue || !pixelCount.HasValue)
        {
            return "--";
        }

        double mmPerPixel = fov.Value / pixelCount.Value;
        double umPerPixel = mmPerPixel * 1000;

        return $"{FormatNumber(mmPerPixel)} mm/px ({FormatNumber(umPerPixel)} um/px)";
    }

    private static string FormatMagnificationRatio(double? magnification)
    {
        if (!magnification.HasValue)
        {
            return "--";
        }

        if (Math.Abs(magnification.Value - 1) < 0.000001)
        {
            return "1:1";
        }

        return magnification.Value > 1
            ? $"{FormatNumber(magnification.Value)}:1"
            : $"1:{FormatNumber(1 / magnification.Value)}";
    }

    private static string FormatNumber(double value)
    {
        return value.ToString("0.######", CultureInfo.InvariantCulture);
    }
}

public sealed record NumberEntry(double? Value, bool IsProvided);

public sealed record PairEntry(DimensionPair? Value, bool IsProvided);

public sealed record DimensionPair(double First, double Second)
{
    public double LongSide => Math.Max(First, Second);

    public double ShortSide => Math.Min(First, Second);
}

public sealed record SensorDimensions(double WidthMm, double HeightMm)
{
    public double LongSideMm => Math.Max(WidthMm, HeightMm);

    public double ShortSideMm => Math.Min(WidthMm, HeightMm);

    public double AspectRatio => LongSideMm / ShortSideMm;
}

public sealed record InputValues(
    PairEntry PixelResolution,
    PairEntry PixelSize,
    SensorDimensions? Sensor,
    NumberEntry FovLong,
    NumberEntry FovShort,
    NumberEntry Wd,
    NumberEntry FocalLength,
    NumberEntry Magnification)
{
    public int CountProvided()
    {
        int count = 0;

        if (PixelResolution.IsProvided)
        {
            count++;
        }

        if (PixelSize.IsProvided)
        {
            count++;
        }

        if (FovLong.IsProvided)
        {
            count++;
        }

        if (FovShort.IsProvided)
        {
            count++;
        }

        if (Wd.IsProvided)
        {
            count++;
        }

        if (FocalLength.IsProvided)
        {
            count++;
        }

        if (Magnification.IsProvided)
        {
            count++;
        }

        return count;
    }
}

public sealed record CalculationResult(
    SensorDimensions? Sensor,
    double? FovLong,
    double? FovShort,
    double? Wd,
    double? FocalLength,
    double? Magnification);
