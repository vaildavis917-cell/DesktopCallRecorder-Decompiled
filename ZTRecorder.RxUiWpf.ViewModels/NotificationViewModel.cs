using System.Diagnostics;
using System.Reactive;
using System.Runtime.CompilerServices;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace ZTRecorder.RxUiWpf.ViewModels;

public class NotificationViewModel : ReactiveObject
{
	private sealed class _0002
	{
		public NotificationViewModel _0002;

		public _000E_2000_2009 _0003;

		internal void _0002()
		{
			try
			{
				Process.Start(new ProcessStartInfo(this._0002.m__0002.Link)
				{
					UseShellExecute = true
				});
			}
			catch
			{
			}
		}

		internal void _0003()
		{
			this._0003._000E_2000_2009_200A_2007_200B_0002(this._0002.m__0002.Id);
		}
	}

	private readonly _0003_2001_2009 m__0002;

	private bool _0003;

	public string LinkText = string.Empty;

	private readonly ReactiveCommand<Unit, Unit> _0005;

	private readonly ReactiveCommand<Unit, Unit> _0008;

	private bool _0006;

	public int Id => this.m__0002.Id;

	public bool Selected
	{
		[CompilerGenerated]
		get
		{
			return _0003;
		}
		[CompilerGenerated]
		set
		{
			_0003 = value;
		}
	}

	public string Title => this.m__0002.Title;

	public string Text => this.m__0002.Text;

	[Reactive]
	public bool HasLink
	{
		[CompilerGenerated]
		get
		{
			return _0006;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0006, value, _0003_2007_2009._0002(530476782));
		}
	}

	public bool Warning => this.m__0002.Warning;

	public ReactiveCommand<Unit, Unit> OpenLink
	{
		[CompilerGenerated]
		get
		{
			return _0005;
		}
	}

	public ReactiveCommand<Unit, Unit> Hide
	{
		[CompilerGenerated]
		get
		{
			return _0008;
		}
	}

	public NotificationViewModel(_000E_2000_2009 notificationManager, _0003_2001_2009 inAppClientNotification)
	{
		_0002 obj = new _0002
		{
			_0003 = notificationManager
		};
		base._002Ector();
		obj._0002 = this;
		this.m__0002 = inAppClientNotification;
		HasLink = !string.IsNullOrEmpty(this.m__0002.Link);
		if (HasLink)
		{
			LinkText = _0003_2007_2009._0002(530476767);
		}
		_0005 = ReactiveCommand.Create(obj._0002);
		_0008 = ReactiveCommand.Create(obj._0003);
	}
}
