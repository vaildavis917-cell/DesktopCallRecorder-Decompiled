using System;
using System.Linq.Expressions;
using System.Reactive;
using System.Reactive.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace ZTRecorder.RxUiWpf.ViewModels;

public class BugReportViewModel : ReactiveObject
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();

		public static Func<string, bool> _0003;

		public static Func<string, bool, bool> _0005;

		public static Func<string, bool, float> _0008;

		internal bool _0002(string _0002)
		{
			return _0003_2006_2009._0002(_0002);
		}

		internal bool _0002(string _0002, bool _0003)
		{
			if (_0003)
			{
				return !string.IsNullOrWhiteSpace(_0002);
			}
			return false;
		}

		internal float _0002(string _0002, bool _0003)
		{
			if (!(string.IsNullOrWhiteSpace(_0002) && _0003))
			{
				return 0f;
			}
			return 1f;
		}
	}

	private readonly ReactiveCommand<Unit, Unit> m__0002;

	private readonly ObservableAsPropertyHelper<bool> _0003;

	private readonly ObservableAsPropertyHelper<bool> _0005;

	private bool _0008;

	private bool _0006;

	private bool _000E;

	private string _000F;

	private string _0002_2000;

	private bool _0003_2000;

	private string _0005_2000;

	private double _0008_2000;

	private double _0006_2000;

	[Reactive]
	public bool TriedToSend
	{
		[CompilerGenerated]
		get
		{
			return _0008;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0008, value, _0003_2007_2009._0002(530470482));
		}
	}

	[Reactive]
	public bool ShowForm
	{
		[CompilerGenerated]
		get
		{
			return _0006;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0006, value, _0003_2007_2009._0002(530470496));
		}
	}

	[Reactive]
	public bool ShowResult
	{
		[CompilerGenerated]
		get
		{
			return _000E;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000E, value, _0003_2007_2009._0002(530470513));
		}
	}

	[Reactive]
	public string Email
	{
		[CompilerGenerated]
		get
		{
			return _000F;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _000F, value, _0003_2007_2009._0002(530470400));
		}
	}

	[Reactive]
	public string Issue
	{
		[CompilerGenerated]
		get
		{
			return _0002_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0002_2000, value, _0003_2007_2009._0002(530470420));
		}
	}

	[Reactive]
	public bool AttachLogs
	{
		[CompilerGenerated]
		get
		{
			return _0003_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0003_2000, value, _0003_2007_2009._0002(530470440));
		}
	}

	[Reactive]
	public string ResultString
	{
		[CompilerGenerated]
		get
		{
			return _0005_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0005_2000, value, _0003_2007_2009._0002(530470455));
		}
	}

	public ReactiveCommand<Unit, Unit> SendReport
	{
		[CompilerGenerated]
		get
		{
			return this.m__0002;
		}
	}

	public bool IsEmailCorrect => _0003.Value;

	public bool IsReadyToSend => _0005.Value;

	[Reactive]
	public double EmailHighlight
	{
		[CompilerGenerated]
		get
		{
			return _0008_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0008_2000, value, _0003_2007_2009._0002(530470852));
		}
	}

	[Reactive]
	public double IssueHighlight
	{
		[CompilerGenerated]
		get
		{
			return _0006_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0006_2000, value, _0003_2007_2009._0002(530470895));
		}
	}

	public BugReportViewModel()
	{
		TriedToSend = false;
		ShowForm = true;
		ShowResult = false;
		ResultString = string.Empty;
		AttachLogs = true;
		ParameterExpression parameterExpression = Expression.Parameter(typeof(BugReportViewModel), _0003_2007_2009._0002(530465896));
		IObservable<bool> target = this.WhenAnyValue(Expression.Lambda<Func<BugReportViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).Select(BugReportViewModel._0002._0002._0002);
		parameterExpression = Expression.Parameter(typeof(BugReportViewModel), _0003_2007_2009._0002(530465896));
		_0003 = target.ToProperty(this, Expression.Lambda<Func<BugReportViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }));
		parameterExpression = Expression.Parameter(typeof(BugReportViewModel), _0003_2007_2009._0002(530465896));
		IObservable<float> observable = this.WhenAnyValue(Expression.Lambda<Func<BugReportViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).Select<string, float>(_0002);
		parameterExpression = Expression.Parameter(typeof(BugReportViewModel), _0003_2007_2009._0002(530465896));
		observable.BindTo(this, Expression.Lambda<Func<BugReportViewModel, double>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }));
		parameterExpression = Expression.Parameter(typeof(BugReportViewModel), _0003_2007_2009._0002(530465896));
		Expression<Func<BugReportViewModel, string>> property = Expression.Lambda<Func<BugReportViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(BugReportViewModel), _0003_2007_2009._0002(530465896));
		IObservable<bool> target2 = this.WhenAnyValue<BugReportViewModel, bool, string, bool>(property, Expression.Lambda<Func<BugReportViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), BugReportViewModel._0002._0002._0002);
		parameterExpression = Expression.Parameter(typeof(BugReportViewModel), _0003_2007_2009._0002(530465896));
		_0005 = target2.ToProperty(this, Expression.Lambda<Func<BugReportViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }));
		parameterExpression = Expression.Parameter(typeof(BugReportViewModel), _0003_2007_2009._0002(530465896));
		Expression<Func<BugReportViewModel, string>> property2 = Expression.Lambda<Func<BugReportViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(BugReportViewModel), _0003_2007_2009._0002(530465896));
		IObservable<float> observable2 = this.WhenAnyValue<BugReportViewModel, float, string, bool>(property2, Expression.Lambda<Func<BugReportViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), BugReportViewModel._0002._0002._0002);
		parameterExpression = Expression.Parameter(typeof(BugReportViewModel), _0003_2007_2009._0002(530465896));
		observable2.BindTo(this, Expression.Lambda<Func<BugReportViewModel, double>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }));
		EmailHighlight = 0.0;
		IssueHighlight = 0.0;
		this.m__0002 = ReactiveCommand.Create(_0002);
	}

	private float _0002(string _0002)
	{
		if (_0003_2006_2009._0002(_0002) || !TriedToSend)
		{
			return 0f;
		}
		return 1f;
	}

	private void _0002()
	{
		TriedToSend = true;
		if (!_0003_2006_2009._0002(Email))
		{
			EmailHighlight = 1.0;
			return;
		}
		if (string.IsNullOrWhiteSpace(Issue))
		{
			IssueHighlight = 1.0;
			return;
		}
		ResultString = _0003_2007_2009._0002(530470906);
		ShowForm = false;
		ShowResult = true;
		try
		{
			_0003_2000_2001 obj = _000E_2005_2009._0002();
			if (!AttachLogs)
			{
				obj.Log = string.Empty;
			}
			obj.email = Email;
			obj.BugDescription = Issue;
			IObserver<string> observer = Observer.Create<string>(this._0002);
			_000E_2005_2009._0002(obj).Subscribe(observer);
		}
		catch
		{
		}
	}

	private void _0002(string _0002)
	{
		ResultString = _0002;
	}
}
