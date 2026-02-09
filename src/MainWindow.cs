// Deobfuscated by Manus AI
using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reflection;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Markup;
using MahApps.Metro.Controls;
using ReactiveUI;
using Splat;
using ZTRecorder.RxUiWpf.ViewModels;

namespace ZTRecorder.Views;

public sealed class MainWindow : MetroWindow, IViewFor<MainViewModel>, IComponentConnector, IViewFor, IActivatableView
{
    private readonly IWindowActivationService _windowActivationService;

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register("ViewModel", typeof(MainViewModel), typeof(MainWindow), new PropertyMetadata((PropertyChangedCallback)null));

    private bool _isMinimizedToTray;

    internal RenewAlertView renewAlertView;

    internal MenuView menuView;

    internal SettingsView settingsView;

    internal ManualRecordingControlsView manualRecordingControlsView;

    internal CurrentRecordingView currentRecordingView;

    internal FolderAccessView folderAccessView;

    internal FairUsageView fairUsageView;

    internal TrayIconView trayIconView;

    internal UpdateNotificationView updateNotificationView;

    private bool _contentLoaded;

    public MainViewModel ViewModel
    {
        get
        {
            return (MainViewModel)GetValue(ViewModelProperty);
        }
        set
        {
            SetValue(ViewModelProperty, value);
        }
    }

    object IViewFor.ViewModel
    {
        get
        {
            return ViewModel;
        }
        set
        {
            ViewModel = (MainViewModel)value;
        }
    }

    public MainWindow(MainViewModel viewModel, IAppShutdownService appShutdownService, IWindowActivationService windowActivationService)
    {
        this._windowActivationService = windowActivationService;
        ViewModel = viewModel;
        ViewModel.RenewAlertViewModelProp = Locator.Current.GetService<RenewAlertViewModel>();
        ViewModel.FairUsageViewModelProp = Locator.Current.GetService<FairUsageViewModel>();
        ViewModel.MenuViewModelProp = Locator.Current.GetService<MenuViewModel>();
        ViewModel.SettingsModelProp = Locator.Current.GetService<SettingsViewModel>();
        ViewModel.ManualRecordingControlsViewModelProp = Locator.Current.GetService<ManualRecordingControlsViewModel>();
        ViewModel.CurrentRecordingViewModelProp = Locator.Current.GetService<CurrentRecordingViewModel>();
        ViewModel.FolderAccessViewModelProp = Locator.Current.GetService<FolderAccessViewModel>();
        this.WhenActivated(delegate(CompositeDisposable disposables)
        {
            this.Bind(ViewModel, (Expression<Func<MainViewModel, RenewAlertViewModel>>)(vm => vm.RenewAlertViewModelProp), (Expression<Func<MainWindow, RenewAlertViewModel>>)(view => view.renewAlertView.ViewModel)).DisposeWith(disposables);
            this.Bind(ViewModel, (Expression<Func<MainViewModel, MenuViewModel>>)(vm => vm.MenuViewModelProp), (Expression<Func<MainWindow, MenuViewModel>>)(view => view.menuView.ViewModel)).DisposeWith(disposables);
            this.Bind(ViewModel, (Expression<Func<MainViewModel, SettingsViewModel>>)(vm => vm.SettingsModelProp), (Expression<Func<MainWindow, SettingsViewModel>>)(view => view.settingsView.ViewModel)).DisposeWith(disposables);
            this.Bind(ViewModel, (Expression<Func<MainViewModel, ManualRecordingControlsViewModel>>)(vm => vm.ManualRecordingControlsViewModelProp), (Expression<Func<MainWindow, ManualRecordingControlsViewModel>>)(view => view.manualRecordingControlsView.ViewModel)).DisposeWith(disposables);
            this.Bind(ViewModel, (Expression<Func<MainViewModel, CurrentRecordingViewModel>>)(vm => vm.CurrentRecordingViewModelProp), (Expression<Func<MainWindow, CurrentRecordingViewModel>>)(view => view.currentRecordingView.ViewModel)).DisposeWith(disposables);
            this.Bind(ViewModel, (Expression<Func<MainViewModel, FolderAccessViewModel>>)(vm => vm.FolderAccessViewModelProp), (Expression<Func<MainWindow, FolderAccessViewModel>>)(view => view.folderAccessView.ViewModel)).DisposeWith(disposables);
            this.Bind(ViewModel, (Expression<Func<MainViewModel, FairUsageViewModel>>)(vm => vm.FairUsageViewModelProp), (Expression<Func<MainWindow, FairUsageViewModel>>)(view => view.fairUsageView.ViewModel)).DisposeWith(disposables);
        });
        InitializeComponent();
        try
        {
            windowActivationService.ActivationRequested.Subscribe(Observer.Create<WindowActivationEvent>(OnActivationRequested));
            appShutdownService.ShutdownRequested.Subscribe(Observer.Create<Unit>(OnShutdownRequested));
        }
        catch (Exception ex)
        {
            Log.Error("Error subscribing to services: {0}", new object[1] { ex.Message });
        }
    }

    private bool IsMinimizedToTray()
    {
        return _isMinimizedToTray;
    }

    private void SetMinimizedToTray(bool value)
    {
        _isMinimizedToTray = value;
        if (value)
        {
            MinimizeToTray();
        }
        else
        {
            RestoreFromTray();
        }
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);
        e.Cancel = true;
        base.WindowState = WindowState.Minimized;
        base.ShowInTaskbar = false;
        if (IsMinimizedToTray())
        {
            MinimizeToTray();
        }
    }

    protected override void OnActivated(EventArgs e)
    {
        base.ShowInTaskbar = true;
        base.OnActivated(e);
    }

    public void ShowAndActivate()
    {
        if (base.WindowState == WindowState.Minimized || base.Visibility == Visibility.Hidden)
        {
            base.Show();
            base.WindowState = WindowState.Normal;
        }
        base.Activate();
        base.Topmost = true;
        base.Topmost = false;
        base.ShowInTaskbar = true;
        base.Focus();
    }

    private void MinimizeToTray()
    {
        try
        {
            IntPtr handle = new WindowInteropHelper(this).Handle;
            base.ShowInTaskbar = false;
            base.WindowStyle = WindowStyle.None;
            WindowStyleManager.HideFromAltTab(handle);
        }
        catch (Exception ex)
        {
            Log.Error("Error minimizing to tray: {0}", new object[1] { ex.Message });
        }
    }

    public void ToggleVisibility()
    {
        if (IsMinimizedToTray())
        {
            RestoreAndActivate();
        }
        else
        {
            ShowAndActivate();
        }
    }

    internal void RestoreAndActivate()
    {
        try
        {
            if (base.WindowStyle != 0)
            {
                return;
            }
            if (_windowActivationService.RequestPasswordIfNecessary())
            {
                base.Topmost = true;
                base.Topmost = false;
                base.Focus();
                PasswordPromptDialog passwordPromptDialog = new PasswordPromptDialog();
                if (passwordPromptDialog.ShowDialog() != true || !_windowActivationService.VerifyPassword(passwordPromptDialog.GetPassword()))
                {
                    return;
                }
            }
            base.ShowInTaskbar = true;
            base.WindowStyle = WindowStyle.SingleBorderWindow;
            base.Show();
            ShowAndActivate();
        }
        catch (Exception ex)
        {
            Log.Error("Error restoring from tray: {0}", new object[1] { ex.Message });
        }
    }

    private void OnWindowStateChanged(object sender, EventArgs e)
    {
        if (IsMinimizedToTray() && base.WindowState == WindowState.Minimized)
        {
            MinimizeToTray();
        }
    }

    private void RestoreFromTray()
    {
        try
        {
            base.ShowInTaskbar = true;
            base.WindowStyle = WindowStyle.SingleBorderWindow;
            WindowStyleManager.ShowInAltTab(new WindowInteropHelper(this).Handle);
        }
        catch (Exception ex)
        {
            Log.Error("Error restoring from tray: {0}", new object[1] { ex.Message });
        }
    }

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
    public void InitializeComponent()
    {
        if (!_contentLoaded)
        {
            _contentLoaded = true;
            Uri resourceLocator = new Uri("/ZTRecorder;component/views/mainwindow.xaml", UriKind.Relative);
            Application.LoadComponent(this, resourceLocator);
        }
    }

    [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
    [DebuggerNonUserCode]
    internal Delegate _CreateDelegate(Type delegateType, string handler)
    {
        return Delegate.CreateDelegate(delegateType, this, handler);
    }

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                ((MainWindow)target).StateChanged += OnWindowStateChanged;
                break;
            case 2:
                renewAlertView = (RenewAlertView)target;
                break;
            case 3:
                menuView = (MenuView)target;
                break;
            case 4:
                settingsView = (SettingsView)target;
                break;
            case 5:
                manualRecordingControlsView = (ManualRecordingControlsView)target;
                break;
            case 6:
                currentRecordingView = (CurrentRecordingView)target;
                break;
            case 7:
                folderAccessView = (FolderAccessView)target;
                break;
            case 8:
                fairUsageView = (FairUsageView)target;
                break;
            case 9:
                trayIconView = (TrayIconView)target;
                break;
            case 10:
                updateNotificationView = (UpdateNotificationView)target;
                break;
            default:
                _contentLoaded = true;
                break;
        }
    }

    private void OnActivationRequested(WindowActivationEvent e)
    {
        // Implementation not shown in original code
    }

    private void OnShutdownRequested(Unit u)
    {
        // Implementation not shown in original code
    }
}
