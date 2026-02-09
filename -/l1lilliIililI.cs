using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Reactive;
using System.Reactive.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Threading;
using Autofac;
using Squirrel;

namespace _002D;

public sealed class l1lilliIililI : Application
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();

		public static Action _0003;

		internal void _0002()
		{
			((l11ii11Il1iI1)(object)Application.Current.MainWindow)._0005();
		}
	}

	private sealed class _0003
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _0002 : IAsyncStateMachine
		{
			public int _0002;

			public AsyncTaskMethodBuilder _0003;

			public _0003 _0005;

			private TaskAwaiter _0008;

			private void MoveNext()
			{
				int num = _0002;
				_0003 obj = _0005;
				try
				{
					TaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = obj._0003.UpdateApp().ContinueWith(obj._0002).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_0002 = 0);
							_0008 = awaiter;
							_0003.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _0008;
						_0008 = default(TaskAwaiter);
						num = (_0002 = -1);
					}
					awaiter.GetResult();
				}
				catch (Exception exception)
				{
					_0002 = -2;
					_0003.SetException(exception);
					return;
				}
				_0002 = -2;
				_0003.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine _0002)
			{
				_0003.SetStateMachine(_0002);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _0002)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(_0002);
			}
		}

		public l1lilliIililI _0002;

		public UpdateManager _0003;

		public Action<Task<ReleaseEntry>> _0005;

		internal async Task _0002()
		{
			await _0003.UpdateApp().ContinueWith(_0002);
		}

		internal void _0002(Task<ReleaseEntry> _0002)
		{
			try
			{
				ReleaseEntry result = _0002.Result;
				if (result != null)
				{
					this._0002._0006 = true;
					this._0002.m__0008._0002()._000E_2000_2009_200A_2007_200B_0002(new _0003_2001_2009
					{
						Title = _0003_2007_2009._0002(530472718),
						Text = _0003_2007_2009._0002(530472741),
						Warning = true
					});
				}
				_0002_2000_2001._0002(_0003_2007_2009._0002(530469063), new object[2]
				{
					result?.Filename,
					result?.PackageName
				});
			}
			catch (Exception ex)
			{
				_0002_2000_2001._0003(_0003_2007_2009._0002(530469101), new object[1] { ex.Message });
			}
			finally
			{
				_0003.Dispose();
			}
		}
	}

	private NotifyIcon m__0002 = new NotifyIcon();

	private EventWaitHandle m__0003;

	private Mutex m__0005;

	private readonly _0005_2004_2009 m__0008;

	private bool _0006;

	private IDisposable _000E;

	private bool _000F;

	public l1lilliIililI()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		this.m__0008 = new _0005_2004_2009()._0002();
		_0002();
		_000E = Observable.Interval(TimeSpan.FromDays(1.0)).Subscribe(_0002);
	}

	private void _0002()
	{
		_0003 obj = new _0003();
		obj._0002 = this;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
		try
		{
			obj._0003 = new UpdateManager(_0003_2007_2009._0002(530469107));
			try
			{
				try
				{
					Task.Run((Func<Task?>)obj._0002);
				}
				finally
				{
					obj._0003.Dispose();
					_0002_2000_2001._0002(_0003_2007_2009._0002(530469030), Array.Empty<object>());
				}
			}
			finally
			{
				if (obj._0003 != null)
				{
					((IDisposable)obj._0003).Dispose();
				}
			}
		}
		catch (Exception ex)
		{
			_0002_2000_2001._0003(_0003_2007_2009._0002(530469044), new object[1] { ex.InnerException?.Message });
		}
	}

	protected override void OnStartup(StartupEventArgs _0002)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		_0003();
		this.m__0002.Icon = new Icon(_0003_2007_2009._0002(530468952));
		this.m__0002.Text = _0003_2007_2009._0002(530468988);
		this.m__0002.Click += this._0002;
		if (!this.m__0008._0002())
		{
			SplashScreen val = new SplashScreen(_0003_2007_2009._0002(530468864));
			val.Show(true);
			val.Close(TimeSpan.FromSeconds(4.0));
		}
		((Application)this).OnStartup(_0002);
		this.m__0008._0008();
		this.m__0008._0002().Resolve<_0008_2005>().Subscribe(Observer.Create<_000E_2005>(this._0002));
	}

	protected override void OnExit(ExitEventArgs _0002)
	{
		try
		{
			((Component)(object)this.m__0002).Dispose();
		}
		catch
		{
		}
		((Application)this).OnExit(_0002);
		this.m__0008.Dispose();
	}

	private void _0002(object _0002, EventArgs _0003)
	{
		((Application)this).MainWindow.WindowState = (WindowState)0;
		((Application)this).MainWindow.Activate();
	}

	private void _0003()
	{
		this.m__0005 = new Mutex(initiallyOwned: true, _0003_2007_2009._0002(530468925), out var createdNew);
		this.m__0003 = new EventWaitHandle(initialState: false, EventResetMode.AutoReset, _0003_2007_2009._0002(530469330));
		GC.KeepAlive(this.m__0005);
		if (createdNew)
		{
			Thread thread = new Thread(_0008);
			thread.IsBackground = true;
			thread.Start();
		}
		else
		{
			this.m__0003.Set();
			((Application)this).Shutdown();
		}
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void _0005()
	{
		if (!_000F)
		{
			_000F = true;
			Uri uri = new Uri(_0003_2007_2009._0002(530469255), UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[STAThread]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public static void _0002()
	{
		l1lilliIililI obj = new l1lilliIililI();
		obj._0005();
		((Application)obj).Run();
	}

	private void _0002(long _0002)
	{
		if (!_0006)
		{
			this._0002();
		}
	}

	private void _0002(_000E_2005 _0002)
	{
		if (_0002._0003())
		{
			this.m__0002.Visible = false;
		}
		else
		{
			this.m__0002.Visible = true;
		}
	}

	private void _0008()
	{
		while (this.m__0003.WaitOne())
		{
			((DispatcherObject)Application.Current).Dispatcher.BeginInvoke((Delegate)new Action(l1lilliIililI._0002._0002._0002), Array.Empty<object>());
		}
	}
}
