using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using OpenMagicMouse.Models;
using Orchard.Core.Devices;
using Orchard.Core.Drivers;
using Orchard.Platform;
using Button = System.Windows.Controls.Button;
using HorizontalAlignment = System.Windows.HorizontalAlignment;
using Orientation = System.Windows.Controls.Orientation;

namespace Orchard.UI;

internal sealed partial class SettingsWindow
{
    private readonly Button mouseSetup = Btn("Set up Bluetooth scrolling…", "BtnPrimary");
    private readonly TextBlock mouseSetupStatus = Text(string.Empty, "Body");
    private readonly TextBlock mouseSetupResult = Text(string.Empty, "Hint");
    private readonly StackPanel mouseControls = new();
    private MagicMouseRuntime? mouseControlsRuntime;
    private bool mouseSetupRunning;

    private FrameworkElement MousePage()
    {
        var status = new StackPanel { Margin = new Thickness(20, 10, 20, 10) };
        status.Children.Add(mouseStatus);

        var setup = new StackPanel { Margin = new Thickness(20, 12, 20, 12) };
        setup.Children.Add(mouseSetupStatus);
        mouseSetup.Margin = new Thickness(0, 10, 0, 0);
        mouseSetup.HorizontalAlignment = HorizontalAlignment.Left;
        mouseSetup.Click += async (_, _) => await SetUpBluetoothMouseAsync();
        setup.Children.Add(mouseSetup);
        mouseSetupResult.Margin = new Thickness(0, 6, 0, 0);
        setup.Children.Add(mouseSetupResult);

        return Page(
            "Mouse",
            "Configure your Bluetooth Magic Mouse.",
            Section("Magic Mouse"),
            CardAround(status),
            Section("Bluetooth scrolling and gestures"),
            CardAround(setup),
            CardAround(mouseControls));
    }

    private bool CanInstallMouseCompanion =>
        RuntimeInformation.OSArchitecture == Architecture.X64 &&
        app.Devices.Any(device => device.Kind == AppleDeviceKind.Mouse &&
            device.ProductId == 0x0269 && device.Transport == DeviceTransport.Bluetooth);

    private void RefreshMouseCompanion()
    {
        MagicMouseRuntime? engine = app.MouseRuntime;
        bool installed = !app.IsPreview && OpenMagicMouseCompanion.IsInstalled;
        mouseSetupStatus.Text = engine is not null
            ? "Orchard handles scrolling and gestures through the Bluetooth mouse service."
            : installed
                ? "Use the installed mouse service and bring your existing settings into Orchard."
                : "Pair a Lightning Magic Mouse 2 over Bluetooth on x64 Windows to set up momentum scrolling and gestures.";
        mouseSetup.Content = installed ? "Move mouse controls into Orchard…" : "Set up Bluetooth scrolling…";
        mouseSetup.Visibility = engine is null ? Visibility.Visible : Visibility.Collapsed;
        mouseSetup.IsEnabled = !app.IsPreview && !mouseSetupRunning && (installed || CanInstallMouseCompanion);
        mouseControls.Visibility = engine is null ? Visibility.Collapsed : Visibility.Visible;
        if (engine is not null && mouseControlsRuntime != engine)
        {
            mouseControlsRuntime = engine;
            BuildMouseControls(engine);
        }
    }

    private async Task SetUpBluetoothMouseAsync()
    {
        try
        {
            bool adoptExisting = OpenMagicMouseCompanion.IsInstalled;
            string question = adoptExisting
                ? "Orchard will close the OpenMagicMouse tray app and turn off its sign-in task. Your mouse service, driver and settings will stay available."
                : "Orchard will download a verified release, use or install the Apple mouse driver, and add the OpenMagicMouse background service. The service needs Windows Bluetooth tracing with full Bluetooth payload logging. Restart Windows after setup.";
            if ((!adoptExisting && !CanInstallMouseCompanion) ||
                !Dialog.Confirm(this, "Set up Bluetooth scrolling", question, "Continue", "Cancel"))
            {
                return;
            }

            mouseSetupRunning = true;
            RefreshMouseCompanion();
            mouseSetupResult.Text = adoptExisting ? "Moving mouse controls into Orchard…" : "Downloading and installing… See the PowerShell window.";
            int code = await OpenMagicMouseCompanion.InstallAsync(adoptExisting);
            if (code == DriverScriptResult.Ok && adoptExisting)
            {
                app.RefreshMouseRuntime();
            }

            mouseSetupResult.Text = code switch
            {
                DriverScriptResult.Ok when adoptExisting && app.MouseRuntime is not null => "Your existing mouse settings are ready.",
                DriverScriptResult.Ok when adoptExisting => "Restart Orchard to activate mouse scrolling.",
                DriverScriptResult.Ok => "Mouse service installed. Restart Windows to start Bluetooth scrolling.",
                DriverScriptResult.RebootRequired => "Restart Windows to finish the Apple driver installation, then try setup again.",
                DriverScriptResult.Cancelled => "Setup cancelled.",
                _ => $"Setup exited with code {code}. See the PowerShell window for details.",
            };
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or Win32Exception)
        {
            mouseSetupResult.Text = ex.Message;
        }
        finally
        {
            mouseSetupRunning = false;
            RefreshMouseCompanion();
        }
    }

    private void BuildMouseControls(MagicMouseRuntime engine)
    {
        mouseControls.Children.Clear();
        GestureConfig config = engine.Config;
        AddMouseSwitch("Enable scrolling and gestures", config.Enabled, value => config.Enabled = value);
        AddMouseSwitch("Smooth scrolling with momentum", config.SmoothScrollEnabled, value => config.SmoothScrollEnabled = value);
        AddMouseSwitch("Natural scrolling", config.NaturalScroll, value => config.NaturalScroll = value);
        AddMouseSlider("Scroll speed", config.ScrollSpeed, 0.4, 2.2, value => config.ScrollSpeed = value);
        AddMouseSwitch("Natural two-finger swipe", config.NaturalTwoFingerSwipe, value => config.NaturalTwoFingerSwipe = value);
        AddMouseSlider("Gesture sensitivity", config.Sensitivity, 0.5, 2, value => config.Sensitivity = value);
        AddGestureChoice("Two-finger horizontal swipe", config.TwoFingerHorizontalAction, value => config.TwoFingerHorizontalAction = value,
            "VirtualDesktop", "BrowserBackForward", "AltTab");
        AddGestureChoice("Two-finger double tap", config.TwoFingerDoubleTapAction, value => config.TwoFingerDoubleTapAction = value,
            "TaskView", "ShowDesktop", "MiddleClick");
        AddGestureChoice("Two-finger swipe up", config.TwoFingerSwipeUpAction, value => config.TwoFingerSwipeUpAction = value,
            "TaskView", "MaximizeWindow");
        AddGestureChoice("Two-finger swipe down", config.TwoFingerSwipeDownAction, value => config.TwoFingerSwipeDownAction = value,
            "ShowDesktop", "MinimizeWindow");
        AddGestureChoice("One-finger flick", config.OneFingerFastFlickAction, value => config.OneFingerFastFlickAction = value,
            "BrowserBackForward");
        AddGestureChoice("Three-finger tap", config.ThreeFingerTapAction, value => config.ThreeFingerTapAction = value,
            "MiddleClick", "TaskView", "ShowDesktop");
        AddGestureChoice("Three-finger horizontal swipe", config.ThreeFingerHorizontalAction, value => config.ThreeFingerHorizontalAction = value,
            "AltTab", "VirtualDesktop", "BrowserBackForward");

        void AddMouseSwitch(string label, bool initial, Action<bool> update)
        {
            ToggleButton toggle = Switch();
            toggle.IsChecked = initial;
            void Change(object sender, RoutedEventArgs e)
            {
                update(toggle.IsChecked == true);
                engine.ApplySettings();
            }

            toggle.Checked += Change;
            toggle.Unchecked += Change;
            mouseControls.Children.Add(SwitchRow(label, null, toggle));
        }

        void AddMouseSlider(string label, double initial, double min, double max, Action<double> update)
        {
            var slider = new Slider
            {
                Orientation = Orientation.Horizontal, Width = 150, Minimum = min, Maximum = max,
                TickFrequency = 0.1, IsSnapToTickEnabled = true, Value = initial,
            };
            var valueText = Text($"{initial:P0}", "Hint");
            var control = new StackPanel { Orientation = Orientation.Horizontal };
            control.Children.Add(slider);
            control.Children.Add(WithMargin(valueText, new Thickness(8, 0, 0, 0)));
            System.Windows.Automation.AutomationProperties.SetName(slider, label);
            slider.ValueChanged += (_, e) =>
            {
                update(e.NewValue);
                valueText.Text = $"{e.NewValue:P0}";
                engine.ApplySettings();
            };
            mouseControls.Children.Add(Row(label, null, control));
        }

        void AddGestureChoice(string label, string initial, Action<string> update, params string[] actions)
        {
            var box = Select(190);
            box.DisplayMemberPath = "Label";
            box.SelectedValuePath = "Key";
            box.ItemsSource = actions.Append("None").Select(key => new MouseGestureOption(key, key switch
            {
                "VirtualDesktop" => "Switch virtual desktops",
                "BrowserBackForward" => "Browser back or forward",
                "AltTab" => "Switch apps",
                "TaskView" => "Task view",
                "ShowDesktop" => "Show desktop",
                "MiddleClick" => "Middle click",
                "MaximizeWindow" => "Maximize window",
                "MinimizeWindow" => "Minimize window",
                _ => "Off",
            }));
            box.SelectedValue = initial;
            box.SelectionChanged += (_, _) =>
            {
                if (box.SelectedValue is string key)
                {
                    update(key);
                    engine.ApplySettings();
                }
            };
            mouseControls.Children.Add(Row(label, null, box));
        }
    }

    private sealed record MouseGestureOption(string Key, string Label);
}
