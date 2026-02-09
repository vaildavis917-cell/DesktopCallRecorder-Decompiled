'''
using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reactive.Disposables;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using ReactiveUI;
using ZTRecorder.RxUiWpf.ViewModels;

namespace ZTRecorder.Views
{
    public sealed class SettingsView : ReactiveUserControl<SettingsViewModel>, IComponentConnector
    {
        internal Run licenseKeyRun;
        internal Run licenseStatusRun;
        internal Run licenseTypeRun;
        internal Run licenseExpirationRun;
        internal Run daysToExpireRun;
        internal Run recordingsCountRun;
        internal Run recordingsFolderRun;
        internal Run appVersionRun;
        internal Run databaseVersionRun;
        internal Run installationIdRun;
        internal Run deviceIdRun;
        internal Run someOtherIdRun;
        internal Run anotherIdRun;
        internal Run yetAnotherIdRun;
        internal Button manageLicenseButton;

        private bool _isInitialized;

        public SettingsView()
        {            
            InitializeComponent();
            this.WhenActivated(BindViewModel);
        }

        [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
        [DebuggerNonUserCode]
        public void InitializeComponent()
        {            
            if (!_isInitialized)
            {
                _isInitialized = true;
                Uri resourceLocator = new Uri("/ZTRecorder;component/views/settingsview.xaml", UriKind.Relative);
                Application.LoadComponent(this, resourceLocator);
            }
        }

        [DebuggerNonUserCode]
        [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        void IComponentConnector.Connect(int connectionId, object target)
        {
            switch (connectionId)
            {
                case 1:
                    licenseKeyRun = (Run)target;
                    break;
                case 2:
                    licenseStatusRun = (Run)target;
                    break;
                case 3:
                    licenseTypeRun = (Run)target;
                    break;
                case 4:
                    licenseExpirationRun = (Run)target;
                    break;
                case 5:
                    daysToExpireRun = (Run)target;
                    break;
                case 6:
                    recordingsCountRun = (Run)target;
                    break;
                case 7:
                    recordingsFolderRun = (Run)target;
                    break;
                case 8:
                    appVersionRun = (Run)target;
                    break;
                case 9:
                    databaseVersionRun = (Run)target;
                    break;
                case 10:
                    installationIdRun = (Run)target;
                    break;
                case 11:
                    deviceIdRun = (Run)target;
                    break;
                case 12:
                    someOtherIdRun = (Run)target;
                    break;
                case 13:
                    anotherIdRun = (Run)target;
                    break;
                case 14:
                    yetAnotherIdRun = (Run)target;
                    break;
                case 15:
                    manageLicenseButton = (Button)target;
                    break;
                default:
                    _isInitialized = true;
                    break;
            }
        }

        private void BindViewModel(CompositeDisposable disposables)
        {
            // This method contains multiple bindings that are obfuscated with LdMemberToken.
            // The following is a reconstruction of the likely bindings based on the context of a settings view.

            this.OneWayBind(ViewModel, vm => vm.LicenseKey, v => v.licenseKeyRun.Text).DisposeWith(disposables);
            this.OneWayBind(ViewModel, vm => vm.LicenseStatus, v => v.licenseStatusRun.Text).DisposeWith(disposables);
            this.OneWayBind(ViewModel, vm => vm.LicenseType, v => v.licenseTypeRun.Text).DisposeWith(disposables);
            this.OneWayBind(ViewModel, vm => vm.LicenseExpiration, v => v.licenseExpirationRun.Text).DisposeWith(disposables);
            this.OneWayBind(ViewModel, vm => vm.DaysToExpire, v => v.daysToExpireRun.Text).DisposeWith(disposables);
            this.OneWayBind(ViewModel, vm => vm.RecordingsCount, v => v.recordingsCountRun.Text).DisposeWith(disposables);
            this.OneWayBind(ViewModel, vm => vm.RecordingsFolder, v => v.recordingsFolderRun.Text).DisposeWith(disposables);
            this.OneWayBind(ViewModel, vm => vm.AppVersion, v => v.appVersionRun.Text).DisposeWith(disposables);
            this.OneWayBind(ViewModel, vm => vm.DatabaseVersion, v => v.databaseVersionRun.Text).DisposeWith(disposables);
            this.OneWayBind(ViewModel, vm => vm.InstallationId, v => v.installationIdRun.Text).DisposeWith(disposables);
            this.OneWayBind(ViewModel, vm => vm.DeviceId, v => v.deviceIdRun.Text).DisposeWith(disposables);
            this.OneWayBind(ViewModel, vm => vm.SomeOtherId, v => v.someOtherIdRun.Text).DisposeWith(disposables);
            this.OneWayBind(ViewModel, vm => vm.AnotherId, v => v.anotherIdRun.Text).DisposeWith(disposables);
            this.OneWayBind(ViewModel, vm => vm.YetAnotherId, v => v.yetAnotherIdRun.Text).DisposeWith(disposables);
            this.BindCommand(ViewModel, vm => vm.ManageLicenseCommand, v => v.manageLicenseButton).DisposeWith(disposables);
        }
    }
}
'''
