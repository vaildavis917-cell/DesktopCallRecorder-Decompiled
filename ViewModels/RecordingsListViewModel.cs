using System;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Linq;
using System.Runtime.CompilerServices;
using DynamicData;
using DynamicData.Binding;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace ZTRecorder.RxUiWpf.ViewModels;

public class RecordingsListViewModel : ReactiveObject
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();

		public static Func<_000F_2005, RecordingViewModel> _0003;

		[_0006_2009_2007(new byte[] { 0, 0, 1 })]
		public static Func<RecordingViewModel, IComparable> _0005;

		internal RecordingViewModel _0002(_000F_2005 _0002)
		{
			return new RecordingViewModel(_0002);
		}

		[return: _0006_2009_2007(1)]
		internal IComparable _0002(RecordingViewModel _0002)
		{
			return _0002.DateTimeOfCall;
		}
	}

	private SortExpressionComparer<RecordingViewModel> m__0002 = SortExpressionComparer<RecordingViewModel>.Descending(RecordingsListViewModel._0002._0002._0002);

	private readonly ReadOnlyObservableCollection<RecordingViewModel> _0003;

	private bool _0005;

	private bool _0008;

	private string _0006;

	private RecordingViewModel _000E;

	private bool _000F;

	public ReadOnlyObservableCollection<RecordingViewModel> Recordings => _0003;

	[Reactive]
	public bool ShowTips
	{
		[CompilerGenerated]
		get
		{
			return _0005;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0005, value, _0003_2007_2009._0002(530476619));
		}
	}

	[Reactive]
	public bool ShowRecordingList
	{
		[CompilerGenerated]
		get
		{
			return _0008;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0008, value, _0003_2007_2009._0002(530476636));
		}
	}

	[Reactive]
	public string RecPath
	{
		[CompilerGenerated]
		get
		{
			return _0006;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0006, value, _0003_2007_2009._0002(530476644));
		}
	}

	[Reactive]
	public RecordingViewModel Selected
	{
		[CompilerGenerated]
		get
		{
			return _000E;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000E, value, _0003_2007_2009._0002(530476786));
		}
	}

	[Reactive]
	public bool ListLoaded
	{
		[CompilerGenerated]
		get
		{
			return _000F;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000F, value, _0003_2007_2009._0002(530476662));
		}
	}

	public RecordingsListViewModel(_000F_2000_2009 recordingsManager, _0008_2005 recorderSettingsService)
	{
		recordingsManager._000F_2000_2009_200A_2007_200B_0002(_0002);
		ShowTips = true;
		recordingsManager._000F_2000_2009_200A_2007_200B_0002().Connect().ObserveOn(RxApp.MainThreadScheduler)
			.Transform(RecordingsListViewModel._0002._0002._0002)
			.Sort(this.m__0002)
			.Bind(out _0003)
			.Do(_0002)
			.Subscribe();
		recordingsManager._000F_2000_2009_200A_2007_200B_0002();
		Recordings.Subscribe(Observer.Create<RecordingViewModel>(_0002));
		if (_0003.Count > 0)
		{
			ShowTips = false;
			ShowRecordingList = true;
		}
		recorderSettingsService.Subscribe(Observer.Create<_000E_2005>(_0002));
	}

	private void _0002(object _0002, EventArgs _0003)
	{
		ListLoaded = true;
	}

	private void _0002(IChangeSet<RecordingViewModel, string> _0002)
	{
		ShowTips = false;
		ShowRecordingList = true;
	}

	private void _0002(RecordingViewModel _0002)
	{
		ShowTips = false;
		ShowRecordingList = true;
	}

	private void _0002(_000E_2005 _0002)
	{
		RecPath = _0002._0002_2000;
	}
}
