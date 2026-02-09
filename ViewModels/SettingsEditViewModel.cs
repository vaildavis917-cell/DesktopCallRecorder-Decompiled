using System;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reactive;
using System.Reflection;
using System.Runtime.CompilerServices;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using ZTRecorder.RxUiWpf.ActivationPro;

namespace ZTRecorder.RxUiWpf.ViewModels;

public class SettingsEditViewModel : ReactiveObject
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();

		public static Action _0003;

		internal void _0002()
		{
			Process.Start(_0003_2007_2009._0002(530475036));
		}
	}

	private sealed class _0003
	{
		public SettingsEditViewModel _0002;

		public _0008_2005 _0003;

		internal void _0002(_000E_2005 _0002)
		{
			this._0002.RecordingsPath = _0002._0002_2000;
			this._0002.RecorderOn = _0002._0003_2000;
			this._0002.TakeScreenshots = _0002._0005_2000;
			this._0002.AutoLaunch = _0002._0002();
			this._0002.StartMinimized = _0002._0006;
			this._0002.StartOfRecordingMessage = _0002._000E;
			this._0002.EndOfRecordingMessage = _0002._000F;
			this._0002.SampleRate = _0002._0003;
			this._0002.BitRate = _0002._0005;
			this._0002.Stereo = (_0002._0008 ? _0003_2007_2009._0002(530476933) : _0003_2007_2009._0002(530477040));
			this._0002.HideSplashScreen = _0002._0008();
			this._0002.AddMetaDataToFileName = _0002._0008_2000;
			this._0002.StealthMode = _0002._0003();
			this._0002.IsAudioGain = _0002._0006_2000;
			this._0002.IsEchoCancellationEnabled = _0002._000E_2000;
			this._0002.RecordWebBrowserCalls = _0002._000F_2000;
		}

		internal void _0002(_0002_2002_2009 _0002)
		{
			this._0002.IsPro = _0002._0002 == ActivationStateStatus.Activated;
			if (this._0002.IsPro && _0002._0008 < DateTime.UtcNow.AddDays(15.0).Date)
			{
				this._0002.StartMinimized = false;
				_0003._0008_2005_200A_2007_200B_0002(this._0002._0002());
			}
		}

		internal void _0002(string _0002)
		{
			_0003._0008_2005_200A_2007_200B_0002(_0002);
		}
	}

	private sealed class _0005
	{
		public bool _0002;

		public _0003 _0003;

		internal void _0002((string, bool, bool, bool, bool, bool, bool) _0002)
		{
			if (this._0002)
			{
				this._0003._0003._0008_2005_200A_2007_200B_0002(this._0003._0002._0002());
			}
		}

		internal void _0002((bool, bool, int, int, string, bool, bool) _0002)
		{
			if (this._0002)
			{
				this._0003._0003._0008_2005_200A_2007_200B_0002(this._0003._0002._0002());
			}
		}

		internal void _0002(bool _0002)
		{
			if (this._0002)
			{
				this._0003._0003._0008_2005_200A_2007_200B_0002(this._0003._0002._0002());
			}
		}

		internal void _0003(bool _0002)
		{
			if (this._0002)
			{
				this._0003._0003._0008_2005_200A_2007_200B_0002(_0002);
			}
		}
	}

	private readonly ReactiveCommand<Unit, Unit> m__0002;

	public Action<string> SetStealthModePassword;

	private string m__0003;

	private bool m__0005;

	private bool _0008;

	private bool _0006;

	private bool _000E;

	private bool _000F;

	private bool _0002_2000;

	private int _0003_2000;

	private int _0005_2000;

	private string _0008_2000;

	private bool _0006_2000;

	private bool _000E_2000;

	private bool _000F_2000;

	private bool _0002_2001;

	private bool _0003_2001;

	private bool _0005_2001;

	private bool _0008_2001;

	[Reactive]
	public string RecordingsPath
	{
		[CompilerGenerated]
		get
		{
			return this.m__0003;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref this.m__0003, value, _0003_2007_2009._0002(530504218));
		}
	}

	[Reactive]
	public bool RecorderOn
	{
		[CompilerGenerated]
		get
		{
			return this.m__0005;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref this.m__0005, value, _0003_2007_2009._0002(530504323));
		}
	}

	[Reactive]
	public bool TakeScreenshots
	{
		[CompilerGenerated]
		get
		{
			return _0008;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0008, value, _0003_2007_2009._0002(530476952));
		}
	}

	[Reactive]
	public bool AutoLaunch
	{
		[CompilerGenerated]
		get
		{
			return _0006;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0006, value, _0003_2007_2009._0002(530476962));
		}
	}

	[Reactive]
	public bool StartMinimized
	{
		[CompilerGenerated]
		get
		{
			return _000E;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000E, value, _0003_2007_2009._0002(530504357));
		}
	}

	[Reactive]
	public bool StartOfRecordingMessage
	{
		[CompilerGenerated]
		get
		{
			return _000F;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000F, value, _0003_2007_2009._0002(530504368));
		}
	}

	[Reactive]
	public bool EndOfRecordingMessage
	{
		[CompilerGenerated]
		get
		{
			return _0002_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0002_2000, value, _0003_2007_2009._0002(530504274));
		}
	}

	[Reactive]
	public int SampleRate
	{
		[CompilerGenerated]
		get
		{
			return _0003_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0003_2000, value, _0003_2007_2009._0002(530504584));
		}
	}

	[Reactive]
	public int BitRate
	{
		[CompilerGenerated]
		get
		{
			return _0005_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0005_2000, value, _0003_2007_2009._0002(530504694));
		}
	}

	[Reactive]
	public string Stereo
	{
		[CompilerGenerated]
		get
		{
			return _0008_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0008_2000, value, _0003_2007_2009._0002(530504338));
		}
	}

	[Reactive]
	public bool HideSplashScreen
	{
		[CompilerGenerated]
		get
		{
			return _0006_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0006_2000, value, _0003_2007_2009._0002(530503799));
		}
	}

	[Reactive]
	public bool AddMetaDataToFileName
	{
		[CompilerGenerated]
		get
		{
			return _000E_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000E_2000, value, _0003_2007_2009._0002(530504310));
		}
	}

	[Reactive]
	public bool StealthMode
	{
		[CompilerGenerated]
		get
		{
			return _000F_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000F_2000, value, _0003_2007_2009._0002(530503924));
		}
	}

	[Reactive]
	public bool IsEchoCancellationEnabled
	{
		[CompilerGenerated]
		get
		{
			return _0002_2001;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0002_2001, value, _0003_2007_2009._0002(530476977));
		}
	}

	[Reactive]
	public bool IsAudioGain
	{
		[CompilerGenerated]
		get
		{
			return _0003_2001;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0003_2001, value, _0003_2007_2009._0002(530476881));
		}
	}

	[Reactive]
	public bool IsPro
	{
		[CompilerGenerated]
		get
		{
			return _0005_2001;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0005_2001, value, _0003_2007_2009._0002(530475605));
		}
	}

	[Reactive]
	public bool RecordWebBrowserCalls
	{
		[CompilerGenerated]
		get
		{
			return _0008_2001;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0008_2001, value, _0003_2007_2009._0002(530476927));
		}
	}

	public ReactiveCommand<Unit, Unit> GoToWebsiteCommand
	{
		[CompilerGenerated]
		get
		{
			return this.m__0002;
		}
	}

	public SettingsEditViewModel(_0002_2003_2009 proActivatorObservable, _0008_2005 recorderSettingsService)
	{
		_0003 obj = new _0003
		{
			_0003 = recorderSettingsService
		};
		base._002Ector();
		obj._0002 = this;
		_0005 obj2 = new _0005();
		obj2._0003 = obj;
		obj2._0002 = false;
		obj2._0003._0003.Subscribe(Observer.Create<_000E_2005>(obj2._0003._0002));
		proActivatorObservable.Subscribe(Observer.Create<_0002_2002_2009>(obj2._0003._0002));
		ParameterExpression parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530465896));
		Expression<Func<SettingsEditViewModel, string>> property = Expression.Lambda<Func<SettingsEditViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530465896));
		Expression<Func<SettingsEditViewModel, bool>> property2 = Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530465896));
		Expression<Func<SettingsEditViewModel, bool>> property3 = Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530465896));
		Expression<Func<SettingsEditViewModel, bool>> property4 = Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530465896));
		Expression<Func<SettingsEditViewModel, bool>> property5 = Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530465896));
		Expression<Func<SettingsEditViewModel, bool>> property6 = Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530465896));
		this.WhenAnyValue(property, property2, property3, property4, property5, property6, Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).Subscribe(obj2._0002);
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530465896));
		Expression<Func<SettingsEditViewModel, bool>> property7 = Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530465896));
		Expression<Func<SettingsEditViewModel, bool>> property8 = Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530465896));
		Expression<Func<SettingsEditViewModel, int>> property9 = Expression.Lambda<Func<SettingsEditViewModel, int>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530465896));
		Expression<Func<SettingsEditViewModel, int>> property10 = Expression.Lambda<Func<SettingsEditViewModel, int>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530465896));
		Expression<Func<SettingsEditViewModel, string>> property11 = Expression.Lambda<Func<SettingsEditViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530465896));
		Expression<Func<SettingsEditViewModel, bool>> property12 = Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530465896));
		this.WhenAnyValue(property7, property8, property9, property10, property11, property12, Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).Subscribe(obj2._0002);
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530465896));
		this.WhenAnyValue(Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).Subscribe(obj2._0002);
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530465896));
		this.WhenAnyValue(Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).Subscribe(obj2._0003);
		this.m__0002 = ReactiveCommand.Create(SettingsEditViewModel._0002._0002._0002);
		SetStealthModePassword = obj2._0003._0002;
		obj2._0002 = true;
	}

	private _000E_2005 _0002()
	{
		_000E_2005 obj = new _000E_2005();
		obj._0002_2000 = RecordingsPath;
		obj._0003_2000 = RecorderOn;
		obj._0005_2000 = TakeScreenshots;
		obj._0006 = StartMinimized;
		obj._0002(AutoLaunch);
		obj._000E = StartOfRecordingMessage;
		obj._000F = EndOfRecordingMessage;
		obj._0003 = SampleRate;
		obj._0005 = BitRate;
		obj._0008 = Stereo == _0003_2007_2009._0002(530476933);
		obj._0005(HideSplashScreen);
		obj._0008_2000 = AddMetaDataToFileName;
		obj._0006_2000 = IsAudioGain;
		obj._000E_2000 = IsEchoCancellationEnabled;
		obj._000F_2000 = RecordWebBrowserCalls;
		return obj;
	}
}
