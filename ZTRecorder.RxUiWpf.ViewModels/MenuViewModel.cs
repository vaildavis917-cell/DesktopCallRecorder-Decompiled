using System;
using System.Reactive;
using System.Runtime.CompilerServices;
using System.Windows;
using _002D;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using Splat;

namespace ZTRecorder.RxUiWpf.ViewModels;

public class MenuViewModel : ReactiveObject
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();

		public static Action _0003;

		public static Action _0005;

		public static Action _0008;

		internal void _0002()
		{
			((Window)Locator.Current.GetService<lIl11lilI1ll>()).ShowDialog();
		}

		internal void _0003()
		{
			IllliIiiilli? service = Locator.Current.GetService<IllliIiiilli>();
			((Window)service).Owner = (Window)(object)Locator.Current.GetService<l11ii11Il1iI1>();
			((Window)service).ShowDialog();
		}

		internal void _0005()
		{
			((Window)Locator.Current.GetService<l11iIIlIi1iI1>()).ShowDialog();
		}
	}

	private sealed class _0003
	{
		public MenuViewModel _0002;

		public _0008_2005 _0003;

		internal void _0002(_000E_2005 _0002)
		{
			this._0002.RecorderOn = this._0002._0002(_0002._0003_2000);
		}

		internal void _0002()
		{
			_000E_2005 obj = _0003._0008_2005_200A_2007_200B_0003();
			obj._0003_2000 = !obj._0003_2000;
			_0003._0008_2005_200A_2007_200B_0002(obj);
		}
	}

	private readonly ReactiveCommand<Unit, Unit> m__0002;

	private readonly ReactiveCommand<Unit, Unit> m__0003;

	private readonly ReactiveCommand<Unit, Unit> _0005;

	private readonly ReactiveCommand<Unit, Unit> _0008;

	private string _0006;

	public ReactiveCommand<Unit, Unit> OpenSettingsWindow
	{
		[CompilerGenerated]
		get
		{
			return this.m__0002;
		}
	}

	public ReactiveCommand<Unit, Unit> OpenLicenseWindow
	{
		[CompilerGenerated]
		get
		{
			return this.m__0003;
		}
	}

	public ReactiveCommand<Unit, Unit> OpenBugReportWindow
	{
		[CompilerGenerated]
		get
		{
			return _0005;
		}
	}

	public ReactiveCommand<Unit, Unit> ToggleOnOffRecorder
	{
		[CompilerGenerated]
		get
		{
			return _0008;
		}
	}

	[Reactive]
	public string RecorderOn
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

	public MenuViewModel(_0008_2005 recorderSettingsService)
	{
		_0003 obj = new _0003
		{
			_0003 = recorderSettingsService
		};
		base._002Ector();
		obj._0002 = this;
		this.m__0002 = ReactiveCommand.Create(MenuViewModel._0002._0002._0002);
		this.m__0003 = ReactiveCommand.Create(MenuViewModel._0002._0002._0003);
		_0005 = ReactiveCommand.Create(MenuViewModel._0002._0002._0005);
		obj._0003.Subscribe(obj._0002);
		_0008 = ReactiveCommand.Create(obj._0002);
		obj._0003._0008_2005_200A_2007_200B_0002();
	}

	private string _0002(bool _0002)
	{
		if (!_0002)
		{
			return _0003_2007_2009._0002(530476338);
		}
		return _0003_2007_2009._0002(530476744);
	}
}
