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
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Media;
using MahApps.Metro.Controls;
using ReactiveUI;
using ZTRecorder.RxUiWpf.ViewModels;

namespace ZTRecorder.Views
{
    public sealed class BugReportWindow : MetroWindow, IViewFor<BugReportViewModel>, IComponentConnector, IViewFor, IActivatableView
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register("ViewModel", typeof(BugReportViewModel), typeof(BugReportWindow), new PropertyMetadata((PropertyChangedCallback)null));

        internal DockPanel MainDockPanel;

        internal TextBox EmailTextBox;

        internal SolidColorBrush EmailWatermarkBrush;

        internal TextBox DescriptionTextBox;

        internal SolidColorBrush DescriptionWatermarkBrush;

        internal ToggleSwitch IncludeLogToggleSwitch;

        internal Button SendButton;

        internal DockPanel SendingIndicatorPanel;

        internal TextBlock SendingTextBlock;

        private bool _isInitialized;

        public BugReportViewModel ViewModel
        {
            get
            {
                return (BugReportViewModel)GetValue(ViewModelProperty);
            }
            set
            {
                SetValue(ViewModelProperty, value);
            }
        }

        public BugReportWindow(BugReportViewModel viewModel)
        {
            ViewModel = viewModel;
            InitializeComponent();
            this.WhenActivated(BindViewModel);
        }

        object IViewFor.ViewModel
        {
            get { return ViewModel; }
            set { ViewModel = (BugReportViewModel)value; }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        [DebuggerNonUserCode]
        [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
        public void InitializeComponent()
        {
            if (!_isInitialized)
            {
                _isInitialized = true;
                Uri resourceLocator = new Uri("/ZTRecorder;component/views/bugreportwindow.xaml", UriKind.Relative);
                Application.LoadComponent(this, resourceLocator);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
        [DebuggerNonUserCode]
        void IComponentConnector.Connect(int connectionId, object target)
        {
            switch (connectionId)
            {
                case 1:
                    MainDockPanel = (DockPanel)target;
                    break;
                case 2:
                    EmailTextBox = (TextBox)target;
                    break;
                case 3:
                    EmailWatermarkBrush = (SolidColorBrush)target;
                    break;
                case 4:
                    DescriptionTextBox = (TextBox)target;
                    break;
                case 5:
                    DescriptionWatermarkBrush = (SolidColorBrush)target;
                    break;
                case 6:
                    IncludeLogToggleSwitch = (ToggleSwitch)target;
                    break;
                case 7:
                    SendButton = (Button)target;
                    break;
                case 8:
                    SendingIndicatorPanel = (DockPanel)target;
                    break;
                case 9:
                    SendingTextBlock = (TextBlock)target;
                    break;
                case 10:
                    ((Button)target).Click += CloseButton_Click;
                    break;
                default:
                    _isInitialized = true;
                    break;
            }
        }

        private void BindViewModel(CompositeDisposable disposables)
        {
            this.Bind(ViewModel, vm => vm.Email, view => view.EmailTextBox.Text).DisposeWith(disposables);
            this.Bind(ViewModel, vm => vm.Description, view => view.DescriptionTextBox.Text).DisposeWith(disposables);
            this.Bind(ViewModel, vm => vm.IncludeLog, view => view.IncludeLogToggleSwitch.IsChecked).DisposeWith(disposables);
            this.BindCommand(ViewModel, vm => vm.SendBugReportCommand, view => view.SendButton).DisposeWith(disposables);
            this.OneWayBind(ViewModel, vm => vm.IsSending, view => view.SendingIndicatorPanel.Visibility, isSending => isSending ? Visibility.Visible : Visibility.Collapsed).DisposeWith(disposables);
            this.OneWayBind(ViewModel, vm => vm.IsSending, view => view.MainDockPanel.IsEnabled, isSending => !isSending).DisposeWith(disposables);
        }
    }
}
'''
