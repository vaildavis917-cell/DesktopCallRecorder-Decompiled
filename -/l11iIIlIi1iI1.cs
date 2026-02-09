using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Markup;
using System.Windows.Media;
using MahApps.Metro.Controls;
using ReactiveUI;
using ZTRecorder.RxUiWpf.ViewModels;

namespace _002D;

public sealed class l11iIIlIi1iI1 : MetroWindow, IViewFor<BugReportViewModel>, IComponentConnector, IViewFor, IActivatableView
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();
	}

	public static readonly DependencyProperty _0002 = DependencyProperty.Register(_0003_2007_2009._0002(530473090), typeof(BugReportViewModel), typeof(l11iIIlIi1iI1), new PropertyMetadata((PropertyChangedCallback)null));

	internal DockPanel a;

	internal TextBox b;

	internal SolidColorBrush c;

	internal TextBox d;

	internal SolidColorBrush e;

	internal ToggleSwitch f;

	internal Button g;

	internal DockPanel h;

	internal TextBlock i;

	private bool _0003;

	public BugReportViewModel ViewModel
	{
		get
		{
			return (BugReportViewModel)((DependencyObject)this).GetValue(l11iIIlIi1iI1._0002);
		}
		set
		{
			((DependencyObject)this).SetValue(l11iIIlIi1iI1._0002, (object)value);
		}
	}

	public l11iIIlIi1iI1(BugReportViewModel _0002)
	{
		ViewModel = _0002;
		InitializeComponent();
		this.WhenActivated(this._0002);
	}

	private object t6zcg6hbpabegrpsuf8dh3bd9h4gf3sv_200A_2007_200B_0002()
	{
		return ViewModel;
	}

	object IViewFor.get_ViewModel()
	{
		//ILSpy generated this explicit interface implementation from .override directive in t6zcg6hbpabegrpsuf8dh3bd9h4gf3sv  ​
		return this.t6zcg6hbpabegrpsuf8dh3bd9h4gf3sv_200A_2007_200B_0002();
	}

	private void t6zcg6hbpabegrpsuf8dh3bd9h4gf3sv_200A_2007_200B_0002(object _0002)
	{
		ViewModel = (BugReportViewModel)_0002;
	}

	void IViewFor.set_ViewModel(object _0002)
	{
		//ILSpy generated this explicit interface implementation from .override directive in t6zcg6hbpabegrpsuf8dh3bd9h4gf3sv  ​
		this.t6zcg6hbpabegrpsuf8dh3bd9h4gf3sv_200A_2007_200B_0002(_0002);
	}

	private void _0002(object _0002, RoutedEventArgs _0003)
	{
		((Window)this).Close();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_0003)
		{
			_0003 = true;
			Uri uri = new Uri(_0003_2007_2009._0002(530473106), UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	private void t6zcg6hbpabegrpsuf8dh3bd9h4gf3sv_200A_2007_200B_0002(int _0002, object _0003)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		switch (_0002)
		{
		case 1:
			a = (DockPanel)_0003;
			break;
		case 2:
			b = (TextBox)_0003;
			break;
		case 3:
			c = (SolidColorBrush)_0003;
			break;
		case 4:
			d = (TextBox)_0003;
			break;
		case 5:
			e = (SolidColorBrush)_0003;
			break;
		case 6:
			f = (ToggleSwitch)_0003;
			break;
		case 7:
			g = (Button)_0003;
			break;
		case 8:
			h = (DockPanel)_0003;
			break;
		case 9:
			i = (TextBlock)_0003;
			break;
		case 10:
			((ButtonBase)(Button)_0003).Click += new RoutedEventHandler(this._0002);
			break;
		default:
			this._0003 = true;
			break;
		}
	}

	[_000E_2009_2007(1)]
	private void _0002(CompositeDisposable _0002)
	{
		BugReportViewModel viewModel = ViewModel;
		ParameterExpression parameterExpression = Expression.Parameter(typeof(BugReportViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<BugReportViewModel, string>> vmProperty = Expression.Lambda<Func<BugReportViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11iIIlIi1iI1), _0003_2007_2009._0002(530473065));
		this.Bind(viewModel, vmProperty, Expression.Lambda<Func<l11iIIlIi1iI1, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		BugReportViewModel viewModel2 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(BugReportViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<BugReportViewModel, double>> vmProperty2 = Expression.Lambda<Func<BugReportViewModel, double>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11iIIlIi1iI1), _0003_2007_2009._0002(530473065));
		this.Bind(viewModel2, vmProperty2, Expression.Lambda<Func<l11iIIlIi1iI1, double>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		BugReportViewModel viewModel3 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(BugReportViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<BugReportViewModel, double>> vmProperty3 = Expression.Lambda<Func<BugReportViewModel, double>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11iIIlIi1iI1), _0003_2007_2009._0002(530473065));
		this.Bind(viewModel3, vmProperty3, Expression.Lambda<Func<l11iIIlIi1iI1, double>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		BugReportViewModel viewModel4 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(BugReportViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<BugReportViewModel, string>> vmProperty4 = Expression.Lambda<Func<BugReportViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11iIIlIi1iI1), _0003_2007_2009._0002(530473065));
		this.Bind(viewModel4, vmProperty4, Expression.Lambda<Func<l11iIIlIi1iI1, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		BugReportViewModel viewModel5 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(BugReportViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<BugReportViewModel, bool>> vmProperty5 = Expression.Lambda<Func<BugReportViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11iIIlIi1iI1), _0003_2007_2009._0002(530473065));
		this.Bind(viewModel5, vmProperty5, Expression.Lambda<Func<l11iIIlIi1iI1, bool>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		BugReportViewModel viewModel6 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(BugReportViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<BugReportViewModel, ReactiveCommand<Unit, Unit>>> propertyName = Expression.Lambda<Func<BugReportViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11iIIlIi1iI1), _0003_2007_2009._0002(530473065));
		this.BindCommand(viewModel6, propertyName, Expression.Lambda<Func<l11iIIlIi1iI1, Button>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		BugReportViewModel viewModel7 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(BugReportViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<BugReportViewModel, string>> vmProperty6 = Expression.Lambda<Func<BugReportViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11iIIlIi1iI1), _0003_2007_2009._0002(530473065));
		this.Bind(viewModel7, vmProperty6, Expression.Lambda<Func<l11iIIlIi1iI1, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		BugReportViewModel viewModel8 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(BugReportViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<BugReportViewModel, bool>> vmProperty7 = Expression.Lambda<Func<BugReportViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11iIIlIi1iI1), _0003_2007_2009._0002(530473065));
		this.Bind(viewModel8, vmProperty7, Expression.Lambda<Func<l11iIIlIi1iI1, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		BugReportViewModel viewModel9 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(BugReportViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<BugReportViewModel, bool>> vmProperty8 = Expression.Lambda<Func<BugReportViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11iIIlIi1iI1), _0003_2007_2009._0002(530473065));
		this.OneWayBind(viewModel9, vmProperty8, Expression.Lambda<Func<l11iIIlIi1iI1, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
	}
}
