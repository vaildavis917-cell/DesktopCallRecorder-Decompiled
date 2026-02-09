'''
using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Reactive;
using System.Reactive.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Threading;
using Autofac;
using Squirrel;

namespace CallRecorder.App
{
    public sealed class App : Application
    {
        [Serializable]
        private sealed class BringToFrontHelper
        {
            public static readonly BringToFrontHelper Instance = new BringToFrontHelper();

            public static Action BringToFrontAction;

            internal void BringToFront()
            {
                ((MainWindow)Application.Current.MainWindow).ShowAndActivate();
            }
        }

        private sealed class UpdateCheckStateMachine
        {
            [StructLayout(LayoutKind.Auto)]
            private struct MoveNextAsync : IAsyncStateMachine
            {
                public int _state;

                public AsyncTaskMethodBuilder _builder;

                public UpdateCheckStateMachine _this;

                private TaskAwaiter _awaiter;

                private void MoveNext()
                {
                    int num = _state;
                    UpdateCheckStateMachine updateCheckStateMachine = _this;
                    try
                    {
                        TaskAwaiter awaiter;
                        if (num != 0)
                        {
                            awaiter = updateCheckStateMachine._updateManager.UpdateApp().ContinueWith(updateCheckStateMachine.OnUpdateCompleted).GetAwaiter();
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

            public App _app;

            public UpdateManager _updateManager;

            public Action<Task<ReleaseEntry>> _onUpdateCompletedAction;

            internal async Task CheckForUpdateAsync()
            {
                await _updateManager.UpdateApp().ContinueWith(OnUpdateCompleted);
            }

            internal void OnUpdateCompleted(Task<ReleaseEntry> task)
            {
                try
                {
                    ReleaseEntry result = task.Result;
                    if (result != null)
                    {
                        _app._updateAvailable = true;
                        _app._serviceProvider.GetNotifier().ShowNotification(new Notification
                        {
                            Title = "Update available",
                            Text = "A new version is available and will be installed on exit.",
                            Warning = true
                        });
                    }
                    Logger.Log($"Update check completed. Result: {result?.Filename}, {result?.PackageName}");
                }
                catch (Exception ex)
                {
                    Logger.LogError($"Failed to check for updates: {ex.Message}", ex);
                }
                finally
                {
                    _updateManager.Dispose();
                }
            }
        }

        private NotifyIcon _notifyIcon = new NotifyIcon();

        private EventWaitHandle _showExistingInstanceEvent;

        private Mutex _singletonMutex;

        private readonly IServiceProvider _serviceProvider;

        private bool _updateAvailable;

        private IDisposable _updateCheckSubscription;

        private bool _isInitialized;

        public App()
        {
            _serviceProvider = new ServiceProviderBuilder().Build();
            CheckForUpdates();
            _updateCheckSubscription = Observable.Interval(TimeSpan.FromDays(1.0)).Subscribe(OnUpdateCheckTick);
        }

        private void CheckForUpdates()
        {
            UpdateCheckStateMachine updateCheckStateMachine = new UpdateCheckStateMachine();
            updateCheckStateMachine._app = this;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            try
            {
                updateCheckStateMachine._updateManager = new UpdateManager("https://example.com/update-releases"); // Placeholder URL
                try
                {
                    try
                    {
                        Task.Run((Func<Task>)updateCheckStateMachine.CheckForUpdateAsync);
                    }
                    finally
                    {
                        updateCheckStateMachine._updateManager.Dispose();
                        Logger.Log("Update check initiated.");
                    }
                }
                finally
                {
                    if (updateCheckStateMachine._updateManager != null)
                    {
                        ((IDisposable)updateCheckStateMachine._updateManager).Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Failed to create UpdateManager: {ex.InnerException?.Message}", ex);
            }
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            EnsureSingleInstance();
            _notifyIcon.Icon = new Icon("app.ico");
            _notifyIcon.Text = "Call Recorder";
            _notifyIcon.Click += NotifyIcon_Click;
            if (!_serviceProvider.IsFirstRun())
            {
                SplashScreen splashScreen = new SplashScreen("splash.png");
                splashScreen.Show(true);
                splashScreen.Close(TimeSpan.FromSeconds(4.0));
            }
            base.OnStartup(e);
            _serviceProvider.StartServices();
            _serviceProvider.Resolve<ISettingsService>().SettingsChanged.Subscribe(Observer.Create<Settings>(OnSettingsChanged));
        }

        protected override void OnExit(ExitEventArgs e)
        {
            try
            {
                _notifyIcon.Dispose();
            }
            catch
            {
            }
            base.OnExit(e);
            _serviceProvider.Dispose();
        }

        private void NotifyIcon_Click(object sender, EventArgs e)
        {
            MainWindow.WindowState = WindowState.Normal;
            MainWindow.Activate();
        }

        private void EnsureSingleInstance()
        {
            _singletonMutex = new Mutex(initiallyOwned: true, "CallRecorderAppMutex", out var createdNew);
            _showExistingInstanceEvent = new EventWaitHandle(initialState: false, EventResetMode.AutoReset, "CallRecorderShowInstanceEvent");
            GC.KeepAlive(_singletonMutex);
            if (createdNew)
            {
                Thread thread = new Thread(WaitForShowInstanceSignal);
                thread.IsBackground = true;
                thread.Start();
            }
            else
            {
                _showExistingInstanceEvent.Set();
                Shutdown();
            }
        }

        [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
        [DebuggerNonUserCode]
        public void InitializeComponent()
        {
            if (!_isInitialized)
            {
                _isInitialized = true;
                Uri resourceLocator = new Uri("App.xaml", UriKind.Relative);
                Application.LoadComponent(this, resourceLocator);
            }
        }

        [DebuggerNonUserCode]
        [STAThread]
        [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
        public static void Main()
        {
            App app = new App();
            app.InitializeComponent();
            app.Run();
        }

        private void OnUpdateCheckTick(long tick)
        {
            if (!_updateAvailable)
            {
                CheckForUpdates();
            }
        }

        private void OnSettingsChanged(Settings settings)
        {
            if (settings.HideInTray)
            {
                _notifyIcon.Visible = false;
            }
            else
            {
                _notifyIcon.Visible = true;
            }
        }

        private void WaitForShowInstanceSignal()
        {
            while (_showExistingInstanceEvent.WaitOne())
            {
                Application.Current.Dispatcher.BeginInvoke((Delegate)new Action(BringToFrontHelper.Instance.BringToFront), Array.Empty<object>());
            }
        }
    }
}
'''
