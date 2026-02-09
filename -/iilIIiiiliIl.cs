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
using System.Windows.Media;
using ReactiveUI;
using ZTRecorder.RxUiWpf.ViewModels;

namespace _002D;

public sealed class iilIIiiiliIl : ReactiveUserControl<FairUsageViewModel>, IComponentConnector
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();
	}

	internal Border a;

	internal Run b;

	internal Run c;

	private bool m__0002;

	public iilIIiiiliIl()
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
			Uri uri = new Uri(_0003_2007_2009._0002(530473020), UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	private void beube9huqgaz9rkx3629hdruwcm9zgsa_200A_2007_200B_0002(int _0002, object _0003)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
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
		default:
			this.m__0002 = true;
			break;
		}
	}

	[_000E_2009_2007(1)]
	private void _0002(CompositeDisposable _0002)
	{
		FairUsageViewModel? viewModel = base.ViewModel;
		ParameterExpression parameterExpression = Expression.Parameter(typeof(FairUsageViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<FairUsageViewModel, string>> vmProperty = Expression.Lambda<Func<FairUsageViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(iilIIiiiliIl), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel, vmProperty, Expression.Lambda<Func<iilIIiiiliIl, Brush>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		FairUsageViewModel? viewModel2 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(FairUsageViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<FairUsageViewModel, string>> vmProperty2 = Expression.Lambda<Func<FairUsageViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(iilIIiiiliIl), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel2, vmProperty2, Expression.Lambda<Func<iilIIiiiliIl, Brush>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		FairUsageViewModel? viewModel3 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(FairUsageViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<FairUsageViewModel, int>> vmProperty3 = Expression.Lambda<Func<FairUsageViewModel, int>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(iilIIiiiliIl), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel3, vmProperty3, Expression.Lambda<Func<iilIIiiiliIl, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		FairUsageViewModel? viewModel4 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(FairUsageViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<FairUsageViewModel, string>> vmProperty4 = Expression.Lambda<Func<FairUsageViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(iilIIiiiliIl), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel4, vmProperty4, Expression.Lambda<Func<iilIIiiiliIl, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		FairUsageViewModel? viewModel5 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(FairUsageViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<FairUsageViewModel, ReactiveCommand<Unit, Unit>>> propertyName = Expression.Lambda<Func<FairUsageViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(iilIIiiiliIl), _0003_2007_2009._0002(530473358));
		this.BindCommand(viewModel5, propertyName, Expression.Lambda<Func<iilIIiiiliIl, Run>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), _0003_2007_2009._0002(530473347)).DisposeWith(_0002);
	}
}
