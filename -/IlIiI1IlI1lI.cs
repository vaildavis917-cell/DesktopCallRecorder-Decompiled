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

public sealed class IlIiI1IlI1lI : ReactiveUserControl<SettingsViewModel>, IComponentConnector
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();
	}

	internal Run a;

	internal Run b;

	internal Run c;

	internal Run d;

	internal Run e;

	internal Run f;

	internal Run g;

	internal Run h;

	internal Run i;

	internal Run j;

	internal Run k;

	internal Run l;

	internal Run m;

	internal Run n;

	internal Button o;

	private bool m__0002;

	public IlIiI1IlI1lI()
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
			Uri uri = new Uri(_0003_2007_2009._0002(530474416), UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	private void _3naf9qcahyyyax93evy8vj2tgrchz2ce_200A_2007_200B_0002(int _0002, object _0003)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected O, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Expected O, but got Unknown
		switch (_0002)
		{
		case 1:
			a = (Run)_0003;
			break;
		case 2:
			b = (Run)_0003;
			break;
		case 3:
			c = (Run)_0003;
			break;
		case 4:
			d = (Run)_0003;
			break;
		case 5:
			e = (Run)_0003;
			break;
		case 6:
			f = (Run)_0003;
			break;
		case 7:
			g = (Run)_0003;
			break;
		case 8:
			h = (Run)_0003;
			break;
		case 9:
			i = (Run)_0003;
			break;
		case 10:
			j = (Run)_0003;
			break;
		case 11:
			k = (Run)_0003;
			break;
		case 12:
			l = (Run)_0003;
			break;
		case 13:
			m = (Run)_0003;
			break;
		case 14:
			n = (Run)_0003;
			break;
		case 15:
			o = (Button)_0003;
			break;
		default:
			this.m__0002 = true;
			break;
		}
	}

	[_000E_2009_2007(1)]
	private void _0002(CompositeDisposable _0002)
	{
		SettingsViewModel? viewModel = base.ViewModel;
		ParameterExpression parameterExpression = Expression.Parameter(typeof(SettingsViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsViewModel, string>> vmProperty = Expression.Lambda<Func<SettingsViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IlIiI1IlI1lI), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel, vmProperty, Expression.Lambda<Func<IlIiI1IlI1lI, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsViewModel? viewModel2 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsViewModel, string>> vmProperty2 = Expression.Lambda<Func<SettingsViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IlIiI1IlI1lI), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel2, vmProperty2, Expression.Lambda<Func<IlIiI1IlI1lI, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsViewModel? viewModel3 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsViewModel, string>> vmProperty3 = Expression.Lambda<Func<SettingsViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IlIiI1IlI1lI), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel3, vmProperty3, Expression.Lambda<Func<IlIiI1IlI1lI, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsViewModel? viewModel4 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsViewModel, string>> vmProperty4 = Expression.Lambda<Func<SettingsViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IlIiI1IlI1lI), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel4, vmProperty4, Expression.Lambda<Func<IlIiI1IlI1lI, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsViewModel? viewModel5 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsViewModel, int>> vmProperty5 = Expression.Lambda<Func<SettingsViewModel, int>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IlIiI1IlI1lI), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel5, vmProperty5, Expression.Lambda<Func<IlIiI1IlI1lI, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsViewModel? viewModel6 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsViewModel, int>> vmProperty6 = Expression.Lambda<Func<SettingsViewModel, int>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IlIiI1IlI1lI), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel6, vmProperty6, Expression.Lambda<Func<IlIiI1IlI1lI, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsViewModel? viewModel7 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsViewModel, string>> vmProperty7 = Expression.Lambda<Func<SettingsViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IlIiI1IlI1lI), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel7, vmProperty7, Expression.Lambda<Func<IlIiI1IlI1lI, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsViewModel? viewModel8 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsViewModel, string>> vmProperty8 = Expression.Lambda<Func<SettingsViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IlIiI1IlI1lI), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel8, vmProperty8, Expression.Lambda<Func<IlIiI1IlI1lI, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsViewModel? viewModel9 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsViewModel, string>> vmProperty9 = Expression.Lambda<Func<SettingsViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IlIiI1IlI1lI), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel9, vmProperty9, Expression.Lambda<Func<IlIiI1IlI1lI, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsViewModel? viewModel10 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsViewModel, string>> vmProperty10 = Expression.Lambda<Func<SettingsViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IlIiI1IlI1lI), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel10, vmProperty10, Expression.Lambda<Func<IlIiI1IlI1lI, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsViewModel? viewModel11 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsViewModel, string>> vmProperty11 = Expression.Lambda<Func<SettingsViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IlIiI1IlI1lI), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel11, vmProperty11, Expression.Lambda<Func<IlIiI1IlI1lI, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsViewModel? viewModel12 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsViewModel, string>> vmProperty12 = Expression.Lambda<Func<SettingsViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IlIiI1IlI1lI), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel12, vmProperty12, Expression.Lambda<Func<IlIiI1IlI1lI, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsViewModel? viewModel13 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsViewModel, ReactiveCommand<Unit, Unit>>> propertyName = Expression.Lambda<Func<SettingsViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IlIiI1IlI1lI), _0003_2007_2009._0002(530473358));
		this.BindCommand(viewModel13, propertyName, Expression.Lambda<Func<IlIiI1IlI1lI, Button>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsViewModel? viewModel14 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsViewModel, string>> vmProperty13 = Expression.Lambda<Func<SettingsViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IlIiI1IlI1lI), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel14, vmProperty13, Expression.Lambda<Func<IlIiI1IlI1lI, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsViewModel? viewModel15 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsViewModel, string>> vmProperty14 = Expression.Lambda<Func<SettingsViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IlIiI1IlI1lI), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel15, vmProperty14, Expression.Lambda<Func<IlIiI1IlI1lI, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
	}
}
