using System;
using System.Reactive;
using System.Runtime.CompilerServices;
using System.Windows;
using _002D;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using Splat;

namespace ZTRecorder.RxUiWpf.ViewModels;

public class SettingsViewModel : ReactiveObject
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();

		public static Action _0003;

		internal void _0002()
		{
			((Window)Locator.Current.GetService<lIl11lilI1ll>()).ShowDialog();
		}
	}

	private readonly ReactiveCommand<Unit, Unit> m__0002;

	private string _0003;

	private string _0005;

	private string _0008;

	private string _0006;

	private string _000E;

	private string _000F;

	private string _0002_2000;

	private int _0003_2000;

	private int _0005_2000;

	private string _0008_2000;

	private string _0006_2000;

	private string _000E_2000;

	private string _000F_2000;

	private string _0002_2001;

	private string _0003_2001;

	private string _0005_2001;

	public ReactiveCommand<Unit, Unit> OpenSettingsWindow
	{
		[CompilerGenerated]
		get
		{
			return this.m__0002;
		}
	}

	[Reactive]
	public string RecordingsPath
	{
		[CompilerGenerated]
		get
		{
			return _0003;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0003, value, _0003_2007_2009._0002(530504218));
		}
	}

	[Reactive]
	public string RecorderOn
	{
		[CompilerGenerated]
		get
		{
			return _0005;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0005, value, _0003_2007_2009._0002(530504323));
		}
	}

	[Reactive]
	public string TakeScreenshots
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
	public string AutoLaunch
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
	public string StartMinimized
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
	public string StartOfRecordingMessage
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
	public string EndOfRecordingMessage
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
	public string HideSplashScreen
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
	public string AddMetaDataToFileName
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
	public string StealthMode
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
	public string IsAudioGain
	{
		[CompilerGenerated]
		get
		{
			return _0002_2001;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0002_2001, value, _0003_2007_2009._0002(530476881));
		}
	}

	[Reactive]
	public string IsEchoCancellationEnabled
	{
		[CompilerGenerated]
		get
		{
			return _0003_2001;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0003_2001, value, _0003_2007_2009._0002(530476977));
		}
	}

	[Reactive]
	public string RecordWebBrowserCalls
	{
		[CompilerGenerated]
		get
		{
			return _0005_2001;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0005_2001, value, _0003_2007_2009._0002(530476927));
		}
	}

	public SettingsViewModel(_0008_2005 recorderSettingsService)
	{
		this.m__0002 = ReactiveCommand.Create(SettingsViewModel._0002._0002._0002);
		recorderSettingsService.Subscribe(Observer.Create<_000E_2005>(_0002));
		recorderSettingsService._0008_2005_200A_2007_200B_0002();
	}

	private string _0002(bool _0002)
	{
		if (!_0002)
		{
			return _0003_2007_2009._0002(530476338);
		}
		return _0003_2007_2009._0002(530476744);
	}

	private void _0002(_000E_2005 _0002)
	{
		RecordingsPath = _0002._0002_2000;
		RecorderOn = this._0002(_0002._0003_2000);
		TakeScreenshots = this._0002(_0002._0005_2000);
		AutoLaunch = this._0002(_0002._0002());
		StartMinimized = this._0002(_0002._0006);
		StartOfRecordingMessage = this._0002(_0002._000E);
		EndOfRecordingMessage = this._0002(_0002._000F);
		AddMetaDataToFileName = this._0002(_0002._0008_2000);
		SampleRate = _0002._0003;
		BitRate = _0002._0005;
		Stereo = (_0002._0008 ? _0003_2007_2009._0002(530476933) : _0003_2007_2009._0002(530477040));
		HideSplashScreen = this._0002(_0002._0008());
		StealthMode = this._0002(_0002._0003());
		IsAudioGain = this._0002(_0002._0006_2000);
		IsEchoCancellationEnabled = this._0002(_0002._000E_2000);
		RecordWebBrowserCalls = this._0002(_0002._000F_2000);
	}
}
