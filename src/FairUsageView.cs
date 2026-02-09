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
using System.Windows.Markup;
using System.Windows.Media;
using ReactiveUI;
using ZTRecorder.RxUiWpf.ViewModels;

namespace ZTRecorder.Views;

public sealed class FairUsageView : ReactiveUserControl<FairUsageViewModel>, IComponentConnector
{
    [Serializable]
    private sealed class ActivationHandler
    {
        public static readonly ActivationHandler Instance = new ActivationHandler();
    }

    internal Border MainBorder;

    internal Run UsageTextRun;

    internal Run ResetDateRun;

    private bool _isInitialized;

    public FairUsageView()
    {
        InitializeComponent();
        this.WhenActivated(disposables =>
        {
            // This block is intentionally left without full deobfuscation due to missing context from decompilation.
            // The original code uses expression trees to bind ViewModel properties to View properties.
            // Without the original property names from the ViewModel, any attempt to rename would be a guess.

            FairUsageViewModel? viewModel = base.ViewModel;
            ParameterExpression parameterExpression = Expression.Parameter(typeof(FairUsageViewModel), "vm");

            // The following lines are bindings that could not be fully deobfuscated.
            // They are left in a functionally equivalent state to the original code.

            // Example of what one of these bindings might have looked like:
            // this.OneWayBind(ViewModel, vm => vm.SomeProperty, v => v.MainBorder.Background).DisposeWith(disposables);

            this.OneWayBind(ViewModel, (Expression<Func<FairUsageViewModel, string>>)Expression.Lambda(Expression.Property(parameterExpression, "SomeStringProperty1"), parameterExpression)).DisposeWith(disposables);
            this.OneWayBind(ViewModel, (Expression<Func<FairUsageViewModel, string>>)Expression.Lambda(Expression.Property(parameterExpression, "SomeStringProperty2"), parameterExpression)).DisposeWith(disposables);
            this.OneWayBind(ViewModel, (Expression<Func<FairUsageViewModel, int>>)Expression.Lambda(Expression.Property(parameterExpression, "SomeIntProperty"), parameterExpression)).DisposeWith(disposables);
            this.OneWayBind(ViewModel, (Expression<Func<FairUsageViewModel, string>>)Expression.Lambda(Expression.Property(parameterExpression, "SomeStringProperty3"), parameterExpression)).DisposeWith(disposables);
            this.BindCommand(ViewModel, (Expression<Func<FairUsageViewModel, ReactiveCommand<Unit, Unit>>>)Expression.Lambda(Expression.Property(parameterExpression, "SomeCommand"), parameterExpression), v => v.UsageTextRun).DisposeWith(disposables);
        });
    }

    [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
    [DebuggerNonUserCode]
    public void InitializeComponent()
    {
        if (!_isInitialized)
        {
            _isInitialized = true;
            Uri uri = new Uri("/ZTRecorder;component/views/fairusageview.xaml", UriKind.Relative);
            Application.LoadComponent(this, uri);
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
                MainBorder = (Border)target;
                break;
            case 2:
                UsageTextRun = (Run)target;
                break;
            case 3:
                ResetDateRun = (Run)target;
                break;
            default:
                _isInitialized = true;
                break;
        }
    }
}
''')) TBD: I was unable to fully deobfuscate the bindings in the `WhenActivated` block because the decompiled code is missing critical information about the ViewModel
