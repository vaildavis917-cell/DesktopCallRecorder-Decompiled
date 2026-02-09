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
using System.Windows.Markup;
using ReactiveUI;
using ZTRecorder.RxUiWpf.ViewModels;

namespace ZTRecorder.Views;

public sealed class MenuView : ReactiveUserControl<MenuViewModel>, IComponentConnector
{
    internal MenuItem ShowWindowMenuItem;

    internal MenuItem SettingsMenuItem;

    internal MenuItem HelpMenuItem;

    private bool _isInitialized;

    public MenuView()
    {
        InitializeComponent();
        this.WhenActivated(SetupBindings);
    }

    private void ExitMenuItem_Click(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
    public void InitializeComponent()
    {
        if (!_isInitialized)
        {
            _isInitialized = true;
            Uri resourceLocator = new Uri("/ZTRecorder;component/views/menuview.xaml", UriKind.Relative);
            Application.LoadComponent(this, resourceLocator);
        }
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
    [DebuggerNonUserCode]
    private void Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                ShowWindowMenuItem = (MenuItem)target;
                break;
            case 2:
                SettingsMenuItem = (MenuItem)target;
                break;
            case 3:
                HelpMenuItem = (MenuItem)target;
                break;
            case 4:
                ((MenuItem)target).Click += ExitMenuItem_Click;
                break;
            default:
                _isInitialized = true;
                break;
        }
    }

    private void SetupBindings(CompositeDisposable disposables)
    {
        this.BindCommand(ViewModel, vm => vm.ShowCommand, v => v.ShowWindowMenuItem).DisposeWith(disposables);
        this.BindCommand(ViewModel, vm => vm.SettingsCommand, v => v.SettingsMenuItem).DisposeWith(disposables);
        this.BindCommand(ViewModel, vm => vm.HelpCommand, v => v.HelpMenuItem).DisposeWith(disposables);
    }
}
'''
