using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reactive;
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
    public sealed class RenewAlertView : ReactiveUserControl<RenewAlertViewModel>, IComponentConnector
    {
        [Serializable]
        private sealed class ActivationHandler
        {
            public static readonly ActivationHandler Instance = new ActivationHandler();
        }

        internal Border mainBorder;

        internal Run daysLeftRun;

        internal Run trialPeriodRun;

        internal TextBlock renewLink;

        internal Border trialEndedBorder;

        internal TextBlock buyNowLink;

        private bool _isInitialized;

        public RenewAlertView()
        {
            InitializeComponent();
            this.WhenActivated(disposables => SetupBindings(disposables));
        }

        [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
        [DebuggerNonUserCode]
        public void InitializeComponent()
        {
            if (!_isInitialized)
            {
                _isInitialized = true;
                Uri resourceLocator = new Uri("/ZTRecorder;component/views/renewalertview.xaml", UriKind.Relative);
                Application.LoadComponent(this, resourceLocator);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [DebuggerNonUserCode]
        [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
        void IComponentConnector.Connect(int connectionId, object target)
        {
            switch (connectionId)
            {
                case 1:
                    mainBorder = (Border)target;
                    break;
                case 2:
                    daysLeftRun = (Run)target;
                    break;
                case 3:
                    trialPeriodRun = (Run)target;
                    break;
                case 4:
                    renewLink = (TextBlock)target;
                    break;
                case 5:
                    trialEndedBorder = (Border)target;
                    break;
                case 6:
                    buyNowLink = (TextBlock)target;
                    break;
                default:
                    _isInitialized = true;
                    break;
            }
        }

        private void SetupBindings(CompositeDisposable disposables)
        {
            this.OneWayBind(ViewModel, vm => vm.IsTrialActive, v => v.mainBorder.Visibility, new BooleanToVisibilityTypeConverter()).DisposeWith(disposables);
            this.OneWayBind(ViewModel, vm => vm.IsTrialExpired, v => v.trialEndedBorder.Visibility, new BooleanToVisibilityTypeConverter()).DisposeWith(disposables);
            this.OneWayBind(ViewModel, vm => vm.DaysLeft, v => v.daysLeftRun.Text).DisposeWith(disposables);
            this.OneWayBind(ViewModel, vm => vm.TrialPeriod, v => v.trialPeriodRun.Text).DisposeWith(disposables);
            this.BindCommand(ViewModel, vm => vm.RenewCommand, v => v.renewLink, "MouseUp").DisposeWith(disposables);
            this.BindCommand(ViewModel, vm => vm.BuyNowCommand, v => v.buyNowLink, "MouseUp").DisposeWith(disposables);
        }
    }
}
