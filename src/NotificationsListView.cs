using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reactive.Disposables;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ReactiveUI;
using Splat;
using ZTRecorder.RxUiWpf.ViewModels;

namespace ZTRecorder.Views
{
    public sealed class NotificationsListView : ReactiveUserControl<NotificationsListViewModel>, IComponentConnector
    {
        internal Grid MainGrid;

        internal ListBox NotificationsListBox;

        private bool _isComponentInitialized;

        public NotificationsListView()
        {
            base.ViewModel = Locator.Current.GetService<NotificationsListViewModel>();
            InitializeComponent();
            this.WhenActivated(SetupBindings);
        }

        [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
        [DebuggerNonUserCode]
        public void InitializeComponent()
        {
            if (!_isComponentInitialized)
            {
                _isComponentInitialized = true;
                Uri resourceLocator = new Uri("/ZTRecorder;component/views/notificationslistview.xaml", UriKind.Relative);
                Application.LoadComponent(this, resourceLocator);
            }
        }

        [DebuggerNonUserCode]
        [GeneratedCode("PresentationBuildTasks", "4.g.0.0")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        void IComponentConnector.Connect(int connectionId, object target)
        {
            switch (connectionId)
            {
                case 1:
                    MainGrid = (Grid)target;
                    break;
                case 2:
                    NotificationsListBox = (ListBox)target;
                    break;
                default:
                    _isComponentInitialized = true;
                    break;
            }
        }

        private void SetupBindings(CompositeDisposable disposables)
        {
            this.OneWayBind(ViewModel, vm => vm.Notifications, v => v.NotificationsListBox.ItemsSource).DisposeWith(disposables);
            this.OneWayBind(ViewModel, vm => vm.IsVisible, v => v.MainGrid.Visibility).DisposeWith(disposables);
        }
    }
}
