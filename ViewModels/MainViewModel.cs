using System;
using System.Reactive;
using System.Reactive.Linq;
using System.Runtime.CompilerServices;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using ZTRecorder.RxUiWpf.ActivationPro;

namespace ZTRecorder.RxUiWpf.ViewModels;

public class MainViewModel : ReactiveObject
{
	private IObserver<_0002_2002_2009> m__0002;

	private IObserver<_000F_2002_2009> _0003;

	private string _0005 = _0003_2007_2009._0002(530476238) + string.Format(_0003_2007_2009._0002(530476241), typeof(MainViewModel).Assembly.GetName().Version.Major) + string.Format(_0003_2007_2009._0002(530466238), typeof(MainViewModel).Assembly.GetName().Version.Minor);

	private readonly bool _0008;

	private bool _0006;

	private readonly bool _000E;

	private _0002_2002_2009 _000F;

	private _000F_2002_2009 _0002_2000;

	private FairUsageViewModel _0003_2000;

	private RenewAlertViewModel _0005_2000;

	private NotificationsListViewModel _0008_2000;

	private MenuViewModel _0006_2000;

	private SettingsViewModel _000E_2000;

	private ManualRecordingControlsViewModel _000F_2000;

	private CurrentRecordingViewModel _0002_2001;

	private FolderAccessViewModel _0003_2001;

	private bool _0005_2001;

	private bool _0008_2001;

	public string Title
	{
		get
		{
			return _0005;
		}
		set
		{
			this.RaiseAndSetIfChanged(ref _0005, value, _0003_2007_2009._0002(530470246));
		}
	}

	[Reactive]
	public FairUsageViewModel FairUsageViewModelProp
	{
		[CompilerGenerated]
		get
		{
			return _0003_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0003_2000, value, _0003_2007_2009._0002(530476262));
		}
	}

	[Reactive]
	public RenewAlertViewModel RenewAlertViewModelProp
	{
		[CompilerGenerated]
		get
		{
			return _0005_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0005_2000, value, _0003_2007_2009._0002(530475804));
		}
	}

	[Reactive]
	public NotificationsListViewModel NotificationsListViewModel
	{
		[CompilerGenerated]
		get
		{
			return _0008_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0008_2000, value, _0003_2007_2009._0002(530476169));
		}
	}

	[Reactive]
	public MenuViewModel MenuViewModelProp
	{
		[CompilerGenerated]
		get
		{
			return _0006_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0006_2000, value, _0003_2007_2009._0002(530476200));
		}
	}

	[Reactive]
	public SettingsViewModel SettingsModelProp
	{
		[CompilerGenerated]
		get
		{
			return _000E_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000E_2000, value, _0003_2007_2009._0002(530476208));
		}
	}

	[Reactive]
	public ManualRecordingControlsViewModel ManualRecordingControlsViewModelProp
	{
		[CompilerGenerated]
		get
		{
			return _000F_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000F_2000, value, _0003_2007_2009._0002(530476120));
		}
	}

	[Reactive]
	public CurrentRecordingViewModel CurrentRecordingViewModelProp
	{
		[CompilerGenerated]
		get
		{
			return _0002_2001;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0002_2001, value, _0003_2007_2009._0002(530476045));
		}
	}

	[Reactive]
	public FolderAccessViewModel FolderAccessViewModelProp
	{
		[CompilerGenerated]
		get
		{
			return _0003_2001;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0003_2001, value, _0003_2007_2009._0002(530476073));
		}
	}

	public bool Outdated
	{
		[CompilerGenerated]
		get
		{
			return _0008;
		}
	}

	public bool IsPro
	{
		[CompilerGenerated]
		get
		{
			return _0006;
		}
		[CompilerGenerated]
		set
		{
			_0006 = value;
		}
	}

	[Reactive]
	public bool ShowFairUsage
	{
		[CompilerGenerated]
		get
		{
			return _0005_2001;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0005_2001, value, _0003_2007_2009._0002(530476489));
		}
	}

	[Reactive]
	public bool FairUsageRestrictionsNotApplied
	{
		[CompilerGenerated]
		get
		{
			return _0008_2001;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0008_2001, value, _0003_2007_2009._0002(530476501));
		}
	}

	public bool HideRecordings
	{
		[CompilerGenerated]
		get
		{
			return _000E;
		}
	}

	public MainViewModel(_0005_2004 appWatcher, _000E_2001_2009 trialChecker, _0002_2003_2009 proActivatorObservable, IFairUsageCalculator fairUsageCalculator, _0008_2005 recorderSettingsService)
	{
		_0008 = !trialChecker._000E_2001_2009_200A_2007_200B_0002();
		_000E = trialChecker._000E_2001_2009_200A_2007_200B_0002();
		FairUsageRestrictionsNotApplied = true;
		this.m__0002 = Observer.Create<_0002_2002_2009>(_0002);
		proActivatorObservable.ObserveOn(RxApp.MainThreadScheduler).Subscribe(this.m__0002);
		_0003 = Observer.Create<_000F_2002_2009>(_0002);
		fairUsageCalculator.ObserveOn(RxApp.MainThreadScheduler).Subscribe(_0003);
	}

	private void _0002(_0002_2002_2009 _0002)
	{
		string text = ((_0002._0002 == ActivationStateStatus.Activated) ? _0003_2007_2009._0002(530476477) : _0003_2007_2009._0002(530476431));
		text = ((_0002._0002 == ActivationStateStatus.Expired) ? _0003_2007_2009._0002(530476467) : text);
		_000F = _0002;
		try
		{
			IsPro = _0002._0002 == ActivationStateStatus.Activated;
			ShowFairUsage = _0002._0002 != ActivationStateStatus.Activated;
			if (_0002_2000 != null)
			{
				FairUsageRestrictionsNotApplied = _0002_2000._0002() || IsPro;
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine(ex.Message);
		}
		Title = _0003_2007_2009._0002(530476238) + string.Format(_0003_2007_2009._0002(530476241), typeof(MainViewModel).Assembly.GetName().Version.Major) + string.Format(_0003_2007_2009._0002(530476397), typeof(MainViewModel).Assembly.GetName().Version.Minor) + text;
	}

	private void _0002(_000F_2002_2009 _0002)
	{
		_0002_2000 = _0002;
		FairUsageRestrictionsNotApplied = _0002._0002() || IsPro;
	}
}
