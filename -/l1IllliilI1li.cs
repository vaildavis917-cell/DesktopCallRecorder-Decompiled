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
using System.Windows.Markup;
using ReactiveUI;
using ZTRecorder.RxUiWpf.ViewModels;

namespace _002D;

public sealed class l1IllliilI1li : ReactiveUserControl<CurrentRecordingViewModel>, IComponentConnector
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();
	}

	internal DockPanel a;

	internal TextBlock b;

	internal TextBlock c;

	internal TextBlock d;

	internal TextBlock e;

	internal Button f;

	internal Button g;

	internal Button h;

	private bool m__0002;

	public l1IllliilI1li()
	{
		InitializeComponent();
		this.WhenActivated(_0002);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!this.m__0002)
		{
			this.m__0002 = true;
			Uri uri = new Uri(_0003_2007_2009._0002(530473057), UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	private void usu6cpszt4u24pbkrg7fjv56dgfcgsy3_200A_2007_200B_0002(int _0002, object _0003)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		switch (_0002)
		{
		case 1:
			a = (DockPanel)_0003;
			break;
		case 2:
			b = (TextBlock)_0003;
			break;
		case 3:
			c = (TextBlock)_0003;
			break;
		case 4:
			d = (TextBlock)_0003;
			break;
		case 5:
			e = (TextBlock)_0003;
			break;
		case 6:
			f = (Button)_0003;
			break;
		case 7:
			g = (Button)_0003;
			break;
		case 8:
			h = (Button)_0003;
			break;
		default:
			this.m__0002 = true;
			break;
		}
	}

	[_000E_2009_2007(1)]
	private void _0002(CompositeDisposable _0002)
	{
		CurrentRecordingViewModel? viewModel = base.ViewModel;
		ParameterExpression parameterExpression = Expression.Parameter(typeof(CurrentRecordingViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<CurrentRecordingViewModel, bool>> vmProperty = Expression.Lambda<Func<CurrentRecordingViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l1IllliilI1li), _0003_2007_2009._0002(530473065));
		this.OneWayBind(viewModel, vmProperty, Expression.Lambda<Func<l1IllliilI1li, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		CurrentRecordingViewModel? viewModel2 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(CurrentRecordingViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<CurrentRecordingViewModel, string>> vmProperty2 = Expression.Lambda<Func<CurrentRecordingViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l1IllliilI1li), _0003_2007_2009._0002(530473065));
		this.OneWayBind(viewModel2, vmProperty2, Expression.Lambda<Func<l1IllliilI1li, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		CurrentRecordingViewModel? viewModel3 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(CurrentRecordingViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<CurrentRecordingViewModel, string>> vmProperty3 = Expression.Lambda<Func<CurrentRecordingViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l1IllliilI1li), _0003_2007_2009._0002(530473065));
		this.OneWayBind(viewModel3, vmProperty3, Expression.Lambda<Func<l1IllliilI1li, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		CurrentRecordingViewModel? viewModel4 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(CurrentRecordingViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<CurrentRecordingViewModel, string>> vmProperty4 = Expression.Lambda<Func<CurrentRecordingViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l1IllliilI1li), _0003_2007_2009._0002(530473065));
		this.OneWayBind(viewModel4, vmProperty4, Expression.Lambda<Func<l1IllliilI1li, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		CurrentRecordingViewModel? viewModel5 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(CurrentRecordingViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<CurrentRecordingViewModel, string>> vmProperty5 = Expression.Lambda<Func<CurrentRecordingViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l1IllliilI1li), _0003_2007_2009._0002(530473065));
		this.OneWayBind(viewModel5, vmProperty5, Expression.Lambda<Func<l1IllliilI1li, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		CurrentRecordingViewModel? viewModel6 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(CurrentRecordingViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<CurrentRecordingViewModel, bool>> vmProperty6 = Expression.Lambda<Func<CurrentRecordingViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l1IllliilI1li), _0003_2007_2009._0002(530473065));
		this.OneWayBind(viewModel6, vmProperty6, Expression.Lambda<Func<l1IllliilI1li, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		CurrentRecordingViewModel? viewModel7 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(CurrentRecordingViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<CurrentRecordingViewModel, bool>> vmProperty7 = Expression.Lambda<Func<CurrentRecordingViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l1IllliilI1li), _0003_2007_2009._0002(530473065));
		this.OneWayBind(viewModel7, vmProperty7, Expression.Lambda<Func<l1IllliilI1li, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		CurrentRecordingViewModel? viewModel8 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(CurrentRecordingViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<CurrentRecordingViewModel, bool>> vmProperty8 = Expression.Lambda<Func<CurrentRecordingViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l1IllliilI1li), _0003_2007_2009._0002(530473065));
		this.OneWayBind(viewModel8, vmProperty8, Expression.Lambda<Func<l1IllliilI1li, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		CurrentRecordingViewModel? viewModel9 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(CurrentRecordingViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<CurrentRecordingViewModel, ReactiveCommand<Unit, Unit>>> propertyName = Expression.Lambda<Func<CurrentRecordingViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l1IllliilI1li), _0003_2007_2009._0002(530473065));
		this.BindCommand(viewModel9, propertyName, Expression.Lambda<Func<l1IllliilI1li, Button>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		CurrentRecordingViewModel? viewModel10 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(CurrentRecordingViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<CurrentRecordingViewModel, ReactiveCommand<Unit, Unit>>> propertyName2 = Expression.Lambda<Func<CurrentRecordingViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l1IllliilI1li), _0003_2007_2009._0002(530473065));
		this.BindCommand(viewModel10, propertyName2, Expression.Lambda<Func<l1IllliilI1li, Button>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		CurrentRecordingViewModel? viewModel11 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(CurrentRecordingViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<CurrentRecordingViewModel, ReactiveCommand<Unit, Unit>>> propertyName3 = Expression.Lambda<Func<CurrentRecordingViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l1IllliilI1li), _0003_2007_2009._0002(530473065));
		this.BindCommand(viewModel11, propertyName3, Expression.Lambda<Func<l1IllliilI1li, Button>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
	}
}
