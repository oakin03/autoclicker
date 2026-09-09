using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using AutoClicker.Models;
using AutoClicker.Services;
using AutoClicker.Services.Platform;
using AutoClicker.Views;

namespace AutoClicker;

public partial class MainWindow : Window
{
    private readonly ObservableCollection<ClickPoint> _points = new();
    private readonly List<MarkerWindow> _markers = new();
    private readonly PlanService _planService = new();
    private readonly SettingsService _settingsService = new();
    private readonly IPlatformInputService _platformInput;
    private readonly ClickEngine _clickEngine;
    private readonly GlobalHotkeyMonitor _hotkeyMonitor;

    private readonly ListBox _pointList;
    private readonly Button _addButton;
    private readonly Button _removeButton;
    private readonly Button _saveButton;
    private readonly Button _openButton;
    private readonly Button _startStopButton;
    private readonly Button _changeHotkeyButton;
    private readonly Button _detailsButton;
    private readonly Button _turkishLanguageButton;
    private readonly Button _englishLanguageButton;
    private readonly CheckBox _unlimitedCheck;
    private readonly NumericUpDown _repeatBox;
    private readonly TextBlock _statusText;
    private readonly TextBlock _platformText;
    private readonly TextBlock _platformStatusText;
    private readonly TextBlock _planNameText;
    private readonly TextBlock _pointCountText;
    private readonly TextBlock _hotkeyText;
    private readonly Avalonia.Controls.Shapes.Ellipse _statusDot;
    private readonly Avalonia.Controls.Shapes.Ellipse _platformDot;

    private MarkerWindow? _pendingMarker;
    private string? _currentPlanPath;
    private Key _currentHotkey = Key.F6;
    private bool _isMainActive = true;
    private bool _isRunning;

    public MainWindow()
    {
        AvaloniaXamlLoader.Load(this);

        var savedLanguage = _settingsService.LoadLanguage();
        LocalizationService.SetLanguage(savedLanguage ?? LocalizationService.DetectSystemLanguage());

        _pointList = this.FindControl<ListBox>("PointList")!;
        _addButton = this.FindControl<Button>("AddButton")!;
        _removeButton = this.FindControl<Button>("RemoveButton")!;
        _saveButton = this.FindControl<Button>("SaveButton")!;
        _openButton = this.FindControl<Button>("OpenButton")!;
        _startStopButton = this.FindControl<Button>("StartStopButton")!;
        _changeHotkeyButton = this.FindControl<Button>("ChangeHotkeyButton")!;
        _detailsButton = this.FindControl<Button>("DetailsButton")!;
        _turkishLanguageButton = this.FindControl<Button>("TurkishLanguageButton")!;
        _englishLanguageButton = this.FindControl<Button>("EnglishLanguageButton")!;
        _unlimitedCheck = this.FindControl<CheckBox>("UnlimitedCheck")!;
        _repeatBox = this.FindControl<NumericUpDown>("RepeatBox")!;
        _statusText = this.FindControl<TextBlock>("StatusText")!;
        _platformText = this.FindControl<TextBlock>("PlatformText")!;
        _platformStatusText = this.FindControl<TextBlock>("PlatformStatusText")!;
        _planNameText = this.FindControl<TextBlock>("PlanNameText")!;
        _pointCountText = this.FindControl<TextBlock>("PointCountText")!;
        _hotkeyText = this.FindControl<TextBlock>("HotkeyText")!;
        _statusDot = this.FindControl<Avalonia.Controls.Shapes.Ellipse>("StatusDot")!;
        _platformDot = this.FindControl<Avalonia.Controls.Shapes.Ellipse>("PlatformDot")!;

        _pointList.ItemsSource = _points;

        _platformInput = PlatformInputFactory.Create();
        _clickEngine = new ClickEngine(_platformInput);
        _hotkeyMonitor = new GlobalHotkeyMonitor(_platformInput);

        var savedHotkey = _settingsService.LoadHotkey();
        _currentHotkey = _platformInput.SupportsKey(savedHotkey) ? savedHotkey : Key.F6;
        _hotkeyMonitor.SetHotkey(_currentHotkey);
        UpdateHotkeyUi();

        _hotkeyMonitor.ToggleRequested += (_, _) => Dispatcher.UIThread.Post(async () => await ToggleClickingAsync());

        _platformText.Text = _platformInput.PlatformName;
        RefreshPlatformStatus();
        ApplyLanguage();

        _addButton.Click += async (_, _) => await AddOrConfirmPointAsync();
        _removeButton.Click += (_, _) => RemoveSelectedPoint();
        _saveButton.Click += async (_, _) => await SavePlanAsync();
        _openButton.Click += async (_, _) => await OpenPlanAsync();
        _startStopButton.Click += async (_, _) => await ToggleClickingAsync();
        _changeHotkeyButton.Click += async (_, _) => await ChangeHotkeyAsync();
        _detailsButton.Click += async (_, _) => await ShowSafetyDetailsAsync();
        _turkishLanguageButton.Click += (_, _) => ChangeLanguage(AppLanguage.Turkish);
        _englishLanguageButton.Click += (_, _) => ChangeLanguage(AppLanguage.English);
        _pointList.DoubleTapped += async (_, _) => await EditSelectedPointAsync();
        _unlimitedCheck.IsCheckedChanged += (_, _) => _repeatBox.IsEnabled = _unlimitedCheck.IsChecked != true;

        Activated += (_, _) =>
        {
            _isMainActive = true;
            UpdateMarkerVisibility();
            RefreshPlatformStatus();
        };
        Deactivated += (_, _) =>
        {
            _isMainActive = false;
            // Marker'a tıklanırken owner pencerenin deactivation olayı önce gelebilir.
            // Bir sonraki UI turunda marker aktif/dragging durumunu kontrol ediyoruz.
            Dispatcher.UIThread.Post(UpdateMarkerVisibility, DispatcherPriority.Background);
        };
        PropertyChanged += (_, e) =>
        {
            if (e.Property == WindowStateProperty)
                UpdateMarkerVisibility();
        };
        Opened += async (_, _) => await TryAutoLoadLastPlanAsync();
        Closed += (_, _) => Cleanup();
    }

    private async Task AddOrConfirmPointAsync()
    {
        if (_isRunning) return;

        if (_pendingMarker is null)
        {
            if (_points.Count >= AppLimits.MaxPoints)
            {
                await MessageWindow.ShowAsync(this, LocalizationService.T("message.limit.title"), LocalizationService.T("message.limit.points", AppLimits.MaxPoints));
                return;
            }

            var initial = new PixelPoint(
                Math.Clamp(Position.X + (int)(Bounds.Width / 2), 0, AppLimits.MaxCoordinate),
                Math.Clamp(Position.Y + (int)(Bounds.Height / 2), 0, AppLimits.MaxCoordinate));

            _pendingMarker = new MarkerWindow(_points.Count + 1, initial);
            _pendingMarker.TargetChanged += PendingMarker_TargetChanged;
            _pendingMarker.DragStateChanged += Marker_DragStateChanged;
            _pendingMarker.Show(this);
            _addButton.Content = LocalizationService.T("main.confirm");
            _removeButton.IsEnabled = false;
            UpdateMarkerVisibility();
            return;
        }

        var marker = _pendingMarker;
        var target = ClampTarget(marker.GetTargetPoint());
        marker.SetTargetPoint(target);

        var dialog = new DelayInputWindow();
        var accepted = await dialog.ShowDialog<bool>(this);
        if (accepted)
        {
            var point = new ClickPoint
            {
                Number = _points.Count + 1,
                X = target.X,
                Y = target.Y,
                DelayValue = dialog.DelayValue,
                DelayUnit = dialog.DelayUnit
            };

            // Modal delay dialog can temporarily hide/reactivate the marker on some
            // window managers. Re-apply the exact user-selected target after the dialog
            // so the marker does not drift by a few physical pixels.
            marker.SetTargetPoint(target);

            _points.Add(point);
            _markers.Add(marker);
            marker.TargetChanged -= PendingMarker_TargetChanged;
            marker.TargetChanged += (_, p) => Marker_TargetChanged(marker, point, p);
        }
        else
        {
            marker.Close();
        }

        marker.DragStateChanged -= Marker_DragStateChanged;
        marker.DragStateChanged += Marker_DragStateChanged;
        _pendingMarker = null;
        _addButton.Content = LocalizationService.T("main.add");
        _removeButton.IsEnabled = true;
        UpdatePointCount();
        UpdateMarkerVisibility();

        // If a marker was accepted, Show/Hide around the modal delay dialog may complete
        // after this method resumes. Re-lock it after that window-manager cycle.
        if (accepted)
            marker.ReapplyTargetPosition();
    }

    private void PendingMarker_TargetChanged(object? sender, PixelPoint target)
    {
        if (sender is not MarkerWindow marker) return;
        var clamped = ClampTarget(target);
        if (!clamped.Equals(target))
            marker.SetTargetPoint(clamped);
    }

    private void Marker_TargetChanged(MarkerWindow marker, ClickPoint point, PixelPoint target)
    {
        if (_isRunning) return;
        var clamped = ClampTarget(target);
        if (!clamped.Equals(target))
            marker.SetTargetPoint(clamped);
        point.X = clamped.X;
        point.Y = clamped.Y;
    }

    private void Marker_DragStateChanged(object? sender, EventArgs e) =>
        Dispatcher.UIThread.Post(UpdateMarkerVisibility, DispatcherPriority.Background);

    private void RemoveSelectedPoint()
    {
        if (_isRunning || _pendingMarker is not null) return;
        var index = _pointList.SelectedIndex;
        if (index < 0 || index >= _points.Count) return;

        _markers[index].Close();
        _markers.RemoveAt(index);
        _points.RemoveAt(index);
        Renumber();
        UpdatePointCount();
    }

    private async Task EditSelectedPointAsync()
    {
        if (_isRunning || _pendingMarker is not null) return;
        if (_pointList.SelectedItem is not ClickPoint point) return;

        var dialog = new PointEditWindow(point);
        if (!await dialog.ShowDialog<bool>(this)) return;

        point.X = dialog.XValue;
        point.Y = dialog.YValue;
        point.DelayValue = dialog.DelayValue;
        point.DelayUnit = dialog.DelayUnit;
        var index = _points.IndexOf(point);
        if (index >= 0)
            _markers[index].SetTargetPoint(new PixelPoint(point.X, point.Y));
    }

    private async Task ChangeHotkeyAsync()
    {
        if (_isRunning) return;

        _hotkeyMonitor.Suspend();
        try
        {
            var dialog = new HotkeyCaptureWindow(_platformInput.SupportsKey);
            var accepted = await dialog.ShowDialog<bool>(this);
            if (!accepted || dialog.SelectedKey is not Key selected)
                return;

            _currentHotkey = selected;
            _hotkeyMonitor.SetHotkey(selected);
            try
            {
                _settingsService.SaveHotkey(selected);
            }
            catch (Exception ex)
            {
                await MessageWindow.ShowAsync(this, LocalizationService.T("message.settings.save.failed"), ex.Message);
            }
            UpdateHotkeyUi();
        }
        finally
        {
            _hotkeyMonitor.Resume();
        }
    }

    private async Task ShowSafetyDetailsAsync()
    {
        var dialog = new SafetyDetailsWindow();
        await dialog.ShowDialog(this);
    }

    private async Task SavePlanAsync()
    {
        if (_isRunning) return;

        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = LocalizationService.T("picker.save.title"),
            SuggestedFileName = string.IsNullOrWhiteSpace(_currentPlanPath) ? "plan.acplan" : Path.GetFileName(_currentPlanPath),
            DefaultExtension = "acplan",
            ShowOverwritePrompt = true,
            FileTypeChoices = new[]
            {
                new FilePickerFileType(LocalizationService.T("picker.plan.type")) { Patterns = new[] { "*.acplan" } },
                new FilePickerFileType(LocalizationService.T("picker.json.type")) { Patterns = new[] { "*.json" } }
            }
        });

        if (file is null) return;
        var path = file.TryGetLocalPath();
        if (string.IsNullOrWhiteSpace(path))
        {
            await MessageWindow.ShowAsync(this, LocalizationService.T("message.save.path.title"), LocalizationService.T("message.save.path"));
            return;
        }

        try
        {
            await _planService.SaveAsync(path, BuildPlanSnapshot());
            _currentPlanPath = path;
            UpdatePlanName();
            await MessageWindow.ShowAsync(this, LocalizationService.T("message.saved.title"), LocalizationService.T("message.saved.body"));
        }
        catch (Exception ex)
        {
            await MessageWindow.ShowAsync(this, LocalizationService.T("message.save.path.title"), ex.Message);
        }
    }

    private async Task OpenPlanAsync()
    {
        if (_isRunning) return;

        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = LocalizationService.T("picker.open.title"),
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType(LocalizationService.T("picker.plan.type")) { Patterns = new[] { "*.acplan", "*.json" } }
            }
        });

        var file = files.FirstOrDefault();
        if (file is null) return;
        var path = file.TryGetLocalPath();
        if (string.IsNullOrWhiteSpace(path))
        {
            await MessageWindow.ShowAsync(this, LocalizationService.T("message.open.path.title"), LocalizationService.T("message.open.path"));
            return;
        }

        await LoadPlanFromPathAsync(path, true);
    }

    private async Task TryAutoLoadLastPlanAsync()
    {
        var path = _planService.TryGetLastPlanPath();
        if (path is null) return;
        await LoadPlanFromPathAsync(path, false);
    }

    private async Task LoadPlanFromPathAsync(string path, bool showErrors)
    {
        try
        {
            var plan = await _planService.LoadAsync(path);
            ReplacePlan(plan);
            _currentPlanPath = path;
            UpdatePlanName();
        }
        catch (Exception ex)
        {
            if (showErrors)
                await MessageWindow.ShowAsync(this, LocalizationService.T("message.plan.open.failed"), ex.Message);
        }
    }

    private void ReplacePlan(ClickPlan plan)
    {
        CancelPendingMarker();
        CloseAllMarkers();
        _points.Clear();

        foreach (var loaded in plan.Points)
        {
            var point = loaded.Clone();
            point.Number = _points.Count + 1;
            _points.Add(point);

            var marker = new MarkerWindow(point.Number, new PixelPoint(point.X, point.Y));
            marker.TargetChanged += (_, p) => Marker_TargetChanged(marker, point, p);
            marker.DragStateChanged += Marker_DragStateChanged;
            _markers.Add(marker);
            marker.Show(this);
        }

        _unlimitedCheck.IsChecked = plan.Unlimited;
        _repeatBox.Value = Math.Clamp(plan.RepeatCount, AppLimits.MinRepeatCount, AppLimits.MaxRepeatCount);
        UpdatePointCount();
        UpdateMarkerVisibility();
    }

    private async Task ToggleClickingAsync()
    {
        if (_isRunning)
        {
            _clickEngine.Stop();
            return;
        }

        if (_pendingMarker is not null)
        {
            await MessageWindow.ShowAsync(this, LocalizationService.T("message.pending.title"), LocalizationService.T("message.pending.body"));
            return;
        }

        if (_points.Count == 0)
        {
            await MessageWindow.ShowAsync(this, LocalizationService.T("message.no.points.title"), LocalizationService.T("message.no.points.body"));
            return;
        }

        RefreshPlatformStatus();
        if (!_platformInput.IsReady)
        {
            await MessageWindow.ShowAsync(this, LocalizationService.T("message.platform.permission.title"), _platformInput.StatusMessage);
            return;
        }

        var repeatCount = (int)Math.Clamp(_repeatBox.Value ?? 0m, AppLimits.MinRepeatCount, AppLimits.MaxRepeatCount);
        var unlimited = _unlimitedCheck.IsChecked == true;
        var snapshot = _points.Select(p => p.Clone()).ToList();

        var plan = new ClickPlan { Points = snapshot, Unlimited = unlimited, RepeatCount = repeatCount };
        try
        {
            PlanValidator.Validate(plan);
        }
        catch (Exception ex)
        {
            await MessageWindow.ShowAsync(this, LocalizationService.T("message.invalid.title"), ex.Message);
            return;
        }

        _isRunning = true;
        SetEditingEnabled(false);
        SetRunningUi(true);
        UpdateMarkerVisibility();

        try
        {
            await _clickEngine.RunAsync(snapshot, unlimited, repeatCount);
        }
        catch (OperationCanceledException)
        {
            // Global hotkey veya Durdur normal iptal yoludur.
        }
        catch (Exception ex)
        {
            await MessageWindow.ShowAsync(this, LocalizationService.T("message.engine.stopped.title"), ex.Message);
        }
        finally
        {
            _isRunning = false;
            SetEditingEnabled(true);
            SetRunningUi(false);
            UpdateMarkerVisibility();
        }
    }

    private ClickPlan BuildPlanSnapshot() => new()
    {
        Points = _points.Select(p => p.Clone()).ToList(),
        Unlimited = _unlimitedCheck.IsChecked == true,
        RepeatCount = (int)Math.Clamp(_repeatBox.Value ?? 0m, AppLimits.MinRepeatCount, AppLimits.MaxRepeatCount)
    };

    private void ChangeLanguage(AppLanguage language)
    {
        if (LocalizationService.CurrentLanguage == language)
            return;

        LocalizationService.SetLanguage(language);
        try
        {
            _settingsService.SaveLanguage(language);
        }
        catch
        {
            // Dil değişikliği çalışmaya devam eder; ayar sonraki açılışta sistem diline dönebilir.
        }

        ApplyLanguage();
    }

    private void ApplyLanguage()
    {
        this.FindControl<TextBlock>("PointsTitleText")!.Text = LocalizationService.T("main.points.title");
        this.FindControl<TextBlock>("PointsHintText")!.Text = LocalizationService.T("main.points.hint");
        this.FindControl<TextBlock>("HeaderNoText")!.Text = LocalizationService.T("main.header.no");
        this.FindControl<TextBlock>("HeaderDelayText")!.Text = LocalizationService.T("main.header.delay");
        this.FindControl<TextBlock>("HeaderUnitText")!.Text = LocalizationService.T("main.header.unit");
        this.FindControl<TextBlock>("RunTitleText")!.Text = LocalizationService.T("main.run.title");
        _unlimitedCheck.Content = LocalizationService.T("main.unlimited");
        this.FindControl<TextBlock>("RepeatLabelText")!.Text = LocalizationService.T("main.repeat");
        this.FindControl<TextBlock>("HotkeyDescriptionText")!.Text = LocalizationService.T("main.hotkey.description");
        _changeHotkeyButton.Content = LocalizationService.T("main.hotkey.change");
        _detailsButton.Content = LocalizationService.T("main.details");
        this.FindControl<TextBlock>("PlanTitleText")!.Text = LocalizationService.T("main.plan.title");
        this.FindControl<TextBlock>("PlanAutoLoadText")!.Text = LocalizationService.T("main.plan.autoload");

        _addButton.Content = _pendingMarker is null ? LocalizationService.T("main.add") : LocalizationService.T("main.confirm");
        _removeButton.Content = LocalizationService.T("main.remove");
        _openButton.Content = LocalizationService.T("main.open");
        _saveButton.Content = LocalizationService.T("main.save");

        foreach (var point in _points)
            point.RefreshLocalization();

        _platformText.Text = _platformInput.PlatformName;
        UpdatePointCount();
        UpdatePlanName();
        UpdateHotkeyUi();
        SetRunningUi(_isRunning);
        RefreshPlatformStatus();
        UpdateLanguageButtons();
    }

    private void UpdateLanguageButtons()
    {
        var trSelected = LocalizationService.CurrentLanguage == AppLanguage.Turkish;
        _turkishLanguageButton.Background = new SolidColorBrush(Color.Parse(trSelected ? "#A71930" : "#101A2D"));
        _turkishLanguageButton.Foreground = new SolidColorBrush(Color.Parse(trSelected ? "#FFFFFF" : "#D9E6F8"));
        _englishLanguageButton.Background = new SolidColorBrush(Color.Parse(!trSelected ? "#2563EB" : "#101A2D"));
        _englishLanguageButton.Foreground = new SolidColorBrush(Color.Parse(!trSelected ? "#FFFFFF" : "#D9E6F8"));
    }

    private void SetEditingEnabled(bool enabled)
    {
        _addButton.IsEnabled = enabled;
        _removeButton.IsEnabled = enabled && _pendingMarker is null;
        _saveButton.IsEnabled = enabled;
        _openButton.IsEnabled = enabled;
        _changeHotkeyButton.IsEnabled = enabled;
        _pointList.IsEnabled = enabled;
        _unlimitedCheck.IsEnabled = enabled;
        _repeatBox.IsEnabled = enabled && _unlimitedCheck.IsChecked != true;
    }

    private void SetRunningUi(bool running)
    {
        var key = HotkeyUtilities.DisplayName(_currentHotkey);
        _statusText.Text = running ? LocalizationService.T("main.status.running", key) : LocalizationService.T("main.status.stopped");
        _startStopButton.Content = running ? LocalizationService.T("main.stop") : LocalizationService.T("main.start");
        _statusDot.Fill = new SolidColorBrush(Color.Parse(running ? "#34D399" : "#64748B"));
    }

    private void UpdateHotkeyUi()
    {
        _hotkeyText.Text = HotkeyUtilities.DisplayName(_currentHotkey);
        if (!_isRunning)
            _statusText.Text = LocalizationService.T("main.status.stopped");
    }

    private void RefreshPlatformStatus()
    {
        _platformStatusText.Text = _platformInput.StatusMessage;
        _platformDot.Fill = new SolidColorBrush(Color.Parse(_platformInput.IsReady ? "#34D399" : "#F59E0B"));
    }

    private void UpdateMarkerVisibility()
    {
        var markerOwnsFocus = _markers.Any(m => m.IsActive || m.IsDragging) ||
                              (_pendingMarker is not null && (_pendingMarker.IsActive || _pendingMarker.IsDragging));
        var appIsForeground = _isMainActive || markerOwnsFocus;
        var visible = !_isRunning && WindowState != WindowState.Minimized && appIsForeground;

        foreach (var marker in _markers)
        {
            if (marker.IsVisible == visible) continue;
            if (visible)
            {
                marker.Show();
                marker.ReapplyTargetPosition();
            }
            else
            {
                marker.Hide();
            }
        }

        if (_pendingMarker is not null)
        {
            if (visible && !_pendingMarker.IsVisible)
            {
                _pendingMarker.Show();
                _pendingMarker.ReapplyTargetPosition();
            }
            else if (!visible && _pendingMarker.IsVisible)
            {
                _pendingMarker.Hide();
            }
        }
    }

    private void Renumber()
    {
        for (var i = 0; i < _points.Count; i++)
        {
            _points[i].Number = i + 1;
            _markers[i].SetPointNumber(i + 1);
        }
    }

    private static PixelPoint ClampTarget(PixelPoint point) => new(
        Math.Clamp(point.X, 0, AppLimits.MaxCoordinate),
        Math.Clamp(point.Y, 0, AppLimits.MaxCoordinate));

    private void UpdatePointCount() => _pointCountText.Text = LocalizationService.T("main.points.count", _points.Count);

    private void UpdatePlanName()
    {
        _planNameText.Text = string.IsNullOrWhiteSpace(_currentPlanPath)
            ? LocalizationService.T("main.plan.unsaved")
            : Path.GetFileName(_currentPlanPath);
        Title = string.IsNullOrWhiteSpace(_currentPlanPath)
            ? "AutoClicker"
            : $"AutoClicker — {Path.GetFileName(_currentPlanPath)}";
    }

    private void CancelPendingMarker()
    {
        if (_pendingMarker is null) return;
        _pendingMarker.Close();
        _pendingMarker = null;
        _addButton.Content = LocalizationService.T("main.add");
        _removeButton.IsEnabled = true;
    }

    private void CloseAllMarkers()
    {
        foreach (var marker in _markers.ToArray())
            marker.Close();
        _markers.Clear();
    }

    private void Cleanup()
    {
        _clickEngine.Stop();
        _hotkeyMonitor.Dispose();
        _clickEngine.Dispose();
        _platformInput.Dispose();
        CancelPendingMarker();
        CloseAllMarkers();
    }
}
