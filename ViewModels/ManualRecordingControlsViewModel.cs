using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reactive;
using System.Reactive.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace ZTRecorder.RxUiWpf.ViewModels;

public class ManualRecordingControlsViewModel : ReactiveObject
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();
	}

	private sealed class _0003
	{
		public ManualRecordingControlsViewModel _0002;

		public _0008_2005 _0003;

		public _0005_2004 _0005;

		internal void _0002(_000E_2005 _0002)
		{
			this._0002.RecorderOn = _0002._0003_2000;
		}

		internal void _0002(bool _0002)
		{
			_000E_2005 obj = _0003._0008_2005_200A_2007_200B_0003();
			obj._0003_2000 = _0002;
			_0003._0008_2005_200A_2007_200B_0002(obj);
		}

		internal void _0002(_0003_2005_2009 _0002)
		{
			this._0002.micList = _0002._0002;
			this._0002.spkList = _0002._0003;
			if (string.IsNullOrEmpty(this._0002.SelectedMic) || !_0002._0002.Contains(this._0002.SelectedMic))
			{
				this._0002.SelectedMic = _0002._0005;
			}
			if (string.IsNullOrEmpty(this._0002.SelectedSpk) || !_0002._0003.Contains(this._0002.SelectedSpk))
			{
				this._0002.SelectedSpk = _0002._0008;
			}
		}

		internal void _0002(_0006_2004 _0002)
		{
			if (_0002._0003.HasValue)
			{
				this._0002.IsVisible = false;
			}
			else
			{
				this._0002.IsVisible = true;
			}
		}

		internal void _0002()
		{
			_0005._0005_2004_200A_2007_200B_0002(this._0002.SelectedMic, this._0002.SelectedSpk);
		}
	}

	private bool m__0002;

	private ReactiveCommand<Unit, Unit> m__0003;

	private List<string> _0005;

	private List<string> _0008;

	private bool _0006;

	private string _000E;

	private string _000F;

	[Reactive]
	public List<string> micList
	{
		[CompilerGenerated]
		get
		{
			return _0005;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0005, value, _0003_2007_2009._0002(530476386));
		}
	}

	[Reactive]
	public List<string> spkList
	{
		[CompilerGenerated]
		get
		{
			return _0008;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0008, value, _0003_2007_2009._0002(530476404));
		}
	}

	public bool IsVisible
	{
		get
		{
			return this.m__0002;
		}
		set
		{
			this.RaiseAndSetIfChanged(ref this.m__0002, value, _0003_2007_2009._0002(530476294));
		}
	}

	[Reactive]
	public bool RecorderOn
	{
		[CompilerGenerated]
		get
		{
			return _0006;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0006, value, _0003_2007_2009._0002(530504323));
		}
	}

	[Reactive]
	public string SelectedMic
	{
		[CompilerGenerated]
		get
		{
			return _000E;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000E, value, _0003_2007_2009._0002(530476310));
		}
	}

	[Reactive]
	public string SelectedSpk
	{
		[CompilerGenerated]
		get
		{
			return _000F;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000F, value, _0003_2007_2009._0002(530476324));
		}
	}

	public ReactiveCommand<Unit, Unit> StartRecordingManually
	{
		[CompilerGenerated]
		get
		{
			return this.m__0003;
		}
		[CompilerGenerated]
		set
		{
			this.m__0003 = value;
		}
	}

	public ManualRecordingControlsViewModel(_0008_2005_2009 audioLister, _0008_2005 recorderSettingsService, _0005_2004 appWatcher)
	{
		_0003 obj = new _0003
		{
			_0003 = recorderSettingsService,
			_0005 = appWatcher
		};
		base._002Ector();
		obj._0002 = this;
		IsVisible = true;
		micList = new List<string>();
		spkList = new List<string>();
		obj._0003.Subscribe(Observer.Create<_000E_2005>(obj._0002));
		ParameterExpression parameterExpression = Expression.Parameter(typeof(ManualRecordingControlsViewModel), _0003_2007_2009._0002(530465896));
		this.WhenAnyValue(Expression.Lambda<Func<ManualRecordingControlsViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).Subscribe(obj._0002);
		IObserver<_0003_2005_2009> observer = Observer.Create<_0003_2005_2009>(obj._0002);
		audioLister.ObserveOn(RxApp.MainThreadScheduler).Subscribe(observer);
		IObserver<_0006_2004> observer2 = Observer.Create<_0006_2004>(obj._0002);
		obj._0005.ObserveOn(RxApp.MainThreadScheduler).Subscribe(observer2);
		StartRecordingManually = ReactiveCommand.Create(obj._0002);
	}
}
