using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reflection;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Markup;
using ReactiveUI;
using ZTRecorder.RxUiWpf.ViewModels;

namespace ZTRecorder.Views;

public sealed class FolderAccessView : ReactiveUserControl<FolderAccessViewModel>, IComponentConnector
{
    [Serializable]
    private sealed class ActivationActions
    {
        public static readonly ActivationActions Instance = new ActivationActions();
    }

    internal Run folderPathRun;

    private bool _isInitialized;

    public FolderAccessView()
    {
        InitializeComponent();
        this.WhenActivated(disposables => BindViewModel(disposables));
    }

    [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
    [DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (!_isInitialized)
        {
            _isInitialized = true;
            Uri resourceLocator = new Uri("Views/FolderAccessView.xaml", UriKind.Relative);
            Application.LoadComponent(this, resourceLocator);
        }
    }

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
    [EditorBrowsable(EditorBrowsableState.Never)]
    void IComponentConnector.Connect(int connectionId, object target)
    {
        if (connectionId == 1)
        {
            folderPathRun = (Run)target;
        }
        else
        {
            _isInitialized = true;
        }
    }

    private void BindViewModel(CompositeDisposable disposables)
    {
        this.OneWayBind(ViewModel, 
            vm => vm.FolderPath, 
            view => view.folderPathRun.Text)
            .DisposeWith(disposables);

        this.BindCommand(ViewModel, 
            vm => vm.OpenFolderCommand, 
            view => view.folderPathRun)
            .DisposeWith(disposables);
    }
}
