using System;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reactive;
using System.Reactive.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using ZTRecorder.RxUiWpf.ActivationPro;

namespace ZTRecorder.RxUiWpf.ViewModels;

public class LicenseViewModel : ReactiveObject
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
		[StructLayout(LayoutKind.Auto)]
		private struct _0002 : IAsyncStateMachine
		{
			public int _0002;

			public AsyncTaskMethodBuilder _0003;

			public LicenseViewModel._0003 _0005;

			private TaskAwaiter _0008;

			private void MoveNext()
			{
				int num = _0002;
				LicenseViewModel._0003 obj = _0005;
				try
				{
					TaskAwaiter awaiter;
					if (num != 0)
					{
						obj._0002.ActivationLog = string.Empty;
						awaiter = obj._0003._0002_2003_2009_200A_2007_200B_0002(obj._0002.ActivationCode).GetAwaiter();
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

		[StructLayout(LayoutKind.Auto)]
		private struct _0003 : IAsyncStateMachine
		{
			public int _0002;

			public AsyncTaskMethodBuilder _0003;

			public LicenseViewModel._0003 _0005;

			private TaskAwaiter _0008;

			private void MoveNext()
			{
				int num = _0002;
				LicenseViewModel._0003 obj = _0005;
				try
				{
					TaskAwaiter awaiter;
					if (num != 0)
					{
						obj._0002.ActivationLog = string.Empty;
						awaiter = obj._0003._0002_2003_2009_200A_2007_200B_0002(obj._0002.ActivationCode).GetAwaiter();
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

		[StructLayout(LayoutKind.Auto)]
		private struct _0005 : IAsyncStateMachine
		{
			public int _0002;

			public AsyncTaskMethodBuilder _0003;

			public LicenseViewModel._0003 _0005;

			private TaskAwaiter _0008;

			private void MoveNext()
			{
				int num = _0002;
				LicenseViewModel._0003 obj = _0005;
				try
				{
					TaskAwaiter awaiter;
					if (num != 0)
					{
						obj._0002.ActivationLog = string.Empty;
						awaiter = obj._0003._0002_2003_2009_200A_2007_200B_0002(obj._0002.ActivationCode, obj._0002.ManualActivationResponseString).GetAwaiter();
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

		public LicenseViewModel _0002;

		public _0002_2003_2009 _0003;

		internal void _0002(string _0002)
		{
			this._0002.ActivationLogVisible = true;
			this._0002.ActivationLog = this._0002.ActivationLog + _0003_2007_2009._0002(530475353) + _0002 + Environment.NewLine;
		}

		internal void _0002(_0002_2002_2009 _0002)
		{
			this._0002.IsPro = _0002._0002 == ActivationStateStatus.Activated;
			this._0002.ExpirationDateString = _0002._0008.ToLongDateString();
			this._0002.IsDeleteVisible = false;
			this._0002.IsRecheckVisible = false;
			if (_0002._0002 == ActivationStateStatus.Expired)
			{
				this._0002.IsExpired = true;
				this._0002.IsDeleteVisible = true;
				this._0002.IsRecheckVisible = true;
			}
			else
			{
				this._0002.IsExpired = false;
				if (this._0002.IsPro && _0002._0008.Date < DateTime.UtcNow.AddDays(15.0).Date)
				{
					this._0002.IsRecheckVisible = true;
				}
			}
			if (_0002._0002 != ActivationStateStatus.Error)
			{
				this._0002.ActivationCode = _0002._0005;
			}
			this._0002.ActivationLog = this._0002.ActivationLog + (this._0002.IsPro ? _0003_2007_2009._0002(530475375) : (_0002._0003 + Environment.NewLine));
			if (!this._0002.IsPro && !string.IsNullOrEmpty(this._0002.ActivationCode) && !this._0002.IsExpired)
			{
				this._0002.ManualActivationOptionVisisble = _0002._0002 == ActivationStateStatus.Error;
			}
		}

		[_000E_2009_2007(1)]
		internal async Task _0002()
		{
			this._0002.ActivationLog = string.Empty;
			await this._0003._0002_2003_2009_200A_2007_200B_0002(this._0002.ActivationCode);
		}

		[_000E_2009_2007(1)]
		internal async Task _0003()
		{
			this._0002.ActivationLog = string.Empty;
			await this._0003._0002_2003_2009_200A_2007_200B_0002(this._0002.ActivationCode, this._0002.ManualActivationResponseString);
		}

		internal void _0003(string _0002)
		{
			if (!string.IsNullOrEmpty(_0002) && !this._0002.IsPro)
			{
				_0002 = _0002.Replace(_0003_2007_2009._0002(530492265), string.Empty).Replace(_0003_2007_2009._0002(530465240), string.Empty).Replace(_0003_2007_2009._0002(530475364), string.Empty);
				Console.WriteLine(_0003_2007_2009._0002(530475388));
				if (_0002.Length >= 32 && Guid.TryParse(_0002, out var _))
				{
					this._0002.ActivateCommand.Execute().Subscribe();
				}
			}
		}

		internal void _0002()
		{
			this._0002.ManualActivationFieldsVisible = true;
			this._0002.ManualActivationRequestString = this._0003._0002_2003_2009_200A_2007_200B_0002(this._0002.ActivationCode);
		}

		internal void _0005(string _0002)
		{
			if (!string.IsNullOrEmpty(_0002))
			{
				if (_0002.StartsWith(_0003_2007_2009._0002(530471162)) && _0002.EndsWith(_0003_2007_2009._0002(530471052)))
				{
					this._0002.ActivationLog = string.Empty;
					this._0003._0002_2003_2009_200A_2007_200B_0002(this._0002.ActivationCode, this._0002.ManualActivationResponseString);
				}
				else
				{
					this._0002.ManualActivationResultMessage = _0003_2007_2009._0002(530475278);
				}
			}
		}

		internal void _0003()
		{
			Clipboard.SetText(this._0002.ManualActivationRequestString);
		}

		internal void _0005()
		{
			string stringToEscape = _0003_2007_2009._0002(530475729);
			string manualActivationRequestString = this._0002.ManualActivationRequestString;
			Process.Start(_0003_2007_2009._0002(530475768) + _0003_2007_2009._0002(530475658) + _0003_2007_2009._0002(530475687) + Uri.EscapeDataString(stringToEscape) + _0003_2007_2009._0002(530475703) + Uri.EscapeDataString(manualActivationRequestString));
		}

		[_000E_2009_2007(1)]
		internal async Task _0005()
		{
			this._0002.ActivationLog = string.Empty;
			await this._0003._0002_2003_2009_200A_2007_200B_0002(this._0002.ActivationCode);
		}

		internal void _0008()
		{
			this._0002.Reset();
		}
	}

	private IObserver<_0002_2002_2009> m__0002;

	private readonly ReactiveCommand<Unit, Unit> m__0003;

	private readonly ReactiveCommand<Unit, Unit> _0005;

	private readonly ReactiveCommand<Unit, Unit> _0008;

	private readonly ReactiveCommand<Unit, Unit> _0006;

	private readonly ReactiveCommand<Unit, Unit> _000E;

	private readonly ReactiveCommand<Unit, Unit> _000F;

	private readonly ReactiveCommand<Unit, Unit> _0002_2000;

	private readonly ReactiveCommand<Unit, Unit> _0003_2000;

	private string _0005_2000;

	private bool _0008_2000;

	private string _0006_2000;

	private string _000E_2000;

	private bool _000F_2000;

	private bool _0002_2001;

	private bool _0003_2001;

	private string _0005_2001;

	private string _0008_2001;

	private string _0006_2001;

	private bool _000E_2001;

	private bool _000F_2001;

	private RenewAlertViewModel _0002_2002;

	private bool _0003_2002;

	public ReactiveCommand<Unit, Unit> ActivateCommand
	{
		[CompilerGenerated]
		get
		{
			return this.m__0003;
		}
	}

	public ReactiveCommand<Unit, Unit> ManualActivationCommand
	{
		[CompilerGenerated]
		get
		{
			return _0005;
		}
	}

	public ReactiveCommand<Unit, Unit> GoToWebsiteCommand
	{
		[CompilerGenerated]
		get
		{
			return _0008;
		}
	}

	[Reactive]
	public string ActivationCode
	{
		[CompilerGenerated]
		get
		{
			return _0005_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0005_2000, value, _0003_2007_2009._0002(530475594));
		}
	}

	[Reactive]
	public bool IsPro
	{
		[CompilerGenerated]
		get
		{
			return _0008_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0008_2000, value, _0003_2007_2009._0002(530475605));
		}
	}

	[Reactive]
	public string ExpirationDateString
	{
		[CompilerGenerated]
		get
		{
			return _0006_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0006_2000, value, _0003_2007_2009._0002(530475625));
		}
	}

	[Reactive]
	public string ActivationLog
	{
		[CompilerGenerated]
		get
		{
			return _000E_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000E_2000, value, _0003_2007_2009._0002(530475534));
		}
	}

	[Reactive]
	public bool ActivationLogVisible
	{
		[CompilerGenerated]
		get
		{
			return _000F_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000F_2000, value, _0003_2007_2009._0002(530475546));
		}
	}

	public ReactiveCommand<Unit, Unit> ShowManualActivation
	{
		[CompilerGenerated]
		get
		{
			return _0006;
		}
	}

	public ReactiveCommand<Unit, Unit> CopyManualActivationRequestToClipboard
	{
		[CompilerGenerated]
		get
		{
			return _000E;
		}
	}

	public ReactiveCommand<Unit, Unit> EmailTo
	{
		[CompilerGenerated]
		get
		{
			return _000F;
		}
	}

	[Reactive]
	public bool ManualActivationOptionVisisble
	{
		[CompilerGenerated]
		get
		{
			return _0002_2001;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0002_2001, value, _0003_2007_2009._0002(530475583));
		}
	}

	[Reactive]
	public bool ManualActivationFieldsVisible
	{
		[CompilerGenerated]
		get
		{
			return _0003_2001;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0003_2001, value, _0003_2007_2009._0002(530475994));
		}
	}

	[Reactive]
	public string ManualActivationRequestString
	{
		[CompilerGenerated]
		get
		{
			return _0005_2001;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0005_2001, value, _0003_2007_2009._0002(530476022));
		}
	}

	[Reactive]
	public string ManualActivationResponseString
	{
		[CompilerGenerated]
		get
		{
			return _0008_2001;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0008_2001, value, _0003_2007_2009._0002(530475922));
		}
	}

	[Reactive]
	public string ManualActivationResultMessage
	{
		[CompilerGenerated]
		get
		{
			return _0006_2001;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0006_2001, value, _0003_2007_2009._0002(530475853));
		}
	}

	[Reactive]
	public bool IsRecheckVisible
	{
		[CompilerGenerated]
		get
		{
			return _000E_2001;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000E_2001, value, _0003_2007_2009._0002(530475881));
		}
	}

	[Reactive]
	public bool IsDeleteVisible
	{
		[CompilerGenerated]
		get
		{
			return _000F_2001;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000F_2001, value, _0003_2007_2009._0002(530475890));
		}
	}

	[Reactive]
	public RenewAlertViewModel RenewAlertViewModelProp
	{
		[CompilerGenerated]
		get
		{
			return _0002_2002;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0002_2002, value, _0003_2007_2009._0002(530475804));
		}
	}

	public ReactiveCommand<Unit, Unit> Recheck
	{
		[CompilerGenerated]
		get
		{
			return _0002_2000;
		}
	}

	public ReactiveCommand<Unit, Unit> Delete
	{
		[CompilerGenerated]
		get
		{
			return _0003_2000;
		}
	}

	[Reactive]
	public bool IsExpired
	{
		[CompilerGenerated]
		get
		{
			return _0003_2002;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0003_2002, value, _0003_2007_2009._0002(530475838));
		}
	}

	public LicenseViewModel(_0002_2003_2009 proActivatorObservable, _0008_2003_2009 webActivationInterfaceObservable)
	{
		_0003 obj = new _0003
		{
			_0003 = proActivatorObservable
		};
		base._002Ector();
		obj._0002 = this;
		ActivationLogVisible = false;
		ManualActivationOptionVisisble = false;
		ManualActivationFieldsVisible = false;
		ManualActivationResultMessage = string.Empty;
		ManualActivationRequestString = string.Empty;
		ManualActivationResponseString = string.Empty;
		webActivationInterfaceObservable.Subscribe(obj._0002);
		ActivationLogVisible = false;
		ActivationLog = string.Empty;
		ManualActivationOptionVisisble = false;
		this.m__0002 = Observer.Create<_0002_2002_2009>(obj._0002);
		obj._0003.ObserveOn(RxApp.MainThreadScheduler).Subscribe(this.m__0002);
		this.m__0003 = ReactiveCommand.CreateFromTask(obj._0002);
		_0005 = ReactiveCommand.CreateFromTask(obj._0003);
		ParameterExpression parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530465896));
		this.WhenAnyValue(Expression.Lambda<Func<LicenseViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).Subscribe(obj._0003);
		_0008 = ReactiveCommand.Create(LicenseViewModel._0002._0002._0002);
		_0006 = ReactiveCommand.Create(obj._0002);
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530465896));
		this.WhenAnyValue(Expression.Lambda<Func<LicenseViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).Subscribe(obj._0005);
		_000E = ReactiveCommand.Create(obj._0003);
		_000F = ReactiveCommand.Create(obj._0005);
		_0002_2000 = ReactiveCommand.CreateFromTask(obj._0005);
		_0003_2000 = ReactiveCommand.Create(obj._0008);
	}

	public void Reset()
	{
		ActivationCode = string.Empty;
		ActivationLog = string.Empty;
		ActivationLogVisible = false;
		ManualActivationOptionVisisble = false;
		ManualActivationFieldsVisible = false;
		ManualActivationResultMessage = string.Empty;
		ManualActivationRequestString = string.Empty;
		ManualActivationResponseString = string.Empty;
		IsExpired = false;
	}
}
