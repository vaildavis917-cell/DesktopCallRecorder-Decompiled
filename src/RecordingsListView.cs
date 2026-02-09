_# Deobfuscated by Manus
using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ReactiveUI;
using Splat;
using ZTRecorder.RxUiWpf.ViewModels;

namespace ZTRecorder.Views;

/// <summary>
/// Represents the view for displaying a list of recordings.
/// It is a ReactiveUI user control that binds to a RecordingsListViewModel.
/// </summary>
public sealed class RecordingsListView : ReactiveUserControl<RecordingsListViewModel>, IViewFor<RecordingsListViewModel>, IComponentConnector
{
    // This class seems to be a compiler-generated helper, possibly for serialization.
    // Given its minimal nature, renaming it to a more generic internal helper name.
    [Serializable]
    private sealed class AnonymousObserver
    {
        public static readonly AnonymousObserver Instance = new();
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
        "ViewModel",
        typeof(RecordingsListViewModel),
        typeof(RecordingsListView));

    private IDisposable _collectionChangedSubscription;

    internal Grid MainGrid;

    internal TextBlock TitleTextBlock;

    internal ListBox RecordingsListBox;

    private bool _isComponentInitialized;

    public new RecordingsListViewModel ViewModel
    {
        get => (RecordingsListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public RecordingsListView()
    {
        ViewModel = Locator.Current.GetService<RecordingsListViewModel>();
        InitializeComponent();

        this.WhenActivated(disposables =>
        {
            // Bind ViewModel properties to the View
            BindViewModel(disposables);

            // Set up cleanup logic for when the view is deactivated
            Disposable.Create(() => TeardownCollectionChangedHandling()).DisposeWith(disposables);
        });

        // Throttle the handling of collection changes to avoid excessive UI updates.
        IObservable<EventPattern<NotifyCollectionChangedEventArgs>> collectionChangedObservable = Observable.FromEventPattern<NotifyCollectionChangedEventHandler, NotifyCollectionChangedEventArgs>(
            handler => AttachCollectionChangedHandler(handler),
            handler => DetachCollectionChangedHandler(handler));

        _collectionChangedSubscription = collectionChangedObservable
            .Throttle(TimeSpan.FromSeconds(0.2)) // Reduced throttle for better responsiveness
            .Subscribe(HandleThrottledCollectionChange);
    }

    // Explicit implementation for IViewFor.ViewModel
    object IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (RecordingsListViewModel)value;
    }

    private void TeardownCollectionChangedHandling()
    {
        if (RecordingsListBox?.Items is INotifyCollectionChanged notifyCollection)
        {
            notifyCollection.CollectionChanged -= OnItemsCollectionChanged;
        }
        _collectionChangedSubscription?.Dispose();
    }

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
    public void InitializeComponent()
    {
        if (!_isComponentInitialized)
        {
            _isComponentInitialized = true;
            Uri resourceLocator = new Uri("/ZTRecorder.Desktop;component/views/recordingslistview.xaml", UriKind.Relative);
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
                MainGrid = (Grid)target;
                break;
            case 2:
                TitleTextBlock = (TextBlock)target;
                break;
            case 3:
                RecordingsListBox = (ListBox)target;
                if (RecordingsListBox.Items is INotifyCollectionChanged notifyCollection)
                {
                    notifyCollection.CollectionChanged += OnItemsCollectionChanged;
                }
                break;
            default:
                _isComponentInitialized = true;
                break;
        }
    }

    /// <summary>
    /// Sets up one-way bindings from the ViewModel to the View.
    /// </summary>
    private void BindViewModel(CompositeDisposable disposables)
    {
        // Bind ViewModel.Recordings to the ListBox's ItemsSource
        this.OneWayBind(ViewModel, 
            vm => vm.Recordings, 
            view => view.RecordingsListBox.ItemsSource)
            .DisposeWith(disposables);

        // Bind ViewModel.IsLoading to the visibility of the main grid (inverted)
        this.OneWayBind(ViewModel, 
            vm => vm.IsLoading, 
            view => view.MainGrid.Visibility, 
            isLoading => isLoading ? Visibility.Collapsed : Visibility.Visible)
            .DisposeWith(disposables);

        // Bind ViewModel.StatusText to the title TextBlock
        this.OneWayBind(ViewModel, 
            vm => vm.StatusText, 
            view => view.TitleTextBlock.Text)
            .DisposeWith(disposables);

        // Bind ViewModel.HasRecordings to the visibility of the ListBox
        this.OneWayBind(ViewModel, 
            vm => vm.HasRecordings, 
            view => view.RecordingsListBox.Visibility, 
            hasRecordings => hasRecordings ? Visibility.Visible : Visibility.Collapsed)
            .DisposeWith(disposables);
    }

    private void AttachCollectionChangedHandler(NotifyCollectionChangedEventHandler handler)
    {
        if (RecordingsListBox?.Items is INotifyCollectionChanged notifyCollection)
        {
            notifyCollection.CollectionChanged += handler;
        }
    }

    private void DetachCollectionChangedHandler(NotifyCollectionChangedEventHandler handler)
    {
        if (RecordingsListBox?.Items is INotifyCollectionChanged notifyCollection)
        {
            notifyCollection.CollectionChanged -= handler;
        }
    }

    private void HandleThrottledCollectionChange(EventPattern<NotifyCollectionChangedEventArgs> eventPattern)
    {
        // This method is called after a throttle period. The actual logic is in OnItemsCollectionChanged.
        // We can add post-scroll logic here if needed in the future.
    }

    /// <summary>
    /// Handles the CollectionChanged event to scroll new items into view.
    /// </summary>
    private void OnItemsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.Action == NotifyCollectionChangedAction.Add && e.NewItems != null && e.NewItems.Count > 0)
        {
            RecordingsListBox.ScrollIntoView(e.NewItems[0]);
        }
    }
}
_
