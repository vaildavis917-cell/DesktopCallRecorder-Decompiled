using System;
using System.Reactive;
using System.Runtime.CompilerServices;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using ZTRecorder.RxUiWpf.ActivationPro;

namespace ZTRecorder.RxUiWpf.ViewModels;

public class RenewAlertViewModel : ReactiveObject
{
	public const int DAYS_BEFORE_EXPIRATION = 15;

	private string m__0002;

	private readonly ReactiveCommand<Unit, Unit> _0003;

	private bool _0005;

	private bool _0008;

	private string _0006;

	private string _000E;

	private string _000F;

	[Reactive]
	public bool IsExpiring
	{
		[CompilerGenerated]
		get
		{
			return _0005;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0005, value, _0003_2007_2009._0002(530476549));
		}
	}

	[Reactive]
	public bool IsExpired
	{
		[CompilerGenerated]
		get
		{
			return _0008;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0008, value, _0003_2007_2009._0002(530475838));
		}
	}

	[Reactive]
	public string DaysLeft
	{
		[CompilerGenerated]
		get
		{
			return _0006;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0006, value, _0003_2007_2009._0002(530476564));
		}
	}

	[Reactive]
	public string ExpirationDate
	{
		[CompilerGenerated]
		get
		{
			return _000E;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000E, value, _0003_2007_2009._0002(530476581));
		}
	}

	[Reactive]
	public string RenewNowButtonText
	{
		[CompilerGenerated]
		get
		{
			return _000F;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000F, value, _0003_2007_2009._0002(530476592));
		}
	}

	public ReactiveCommand<Unit, Unit> GotoRenewCommand
	{
		[CompilerGenerated]
		get
		{
			return _0003;
		}
	}

	public RenewAlertViewModel(_0002_2003_2009 proActivatorObservable)
	{
		proActivatorObservable.Subscribe(_0002);
		_0003 = ReactiveCommand.Create(_0002);
	}

	private void _0002(_0002_2002_2009 _0002)
	{
		IsExpired = false;
		IsExpiring = false;
		if (!_0002._000E)
		{
			if (_0002._0002 == ActivationStateStatus.Expired)
			{
				IsExpired = true;
				DaysLeft = string.Empty;
				this.m__0002 = _0002._0005;
			}
			else if (_0002._0002 == ActivationStateStatus.Activated && _0002._0008.Date < DateTime.UtcNow.AddDays(15.0).Date)
			{
				IsExpiring = true;
				ExpirationDate = _0002._0008.ToString(_0003_2007_2009._0002(530477015));
				int days = (_0002._0008.Date - DateTime.Now.Date).Days;
				DaysLeft = string.Format(_0003_2007_2009._0002(530484263), days, (days == 1) ? _0003_2007_2009._0002(530477050) : _0003_2007_2009._0002(530477029));
				this.m__0002 = _0002._0005;
			}
		}
	}

	private void _0002()
	{
		_000E_2004_2009._0002(this.m__0002);
	}
}
