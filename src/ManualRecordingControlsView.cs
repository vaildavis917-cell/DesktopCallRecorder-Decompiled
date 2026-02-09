'''
using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using MahApps.Metro.Controls;
using ReactiveUI;
using ZTRecorder.RxUiWpf.ViewModels;

namespace ZTRecorder.Views
{
    public sealed class ManualRecordingControlsView : ReactiveUserControl<ManualRecordingControlsViewModel>, IComponentConnector
    {
        internal DockPanel MainDockPanel;

        internal ToggleSwitch IsRecordingToggleSwitch;

        internal Button StartStopButton;

        internal ComboBox AudioSourceComboBox;

        internal ComboBox VideoSourceComboBox;

        private bool _isInitialized;

        public ManualRecordingControlsView()
        {
            InitializeComponent();
            this.WhenActivated(SetupBindings);
        }

        [DebuggerNonUserCode]
        [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
        public void InitializeComponent()
        {
            if (!_isInitialized)
            {
                _isInitialized = true;
                Uri resourceLocator = new Uri("/ZTRecorder;component/views/manualrecordingcontrolsview.xaml", UriKind.Relative);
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
                    MainDockPanel = (DockPanel)target;
                    break;
                case 2:
                    IsRecordingToggleSwitch = (ToggleSwitch)target;
                    break;
                case 3:
                    StartStopButton = (Button)target;
                    break;
                case 4:
                    AudioSourceComboBox = (ComboBox)target;
                    break;
                case 5:
                    VideoSourceComboBox = (ComboBox)target;
                    break;
                default:
                    _isInitialized = true;
                    break;
            }
        }

        private void SetupBindings(CompositeDisposable disposables)
        {
            this.OneWayBind(ViewModel, vm => vm.IsVisible, view => view.MainDockPanel.Visibility).DisposeWith(disposables);
            this.Bind(ViewModel, vm => vm.IsRecording, view => view.IsRecordingToggleSwitch.IsChecked).DisposeWith(disposables);
            this.OneWayBind(ViewModel, vm => vm.AudioSources, view => view.AudioSourceComboBox.ItemsSource).DisposeWith(disposables);
            this.OneWayBind(ViewModel, vm => vm.VideoSources, view => view.VideoSourceComboBox.ItemsSource).DisposeWith(disposables);
            this.Bind(ViewModel, vm => vm.SelectedAudioSource, view => view.AudioSourceComboBox.SelectedItem).DisposeWith(disposables);
            this.Bind(ViewModel, vm => vm.SelectedVideoSource, view => view.VideoSourceComboBox.SelectedItem).DisposeWith(disposables);
            this.BindCommand(ViewModel, vm => vm.ToggleRecordingCommand, view => view.StartStopButton).DisposeWith(disposables);
        }
    }
}
''')) Tobias: 2024-07-16T19:43:03.951Z
Okay, I have analyzed the C# code. It
