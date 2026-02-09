using System;
using System.Diagnostics;
using System.Reactive;
using System.Reactive.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using ZTRecorder.RxUiWpf.ActivationPro;

namespace ZTRecorder.RxUiWpf.ViewModels;

public class FairUsageViewModel : ReactiveObject
{
	[Serializable]
	private sealed class _0002
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _0002 : IAsyncStateMachine
		{
			public int _0002;

			public AsyncTaskMethodBuilder _0003;

			private void MoveNext()
			{
				try
				{
					Process.Start(_0003_2007_2009._0002(530475036));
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

		public static readonly FairUsageViewModel._0002 _0002 = new FairUsageViewModel._0002();

		[_0006_2009_2007(new byte[] { 0, 1 })]
		public static Func<Task> _0003;

		[_000E_2009_2007(1)]
		internal async Task _0002()
		{
			Process.Start(_0003_2007_2009._0002(530475036));
		}
	}

	private IObserver<_000F_2002_2009> m__0002;

	private IFairUsageCalculator _0003;

	private readonly ReactiveCommand<Unit, Unit> _0005;

	private int _0008;

	private int _0006;

	private bool _000E;

	private string _000F;

	public IFairUsageCalculator _fairUsageCalculator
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

	public string GetSubscriptionLink => _0003_2007_2009._0002(530475036);

	[Reactive]
	public int RecordingsLast30Days
	{
		[CompilerGenerated]
		get
		{
			return _0008;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0008, value, _0003_2007_2009._0002(530475483));
		}
	}

	[Reactive]
	public int RecordingLeftFor30Days
	{
		[CompilerGenerated]
		get
		{
			return _0006;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0006, value, _0003_2007_2009._0002(530475488));
		}
	}

	[Reactive]
	public bool IsUnderFairUsageLimit
	{
		[CompilerGenerated]
		get
		{
			return _000E;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000E, value, _0003_2007_2009._0002(530475395));
		}
	}

	[Reactive]
	public string BoxColor
	{
		[CompilerGenerated]
		get
		{
			return _000F;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000F, value, _0003_2007_2009._0002(530475431));
		}
	}

	public ReactiveCommand<Unit, Unit> GetSubscription
	{
		[CompilerGenerated]
		get
		{
			return _0005;
		}
	}

	public FairUsageViewModel(_0002_2003_2009 proActivatorObservable, IFairUsageCalculator fairUsageCalculator)
	{
		BoxColor = _0003_2007_2009._0002(530475465);
		this.m__0002 = Observer.Create<_000F_2002_2009>(_0002);
		fairUsageCalculator.ObserveOn(RxApp.MainThreadScheduler).Subscribe(this.m__0002);
		_0005 = ReactiveCommand.CreateFromTask(FairUsageViewModel._0002._0002._0002);
	}

	private void _0002(_000F_2002_2009 _0002)
	{
		RecordingsLast30Days = _0002._0002();
		RecordingLeftFor30Days = _0002._0003();
		IsUnderFairUsageLimit = _0002._0002();
		BoxColor = (_0002._0002() ? _0003_2007_2009._0002(530475465) : _0003_2007_2009._0002(530475448));
	}
}
