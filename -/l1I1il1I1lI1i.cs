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
using System.Windows.Documents;
using System.Windows.Markup;
using ReactiveUI;
using ZTRecorder.RxUiWpf.ViewModels;

namespace _002D;

public sealed class l1I1il1I1lI1i : ReactiveUserControl<RenewAlertViewModel>, IComponentConnector
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();
	}

	internal Border a;

	internal Run b;

	internal Run c;

	internal TextBlock d;

	internal Border e;

	internal TextBlock f;

	private bool m__0002;

	public l1I1il1I1lI1i()
	{
		InitializeComponent();
		this.WhenActivated(_0002);
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!this.m__0002)
		{
			this.m__0002 = true;
			Uri uri = new Uri(_0003_2007_2009._0002(530474013), UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	private void fsxcx48ca5enb4z336u9xq534hk5xr5v_200A_2007_200B_0002(int _0002, object _0003)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		switch (_0002)
		{
		case 1:
			a = (Border)_0003;
			break;
		case 2:
			b = (Run)_0003;
			break;
		case 3:
			c = (Run)_0003;
			break;
		case 4:
			d = (TextBlock)_0003;
			break;
		case 5:
			e = (Border)_0003;
			break;
		case 6:
			f = (TextBlock)_0003;
			break;
		default:
			this.m__0002 = true;
			break;
		}
	}

	[_000E_2009_2007(1)]
	private void _0002(CompositeDisposable _0002)
	{
		RenewAlertViewModel? viewModel = base.ViewModel;
		ParameterExpression parameterExpression = Expression.Parameter(typeof(RenewAlertViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<RenewAlertViewModel, bool>> vmProperty = Expression.Lambda<Func<RenewAlertViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l1I1il1I1lI1i), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel, vmProperty, Expression.Lambda<Func<l1I1il1I1lI1i, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), new BooleanToVisibilityTypeConverter()).DisposeWith(_0002);
		RenewAlertViewModel? viewModel2 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(RenewAlertViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<RenewAlertViewModel, bool>> vmProperty2 = Expression.Lambda<Func<RenewAlertViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l1I1il1I1lI1i), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel2, vmProperty2, Expression.Lambda<Func<l1I1il1I1lI1i, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), new BooleanToVisibilityTypeConverter()).DisposeWith(_0002);
		RenewAlertViewModel? viewModel3 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(RenewAlertViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<RenewAlertViewModel, string>> vmProperty3 = Expression.Lambda<Func<RenewAlertViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l1I1il1I1lI1i), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel3, vmProperty3, Expression.Lambda<Func<l1I1il1I1lI1i, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		RenewAlertViewModel? viewModel4 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(RenewAlertViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<RenewAlertViewModel, string>> vmProperty4 = Expression.Lambda<Func<RenewAlertViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l1I1il1I1lI1i), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel4, vmProperty4, Expression.Lambda<Func<l1I1il1I1lI1i, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		RenewAlertViewModel? viewModel5 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(RenewAlertViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<RenewAlertViewModel, ReactiveCommand<Unit, Unit>>> propertyName = Expression.Lambda<Func<RenewAlertViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l1I1il1I1lI1i), _0003_2007_2009._0002(530473358));
		this.BindCommand(viewModel5, propertyName, Expression.Lambda<Func<l1I1il1I1lI1i, TextBlock>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), _0003_2007_2009._0002(530473347)).DisposeWith(_0002);
		RenewAlertViewModel? viewModel6 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(RenewAlertViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<RenewAlertViewModel, ReactiveCommand<Unit, Unit>>> propertyName2 = Expression.Lambda<Func<RenewAlertViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l1I1il1I1lI1i), _0003_2007_2009._0002(530473358));
		this.BindCommand(viewModel6, propertyName2, Expression.Lambda<Func<l1I1il1I1lI1i, TextBlock>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), _0003_2007_2009._0002(530473347)).DisposeWith(_0002);
	}
}
