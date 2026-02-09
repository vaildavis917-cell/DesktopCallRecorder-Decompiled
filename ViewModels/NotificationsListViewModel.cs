using System;
using System.Collections.ObjectModel;
using System.Reactive.Linq;
using System.Runtime.CompilerServices;
using DynamicData;
using DynamicData.Binding;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace ZTRecorder.RxUiWpf.ViewModels;

public class NotificationsListViewModel : ReactiveObject
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();

		[_0006_2009_2007(new byte[] { 0, 0, 1 })]
		public static Func<NotificationViewModel, IComparable> _0003;

		[return: _0006_2009_2007(1)]
		internal IComparable _0002(NotificationViewModel _0002)
		{
			return _0002.Id;
		}
	}

	private sealed class _0003
	{
		public _000E_2000_2009 _0002;

		public NotificationsListViewModel _0003;

		internal NotificationViewModel _0002(_0003_2001_2009 _0002)
		{
			return new NotificationViewModel(this._0002, _0002);
		}

		internal void _0002(IChangeSet<NotificationViewModel, int> _0002)
		{
			_0003.Visible = this._0002._000E_2000_2009_200A_2007_200B_0002().Count > 0;
		}
	}

	private SortExpressionComparer<NotificationViewModel> m__0002 = SortExpressionComparer<NotificationViewModel>.Ascending(NotificationsListViewModel._0002._0002._0002);

	private readonly ReadOnlyObservableCollection<NotificationViewModel> m__0003;

	private bool _0005;

	public ReadOnlyObservableCollection<NotificationViewModel> Notifications => this.m__0003;

	[Reactive]
	public bool Visible
	{
		[CompilerGenerated]
		get
		{
			return _0005;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0005, value, _0003_2007_2009._0002(530476768));
		}
	}

	public NotificationsListViewModel(_000E_2000_2009 notificationManager)
	{
		_0003 obj = new _0003
		{
			_0002 = notificationManager
		};
		base._002Ector();
		obj._0003 = this;
		obj._0002._000E_2000_2009_200A_2007_200B_0002().Connect().ObserveOn(RxApp.MainThreadScheduler)
			.Transform(obj._0002)
			.Do(obj._0002)
			.Sort(this.m__0002)
			.Bind(out this.m__0003)
			.Subscribe();
	}
}
