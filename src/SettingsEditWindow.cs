_# Deobfuscated C# Code by Manus

using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using MahApps.Metro.Controls;
using MahApps.Metro.Controls.Dialogs;
using Ookii.Dialogs.Wpf;
using ReactiveUI;
using ZTRecorder.RxUiWpf.ViewModels;

namespace ZTRecorder.Views;

public sealed class SettingsEditWindow : MetroWindow, IViewFor<SettingsEditViewModel>, IComponentConnector, IViewFor, IActivatableView
{
    [Serializable]
    private sealed class EmptySingleton
    {
        public static readonly EmptySingleton Instance = new EmptySingleton();
    }

    private sealed class StealthModeDialogHandler
    {
        [StructLayout(LayoutKind.Auto)]
        private struct HideDialogStateMachine : IAsyncStateMachine
        {
            public int _state;

            public AsyncVoidMethodBuilder _builder;

            public StealthModeDialogHandler _handler;

            private TaskAwaiter _awaiter;

            private void MoveNext()
            {
                int num = _state;
                StealthModeDialogHandler handler = _handler;
                try
                {
                    TaskAwaiter awaiter;
                    if (num != 0)
                    {
                        handler._window.ViewModel.StealthMode = false;
                        handler._toggleSwitch.IsOn = false;
                        awaiter = handler._metroWindow.HideMetroDialogAsync(handler._dialog).GetAwaiter();
                        if (!awaiter.IsCompleted)
                        {
                            num = (_state = 0);
                            _awaiter = awaiter;
                            _builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
                            return;
                        }
                    }
                    else
                    {
                        awaiter = _awaiter;
                        _awaiter = default(TaskAwaiter);
                        num = (_state = -1);
                    }
                    awaiter.GetResult();
                    handler._disposable?.Dispose();
                }
                catch (Exception exception)
                {
                    _state = -2;
                    _builder.SetException(exception);
                    return;
                }
                _state = -2;
                _builder.SetResult();
            }

            void IAsyncStateMachine.MoveNext()
            {
                this.MoveNext();
            }

            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                _builder.SetStateMachine(stateMachine);
            }

            void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
            {
                this.SetStateMachine(stateMachine);
            }
        }

        [StructLayout(LayoutKind.Auto)]
        private struct SetPasswordAndHideDialogStateMachine : IAsyncStateMachine
        {
            public int _state;

            public AsyncVoidMethodBuilder _builder;

            public StealthModeDialogHandler _handler;

            private TaskAwaiter _awaiter;

            private void MoveNext()
            {
                int num = _state;
                StealthModeDialogHandler handler = _handler;
                try
                {
                    TaskAwaiter awaiter;
                    if (num == 0)
                    {
                        awaiter = _awaiter;
                        _awaiter = default(TaskAwaiter);
                        num = (_state = -1);
                        goto IL_00d2;
                    }
                    if (string.IsNullOrEmpty(handler._passwordProvider.GetPassword()) || handler._passwordProvider.ValidatePassword())
                    {
                        handler._window.ViewModel.StealthMode = true;
                        handler._toggleSwitch.IsOn = true;
                        handler._window.ViewModel.SetStealthModePassword(handler._passwordProvider.GetPassword());
                        awaiter = handler._metroWindow.HideMetroDialogAsync(handler._dialog).GetAwaiter();
                        if (!awaiter.IsCompleted)
                        {
                            num = (_state = 0);
                            _awaiter = awaiter;
                            _builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
                            return;
                        }
                        goto IL_00d2;
                    }
                    goto end_IL_000e;
                    IL_00d2:
                    awaiter.GetResult();
                    handler._disposable.Dispose();
                    end_IL_000e:;
                }
                catch (Exception exception)
                {
                    _state = -2;
                    _builder.SetException(exception);
                    return;
                }
                _state = -2;
                _builder.SetResult();
            }

            void IAsyncStateMachine.MoveNext()
            {
                this.MoveNext();
            }

            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                _builder.SetStateMachine(stateMachine);
            }

            void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
            {
                this.SetStateMachine(stateMachine);
            }
        }

        public SettingsEditWindow _window;

        public ToggleSwitch _toggleSwitch;

        public IDisposable _disposable;

        public MetroWindow _metroWindow;

        public StealthModePasswordDialog _dialog;

        public IStealthModePasswordProvider _passwordProvider;

        internal async void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this._window.ViewModel.StealthMode = false;
            this._toggleSwitch.IsOn = false;
            await _metroWindow.HideMetroDialogAsync(_dialog);
            _disposable?.Dispose();
        }

        internal async void OkButton_Click(Unit unit)
        {
            if (string.IsNullOrEmpty(_passwordProvider.GetPassword()) || _passwordProvider.ValidatePassword())
            {
                this._window.ViewModel.StealthMode = true;
                this._toggleSwitch.IsOn = true;
                this._window.ViewModel.SetStealthModePassword(_passwordProvider.GetPassword());
                await _metroWindow.HideMetroDialogAsync(_dialog);
                _disposable.Dispose();
            }
        }
    }

    [StructLayout(LayoutKind.Auto)]
    private struct StealthModeToggleStateMachine : IAsyncStateMachine
    {
        public int _state;

        public AsyncVoidMethodBuilder _builder;

        public SettingsEditWindow _window;

        public object _sender;

        private StealthModeDialogHandler _dialogHandler;

        private TaskAwaiter _awaiter;

        private void MoveNext()
        {
            int num = _state;
            SettingsEditWindow window = _window;
            try
            {
                if (num == 0)
                {
                    goto IL_0077;
                }
                _dialogHandler = new StealthModeDialogHandler();
                _dialogHandler._window = _window;
                _dialogHandler._toggleSwitch = (ToggleSwitch)_sender;
                _dialogHandler._disposable = null;
                if (_dialogHandler._toggleSwitch.IsOn)
                {
                    if (!window.ViewModel.StealthMode)
                    {
                        goto IL_0077;
                    }
                }
                else
                {
                    window.ViewModel.StealthMode = false;
                    window.ViewModel.SetStealthModePassword(string.Empty);
                }
                goto end_IL_000e;
                IL_0077:
                try
                {
                    TaskAwaiter awaiter;
                    if (num != 0)
                    {
                        new MetroDialogSettings
                        {
                            AffirmativeButtonText = "OK",
                            AnimateShow = true,
                            AnimateHide = true
                        };
                        _dialogHandler._metroWindow = window;
                        var passwordProvider = new StealthModePasswordProvider();
                        _dialogHandler._passwordProvider = passwordProvider;
                        _dialogHandler._dialog = new StealthModePasswordDialog(ref passwordProvider);
                        ((ButtonBase)_dialogHandler._dialog.OkButton).Click += new RoutedEventHandler(_dialogHandler.CancelButton_Click);
                        _dialogHandler._disposable = window._eventBus.Subscribe(_dialogHandler.OkButton_Click);
                        awaiter = _dialogHandler._metroWindow.ShowMetroDialogAsync(_dialogHandler._dialog).GetAwaiter();
                        if (!awaiter.IsCompleted)
                        {
                            num = (_state = 0);
                            _awaiter = awaiter;
                            _builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
                            return;
                        }
                    }
                    else
                    {
                        awaiter = _awaiter;
                        _awaiter = default(TaskAwaiter);
                        num = (_state = -1);
                    }
                    awaiter.GetResult();
                }
                catch
                {
                    window.ViewModel.StealthMode = false;
                    _dialogHandler._toggleSwitch.IsOn = false;
                }
                end_IL_000e:;
            }
            catch (Exception exception)
            {
                _state = -2;
                _dialogHandler = null;
                _builder.SetException(exception);
                return;
            }
            _state = -2;
            _dialogHandler = null;
            _builder.SetResult();
        }

        void IAsyncStateMachine.MoveNext()
        {
            this.MoveNext();
        }

        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            _builder.SetStateMachine(stateMachine);
        }

        void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
        {
            this.SetStateMachine(stateMachine);
        }
    }

    private bool _isClosing;

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register("ViewModel", typeof(SettingsEditViewModel), typeof(SettingsEditWindow), new PropertyMetadata((PropertyChangedCallback)null));

    private readonly IEventBus _eventBus;

    private bool _isLoaded;

    internal TextBox recordingsPathTextBox;

    internal ToggleSwitch recordWebBrowserCallsToggleSwitch;

    internal ToggleSwitch takeScreenshotsToggleSwitch;

    internal ToggleSwitch startWithWindowsToggleSwitch;

    internal ToggleSwitch startMinimizedToggleSwitch;

    internal ToggleSwitch checkForUpdatesToggleSwitch;

    internal ToggleSwitch stealthModeToggleSwitch;

    internal Run infoRun;

    internal ComboBox audioSampleRateComboBox;

    internal ComboBox audioBitRateComboBox;

    internal ComboBox videoFrameRateComboBox;

    internal ToggleSwitch hardwareAccelerationToggleSwitch;

    internal ToggleSwitch encryptRecordingsToggleSwitch;

    internal ToggleSwitch deleteAfterUploadToggleSwitch;

    internal ToggleSwitch uploadOnWifiOnlyToggleSwitch;

    internal ToggleSwitch someOtherToggleSwitch;

    private bool _initialized;

    public SettingsEditViewModel ViewModel
    {
        get
        {
            return (SettingsEditViewModel)((DependencyObject)this).GetValue(SettingsEditWindow.ViewModelProperty);
        }
        set
        {
            ((DependencyObject)this).SetValue(SettingsEditWindow.ViewModelProperty, (object)value);
        }
    }

    public SettingsEditWindow(SettingsEditViewModel viewModel, IEventBus eventBus)
    {
        ViewModel = viewModel;
        this._eventBus = eventBus;
        InitializeComponent();
        this.WhenActivated(this.BindViewModel);
        ((Window)this).Closing += this.Window_Closing;
    }

    public void RecordingsPath_PreviewMouseDown(object sender, MouseButtonEventArgs e)
    {
        this._isClosing = true;
        string path = this.ShowFolderBrowserDialog(ViewModel.RecordingsPath);
        if (!string.IsNullOrEmpty(path))
        {
            ViewModel.RecordingsPath = path;
        }
        this._isClosing = false;
    }

    private string ShowFolderBrowserDialog(string initialPath)
    {
        VistaFolderBrowserDialog vistaFolderBrowserDialog = new VistaFolderBrowserDialog();
        vistaFolderBrowserDialog.Description = "Select Recordings Folder";
        vistaFolderBrowserDialog.SelectedPath = initialPath;
        vistaFolderBrowserDialog.UseDescriptionForTitle = true;
        if (vistaFolderBrowserDialog.ShowDialog().Value)
        {
            return vistaFolderBrowserDialog.SelectedPath;
        }
        return string.Empty;
    }

    private object GetViewModel()
    {
        return ViewModel;
    }

    object IViewFor.get_ViewModel()
    {
        return this.GetViewModel();
    }

    private void SetViewModel(object viewModel)
    {
        ViewModel = (SettingsEditViewModel)viewModel;
    }

    void IViewFor.set_ViewModel(object viewModel)
    {
        this.SetViewModel(viewModel);
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        if (((FrameworkElement)this).IsLoaded && !_isLoaded)
        {
            _isLoaded = true;
            if (this != null)
            {
                ((Window)this).Close();
            }
        }
    }

    private void Window_Closing(object sender, EventArgs e)
    {
        if (!this._isClosing && !_isLoaded)
        {
            _isLoaded = true;
            if (((FrameworkElement)this).IsLoaded && this != null)
            {
                ((Window)this).Close();
            }
        }
    }

    private async void StealthMode_Toggled(object sender, RoutedEventArgs e)
    {
        StealthModeDialogHandler dialogHandler = new StealthModeDialogHandler
        {
            _window = this,
            _toggleSwitch = (ToggleSwitch)sender,
            _disposable = null
        };
        if (dialogHandler._toggleSwitch.IsOn)
        {
            if (!ViewModel.StealthMode)
            {
                try
                {
                    new MetroDialogSettings
                    {
                        AffirmativeButtonText = "OK",
                        AnimateShow = true,
                        AnimateHide = true
                    };
                    dialogHandler._metroWindow = this;
                    var passwordProvider = new StealthModePasswordProvider();
                    dialogHandler._passwordProvider = passwordProvider;
                    dialogHandler._dialog = new StealthModePasswordDialog(ref passwordProvider);
                    ((ButtonBase)dialogHandler._dialog.OkButton).Click += new RoutedEventHandler(dialogHandler.CancelButton_Click);
                    dialogHandler._disposable = this._eventBus.Subscribe(dialogHandler.OkButton_Click);
                    await dialogHandler._metroWindow.ShowMetroDialogAsync(dialogHandler._dialog);
                }
                catch
                {
                    ViewModel.StealthMode = false;
                    dialogHandler._toggleSwitch.IsOn = false;
                }
            }
        }
        else
        {
            ViewModel.StealthMode = false;
            ViewModel.SetStealthModePassword(string.Empty);
        }
    }

    [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
    [DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (!_initialized)
        {
            _initialized = true;
            Uri uri = new Uri("pack://application:,,,/ZTRecorder.Recorders;component/views/settingseditwindow.xaml", UriKind.Relative);
            Application.LoadComponent((object)this, uri);
        }
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
    private void Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                ((Window)(SettingsEditWindow)target).Deactivated += this.Window_Closing;
                break;
            case 2:
                ((ButtonBase)(Button)target).Click += new RoutedEventHandler(this.CloseButton_Click);
                break;
            case 3:
                recordingsPathTextBox = (TextBox)target;
                ((UIElement)recordingsPathTextBox).PreviewMouseDown += new MouseButtonEventHandler(this.RecordingsPath_PreviewMouseDown);
                break;
            case 4:
                recordWebBrowserCallsToggleSwitch = (ToggleSwitch)target;
                break;
            case 5:
                takeScreenshotsToggleSwitch = (ToggleSwitch)target;
                break;
            case 6:
                startWithWindowsToggleSwitch = (ToggleSwitch)target;
                break;
            case 7:
                startMinimizedToggleSwitch = (ToggleSwitch)target;
                break;
            case 8:
                checkForUpdatesToggleSwitch = (ToggleSwitch)target;
                break;
            case 9:
                stealthModeToggleSwitch = (ToggleSwitch)target;
                stealthModeToggleSwitch.Toggled += new RoutedEventHandler(this.StealthMode_Toggled);
                break;
            case 10:
                infoRun = (Run)target;
                break;
            case 11:
                audioSampleRateComboBox = (ComboBox)target;
                break;
            case 12:
                audioBitRateComboBox = (ComboBox)target;
                break;
            case 13:
                videoFrameRateComboBox = (ComboBox)target;
                break;
            case 14:
                hardwareAccelerationToggleSwitch = (ToggleSwitch)target;
                break;
            case 15:
                encryptRecordingsToggleSwitch = (ToggleSwitch)target;
                break;
            case 16:
                deleteAfterUploadToggleSwitch = (ToggleSwitch)target;
                break;
            case 17:
                uploadOnWifiOnlyToggleSwitch = (ToggleSwitch)target;
                break;
            case 18:
                someOtherToggleSwitch = (ToggleSwitch)target;
                break;
            default:
                _initialized = true;
                break;
        }
    }

    private void BindViewModel(CompositeDisposable disposables)
    {
        this.Bind(ViewModel, vm => vm.RecordingsPath, view => view.recordingsPathTextBox.Text).DisposeWith(disposables);
        this.Bind(ViewModel, vm => vm.RecordWebBrowserCalls, view => view.recordWebBrowserCallsToggleSwitch.IsOn).DisposeWith(disposables);
        this.Bind(ViewModel, vm => vm.TakeScreenshots, view => view.takeScreenshotsToggleSwitch.IsOn).DisposeWith(disposables);
        this.Bind(ViewModel, vm => vm.StartWithWindows, view => view.startWithWindowsToggleSwitch.IsOn).DisposeWith(disposables);
        this.Bind(ViewModel, vm => vm.StartMinimized, view => view.startMinimizedToggleSwitch.IsOn).DisposeWith(disposables);
        this.Bind(ViewModel, vm => vm.CheckForUpdates, view => view.checkForUpdatesToggleSwitch.IsOn).DisposeWith(disposables);
        this.Bind(ViewModel, vm => vm.AudioSampleRate, view => view.audioSampleRateComboBox.SelectedValue).DisposeWith(disposables);
        this.Bind(ViewModel, vm => vm.AudioBitRate, view => view.audioBitRateComboBox.SelectedValue).DisposeWith(disposables);
        this.Bind(ViewModel, vm => vm.HardwareAcceleration, view => view.hardwareAccelerationToggleSwitch.IsOn).DisposeWith(disposables);
        this.Bind(ViewModel, vm => vm.EncryptRecordings, view => view.encryptRecordingsToggleSwitch.IsOn).DisposeWith(disposables);
        this.OneWayBind(ViewModel, vm => vm.Version, view => view.infoRun.Text).DisposeWith(disposables);
    }
}

// Dummy interfaces and classes for compilation
public interface IEventBus
{
    IDisposable Subscribe<T>(Action<T> action);
}

public class StealthModePasswordDialog : CustomDialog
{
    public Button OkButton { get; }
    public StealthModePasswordDialog(ref StealthModePasswordProvider provider) { }
}

public class StealthModePasswordProvider : IStealthModePasswordProvider
{
    public string GetPassword() => "";
    public bool ValidatePassword() => true;
}

public interface IStealthModePasswordProvider
{
    string GetPassword();
    bool ValidatePassword();
}

public class CustomDialog : BaseMetroDialog { }
