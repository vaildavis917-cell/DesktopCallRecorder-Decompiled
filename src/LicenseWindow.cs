'''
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
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using MahApps.Metro.Controls;
using ReactiveUI;
using Splat;
using ZTRecorder.RxUiWpf.ViewModels;

namespace ZTRecorder.RxUiWpf.Views
{
    public sealed class LicenseWindow : MetroWindow, IViewFor<LicenseViewModel>, IComponentConnector, IViewFor, IActivatableView
    {
        [Serializable]
        private sealed class Converters
        {
            public static readonly Converters Instance = new Converters();

            public static Func<bool, bool> IsTrue;
            public static Func<bool, Visibility> BoolToVisibility;
            public static Func<bool, Visibility> BoolToInverseVisibility;
            public static Func<bool, Visibility> InverseBoolToVisibility;
            public static Func<bool, Visibility> BoolToCollapsed;
            public static Func<bool, double> BoolToOpacity;
            public static Func<bool, Brush> BoolToBackgroundBrush;
            public static Func<bool, Brush> BoolToForegroundBrush;
            public static Func<bool, Brush> BoolToBorderBrush;
            public static Func<bool, Thickness> BoolToThickness;
            public static Func<bool, Cursor> BoolToCursor;
            public static Func<bool, Visibility> BoolToVisibleOnTrue;
            public static Func<bool, Visibility> BoolToVisibleOnFalse;
            public static Func<bool, Visibility> BoolToCollapsedOnTrue;
            public static Func<bool, Visibility> BoolToCollapsedOnFalse;

            internal bool ReturnAsIs(bool value)
            {
                return value;
            }

            internal Visibility ConvertBoolToVisibility(bool value)
            {
                if (value)
                {
                    return Visibility.Collapsed;
                }
                return Visibility.Visible;
            }

            internal Visibility ConvertBoolToInverseVisibility(bool value)
            {
                if (value)
                {
                    return Visibility.Visible;
                }
                return Visibility.Collapsed;
            }

            internal Visibility ConvertInverseBoolToVisibility(bool value)
            {
                if (!value)
                {
                    return Visibility.Visible;
                }
                return Visibility.Collapsed;
            }

            internal Visibility ConvertBoolToCollapsed(bool value)
            {
                if (value)
                {
                    return Visibility.Visible;
                }
                return Visibility.Collapsed;
            }

            internal double ConvertBoolToOpacity(bool value)
            {
                if (!value)
                {
                    return 1.0;
                }
                return 0.8;
            }

            internal Brush ConvertBoolToBackgroundBrush(bool value)
            {
                if (!value)
                {
                    return (Brush)Brushes.White;
                }
                return (Brush)Brushes.LightGray;
            }

            internal Brush ConvertBoolToForegroundBrush(bool value)
            {
                if (!value)
                {
                    return (Brush)Brushes.Black;
                }
                return (Brush)Brushes.DarkGray;
            }

            internal Brush ConvertBoolToBorderBrush(bool value)
            {
                if (!value)
                {
                    return (Brush)Brushes.Black;
                }
                return (Brush)Brushes.Gray;
            }

            internal Thickness ConvertBoolToThickness(bool value)
            {
                if (!value)
                {
                    return new Thickness(2.0);
                }
                return new Thickness(1.0);
            }

            internal Cursor ConvertBoolToCursor(bool value)
            {
                if (!value)
                {
                    return Cursors.IBeam;
                }
                return Cursors.Arrow;
            }

            internal Visibility ConvertBoolToVisibleOnTrue(bool value)
            {
                if (value)
                {
                    return Visibility.Visible;
                }
                return Visibility.Collapsed;
            }

            internal Visibility ConvertBoolToVisibleOnFalse(bool value)
            {
                if (value)
                {
                    return Visibility.Visible;
                }
                return Visibility.Collapsed;
            }

            internal Visibility ConvertBoolToCollapsedOnTrue(bool value)
            {
                if (value)
                {
                    return Visibility.Collapsed;
                }
                return Visibility.Visible;
            }

            internal Visibility ConvertBoolToCollapsedOnFalse(bool value)
            {
                if (value)
                {
                    return Visibility.Visible;
                }
                return Visibility.Collapsed;
            }
        }

        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register("ViewModel", typeof(LicenseViewModel), typeof(LicenseWindow), new PropertyMetadata(null));

        private bool _isClosing;

        internal RenewAlertView renewAlertView;
        internal TextBlock titleTextBlock;
        internal TextBlock infoTextBlock;
        internal TextBox licenseKeyTextBox;
        internal Button activateButton;
        internal Button buyButton;
        internal TextBlock statusTextBlock;
        internal Run currentLicenseTypeText;
        internal TextBlock trialInfoTextBlock;
        internal Run trialDaysRemainingText;
        internal TextBox machineIdTextBox;
        internal StackPanel offlineActivationPanel;
        internal Run offlineActivationRequestText;
        internal StackPanel offlineActivationResponsePanel;
        internal Button pasteFromClipboardButton;
        internal TextBox offlineActivationResponseTextBox;
        internal Run offlineActivationInfoText;
        internal TextBox offlineActivationRequestTextBox;

        private bool _initialized;

        public LicenseViewModel ViewModel
        {
            get => (LicenseViewModel)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }

        public LicenseWindow(LicenseViewModel viewModel)
        {
            ViewModel = viewModel;
            ViewModel.RenewAlertViewModelProp = Locator.Current.GetService<RenewAlertViewModel>();
            viewModel.Reset();
            SizeChanged += OnWindowSizeChanged;
            this.WhenActivated(disposables =>
            {
                this.Bind(ViewModel, vm => vm.IsTrial, v => v.trialInfoTextBlock.Visibility, Converters.Instance.ConvertBoolToVisibility).DisposeWith(disposables);
                this.Bind(ViewModel, vm => vm.IsLicensed, v => v.trialInfoTextBlock.Visibility, Converters.Instance.ConvertBoolToInverseVisibility).DisposeWith(disposables);
                this.Bind(ViewModel, vm => vm.IsLicensed, v => v.statusTextBlock.Visibility, Converters.Instance.ConvertInverseBoolToVisibility).DisposeWith(disposables);
                this.Bind(ViewModel, vm => vm.IsLicensed, v => v.renewAlertView.Visibility, Converters.Instance.ConvertBoolToCollapsed).DisposeWith(disposables);
                this.Bind(ViewModel, vm => vm.IsLicensed, v => v.offlineActivationPanel.Visibility, Converters.Instance.ConvertBoolToCollapsed).DisposeWith(disposables);
                this.Bind(ViewModel, vm => vm.IsReadOnly, v => v.licenseKeyTextBox.Opacity, Converters.Instance.ConvertBoolToOpacity).DisposeWith(disposables);
                this.Bind(ViewModel, vm => vm.IsReadOnly, v => v.licenseKeyTextBox.Background, Converters.Instance.ConvertBoolToBackgroundBrush).DisposeWith(disposables);
                this.Bind(ViewModel, vm => vm.IsReadOnly, v => v.licenseKeyTextBox.Foreground, Converters.Instance.ConvertBoolToForegroundBrush).DisposeWith(disposables);
                this.Bind(ViewModel, vm => vm.IsReadOnly, v => v.licenseKeyTextBox.BorderBrush, Converters.Instance.ConvertBoolToBorderBrush).DisposeWith(disposables);
                this.Bind(ViewModel, vm => vm.IsReadOnly, v => v.licenseKeyTextBox.BorderThickness, Converters.Instance.ConvertBoolToThickness).DisposeWith(disposables);
                this.Bind(ViewModel, vm => vm.IsReadOnly, v => v.licenseKeyTextBox.Cursor, Converters.Instance.ConvertBoolToCursor).DisposeWith(disposables);
                this.Bind(ViewModel, vm => vm.LicenseKey, v => v.licenseKeyTextBox.Text).DisposeWith(disposables);
                this.Bind(ViewModel, vm => vm.CurrentLicenseType, v => v.currentLicenseTypeText.Text).DisposeWith(disposables);
                this.Bind(ViewModel, vm => vm.IsTrial, v => v.trialInfoTextBlock.Visibility).DisposeWith(disposables);
                this.BindCommand(ViewModel, vm => vm.BuyLicenseCommand, v => v.buyButton, "Click").DisposeWith(disposables);
                this.Bind(ViewModel, vm => vm.IsLicensed, v => v.buyButton.Visibility, Converters.Instance.ConvertBoolToVisibleOnTrue).DisposeWith(disposables);
                this.Bind(ViewModel, vm => vm.IsOfflineActivationVisible, v => v.offlineActivationPanel.Visibility, Converters.Instance.ConvertBoolToVisibleOnFalse).DisposeWith(disposables);
                this.BindCommand(ViewModel, vm => vm.ActivateCommand, v => v.activateButton, "Click").DisposeWith(disposables);
                this.BindCommand(ViewModel, vm => vm.PasteFromClipboardCommand, v => v.pasteFromClipboardButton, "Click").DisposeWith(disposables);
                this.Bind(ViewModel, vm => vm.IsOfflineActivation, v => v.offlineActivationResponsePanel.Visibility, Converters.Instance.ConvertBoolToCollapsedOnTrue).DisposeWith(disposables);
                this.Bind(ViewModel, vm => vm.IsOfflineActivation, v => v.offlineActivationRequestPanel.Visibility, Converters.Instance.ConvertBoolToCollapsedOnFalse).DisposeWith(disposables);
                this.Bind(ViewModel, vm => vm.OfflineActivationRequest, v => v.offlineActivationRequestTextBox.Text).DisposeWith(disposables);
                this.Bind(ViewModel, vm => vm.OfflineActivationResponse, v => v.offlineActivationResponseTextBox.Text).DisposeWith(disposables);
                this.Bind(ViewModel, vm => vm.MachineId, v => v.machineIdTextBox.Text).DisposeWith(disposables);
                this.Bind(ViewModel, vm => vm.TrialDaysRemaining, v => v.trialDaysRemainingText.Text).DisposeWith(disposables);
            });
            InitializeComponent();
        }

        private void OnWindowSizeChanged(object sender, SizeChangedEventArgs e)
        {
            Rect workArea = SystemParameters.WorkArea;
            Top = (workArea.Height - Height) / 2.0;
        }

        object IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (LicenseViewModel)value;
        }

        private void OnWindowClosing(object sender, CancelEventArgs e)
        {
            _isClosing = true;
        }

        private void OnWindowClosed(object sender, RoutedEventArgs e)
        {
            if (!_isClosing)
            {
                Close();
            }
        }

        private void OnLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            IInputElement newFocus = e.NewFocus;
            if (!IsDescendantOf(newFocus as DependencyObject, this) && !_isClosing)
            {
                Close();
            }
        }

        private bool IsDescendantOf(DependencyObject child, DependencyObject parent)
        {
            if (child == null || parent == null)
            {
                return false;
            }
            if (child == parent)
            {
                return true;
            }
            return IsDescendantOf(VisualTreeHelper.GetParent(child), parent);
        }

        [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
        [DebuggerNonUserCode]
        public void InitializeComponent()
        {
            if (!_initialized)
            {
                _initialized = true;
                Uri uri = new Uri("/ZTRecorder.RxUiWpf;component/views/licensewindow.xaml", UriKind.Relative);
                Application.LoadComponent(this, uri);
            }
        }

        [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
        [DebuggerNonUserCode]
        internal Delegate _CreateDelegate(Type delegateType, string handler)
        {
            return Delegate.CreateDelegate(delegateType, this, handler);
        }

        [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DebuggerNonUserCode]
        private void System.Windows.Markup.IComponentConnector.Connect(int connectionId, object target)
        {
            switch (connectionId)
            {
                case 1:
                    renewAlertView = (RenewAlertView)target;
                    break;
                case 2:
                    titleTextBlock = (TextBlock)target;
                    break;
                case 3:
                    infoTextBlock = (TextBlock)target;
                    break;
                case 4:
                    licenseKeyTextBox = (TextBox)target;
                    break;
                case 5:
                    activateButton = (Button)target;
                    break;
                case 6:
                    buyButton = (Button)target;
                    break;
                case 7:
                    statusTextBlock = (TextBlock)target;
                    break;
                case 8:
                    currentLicenseTypeText = (Run)target;
                    break;
                case 9:
                    trialInfoTextBlock = (TextBlock)target;
                    break;
                case 10:
                    trialDaysRemainingText = (Run)target;
                    break;
                case 11:
                    machineIdTextBox = (TextBox)target;
                    break;
                case 12:
                    offlineActivationPanel = (StackPanel)target;
                    break;
                case 13:
                    offlineActivationRequestText = (Run)target;
                    break;
                case 14:
                    offlineActivationResponsePanel = (StackPanel)target;
                    break;
                case 15:
                    pasteFromClipboardButton = (Button)target;
                    break;
                case 16:
                    offlineActivationResponseTextBox = (TextBox)target;
                    break;
                case 17:
                    offlineActivationInfoText = (Run)target;
                    break;
                case 18:
                    offlineActivationRequestTextBox = (TextBox)target;
                    break;
                default:
                    _initialized = true;
                    break;
            }
        }
    }
}
'''
