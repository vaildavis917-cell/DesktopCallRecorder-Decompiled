using System;
using System.Globalization;
using System.Reactive;
using System.Reactive.Linq;
using System.Runtime.CompilerServices;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace ZTRecorder.RxUiWpf.ViewModels;

public class CurrentRecordingViewModel : ReactiveObject
{
	private sealed class _0002
	{
		public _0005_2004 _0002;

		public CurrentRecordingViewModel _0003;

		internal void _0002()
		{
			this._0002._0005_2004_200A_2007_200B_0003();
			this._0003.PauseVisible = false;
			this._0003.StartVisible = true;
			this._0003.StopVisible = true;
		}

		internal void _0003()
		{
			this._0002._0005_2004_200A_2007_200B_0002();
			this._0003.PauseVisible = true;
			this._0003.StartVisible = false;
			this._0003.StopVisible = true;
		}

		internal void _0005()
		{
			this._0002._0005_2004_200A_2007_200B_0005();
			this._0003.PauseVisible = false;
			this._0003.StartVisible = false;
			this._0003.StopVisible = false;
		}

		internal void _0002(_000E_2005 _0002)
		{
			this._0003.m__0003 = _0002._0005 * 1000;
		}

		internal void _0002(_0006_2004 _0002)
		{
			if (_0002._0003.HasValue)
			{
				_0002_2005 value = _0002._0003.Value;
				this._0003.IsOnCall = true;
				string text = value._0003._0003();
				this._0003.CallStatus = ((value._0003 != (_0006_2001)4) ? (text + _0003_2007_2009._0002(530470820)) : _0003_2007_2009._0002(530470787));
				if (value._0008.HasValue)
				{
					_0005_2006 value2 = value._0008.Value;
					if (value2._000F >= 5000)
					{
						if (value2._0006)
						{
							this._0003._0003();
						}
						else if (value2._0008)
						{
							this._0003.RecStatus = _0003_2007_2009._0002(530470832);
							this._0003.RecSize = string.Empty;
							this._0003.RecTime = this._0003._0002(value2._000F, this._0003.m__0003);
							this._0003.PauseVisible = false;
							this._0003.StopVisible = true;
							this._0003.StartVisible = true;
						}
						else
						{
							this._0003.RecStatus = _0003_2007_2009._0002(530470745);
							this._0003.RecSize = ((value2._000F < 1048576) ? (_0003_2007_2009._0002(530470761) + value2._000F / 1024 + _0003_2007_2009._0002(530470664)) : (_0003_2007_2009._0002(530470761) + string.Format(CultureInfo.CurrentCulture, _0003_2007_2009._0002(530470753), (double)value2._000F / 1048576.0) + _0003_2007_2009._0002(530470770)));
							this._0003.RecTime = this._0003._0002(value2._000F, this._0003.m__0003);
							this._0003.PauseVisible = true;
							this._0003.StopVisible = true;
							this._0003.StartVisible = false;
						}
					}
				}
				else
				{
					this._0003._0003();
				}
			}
			else
			{
				this._0003._0002();
			}
		}
	}

	private int m__0002;

	private int m__0003 = 64000;

	private readonly ReactiveCommand<Unit, Unit> _0005;

	private readonly ReactiveCommand<Unit, Unit> _0008;

	private readonly ReactiveCommand<Unit, Unit> _0006;

	private bool _000E;

	private string _000F;

	private string _0002_2000;

	private string _0003_2000;

	private string _0005_2000;

	private bool _0008_2000;

	private bool _0006_2000;

	private bool _000E_2000;

	[Reactive]
	public bool IsOnCall
	{
		[CompilerGenerated]
		get
		{
			return _000E;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000E, value, _0003_2007_2009._0002(530470686));
		}
	}

	[Reactive]
	public string CallStatus
	{
		[CompilerGenerated]
		get
		{
			return _000F;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000F, value, _0003_2007_2009._0002(530470703));
		}
	}

	[Reactive]
	public string RecStatus
	{
		[CompilerGenerated]
		get
		{
			return _0002_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0002_2000, value, _0003_2007_2009._0002(530470718));
		}
	}

	[Reactive]
	public string RecSize
	{
		[CompilerGenerated]
		get
		{
			return _0003_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0003_2000, value, _0003_2007_2009._0002(530475214));
		}
	}

	[Reactive]
	public string RecTime
	{
		[CompilerGenerated]
		get
		{
			return _0005_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0005_2000, value, _0003_2007_2009._0002(530475200));
		}
	}

	[Reactive]
	public bool PauseVisible
	{
		[CompilerGenerated]
		get
		{
			return _0008_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0008_2000, value, _0003_2007_2009._0002(530475218));
		}
	}

	[Reactive]
	public bool StartVisible
	{
		[CompilerGenerated]
		get
		{
			return _0006_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0006_2000, value, _0003_2007_2009._0002(530475263));
		}
	}

	[Reactive]
	public bool StopVisible
	{
		[CompilerGenerated]
		get
		{
			return _000E_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000E_2000, value, _0003_2007_2009._0002(530475148));
		}
	}

	public ReactiveCommand<Unit, Unit> PauseCommand
	{
		[CompilerGenerated]
		get
		{
			return _0005;
		}
	}

	public ReactiveCommand<Unit, Unit> StartCommand
	{
		[CompilerGenerated]
		get
		{
			return _0008;
		}
	}

	public ReactiveCommand<Unit, Unit> StopCommand
	{
		[CompilerGenerated]
		get
		{
			return _0006;
		}
	}

	public CurrentRecordingViewModel(_0005_2004 appWatcher, _0008_2005 recorderSettingsService)
	{
		_0002 obj = new _0002
		{
			_0002 = appWatcher
		};
		base._002Ector();
		obj._0003 = this;
		_0005 = ReactiveCommand.Create(obj._0002);
		_0008 = ReactiveCommand.Create(obj._0003);
		_0006 = ReactiveCommand.Create(obj._0005);
		this.m__0003 = recorderSettingsService._0008_2005_200A_2007_200B_0003()._0005 * 1000;
		IObserver<_000E_2005> observer = Observer.Create<_000E_2005>(obj._0002);
		recorderSettingsService.ObserveOn(RxApp.MainThreadScheduler).Subscribe(observer);
		IObserver<_0006_2004> observer2 = Observer.Create<_0006_2004>(obj._0002);
		obj._0002.ObserveOn(RxApp.MainThreadScheduler).Subscribe(observer2);
	}

	private string _0002(long _0002, int _0003)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(_0002 * 8 / _0003);
		return this._0002(timeSpan);
	}

	private string _0002(TimeSpan _0002)
	{
		string text = string.Format(_0003_2007_2009._0002(530475162), (_0002.Duration().Hours > 0) ? string.Format(_0003_2007_2009._0002(530475178), _0002.Hours, (_0002.Hours == 1) ? string.Empty : _0003_2007_2009._0002(530475189)) : string.Empty, (_0002.Duration().Minutes > 0) ? string.Format(_0003_2007_2009._0002(530475085), _0002.Minutes, (_0002.Minutes == 1) ? string.Empty : _0003_2007_2009._0002(530475189)) : string.Empty, (_0002.Duration().Hours <= 0 && _0002.Duration().Seconds > 0) ? string.Format(_0003_2007_2009._0002(530475094), _0002.Seconds, (_0002.Seconds == 1) ? string.Empty : _0003_2007_2009._0002(530475189)) : string.Empty);
		if (text.EndsWith(_0003_2007_2009._0002(530500504)))
		{
			text = text.Substring(0, text.Length - 2);
		}
		if (string.IsNullOrEmpty(text))
		{
			text = _0003_2007_2009._0002(530475104);
		}
		return text;
	}

	private void _0002()
	{
		IsOnCall = false;
		CallStatus = string.Empty;
		RecStatus = string.Empty;
		RecSize = string.Empty;
		RecTime = string.Empty;
		PauseVisible = false;
		StartVisible = false;
		StopVisible = false;
	}

	private void _0003()
	{
		RecStatus = _0003_2007_2009._0002(530475120);
		PauseVisible = false;
		StartVisible = true;
		StopVisible = false;
		RecSize = string.Empty;
		RecTime = string.Empty;
	}
}
