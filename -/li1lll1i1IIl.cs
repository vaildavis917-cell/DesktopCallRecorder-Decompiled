using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using MahApps.Metro.Controls;
using ReactiveUI;
using ZTRecorder.RxUiWpf.ViewModels;

namespace _002D;

public sealed class li1lll1i1IIl : ReactiveUserControl<ManualRecordingControlsViewModel>, IComponentConnector
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();
	}

	internal DockPanel a;

	internal ToggleSwitch b;

	internal Button c;

	internal ComboBox d;

	internal ComboBox e;

	private bool m__0002;

	public li1lll1i1IIl()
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
			Uri uri = new Uri(_0003_2007_2009._0002(530473534), UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	private void bab9ssjq4xzvcuwuw9dlp5e4p6e5pgwu_200A_2007_200B_0002(int _0002, object _0003)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		switch (_0002)
		{
		case 1:
			a = (DockPanel)_0003;
			break;
		case 2:
			b = (ToggleSwitch)_0003;
			break;
		case 3:
			c = (Button)_0003;
			break;
		case 4:
			d = (ComboBox)_0003;
			break;
		case 5:
			e = (ComboBox)_0003;
			break;
		default:
			this.m__0002 = true;
			break;
		}
	}

	[_000E_2009_2007(1)]
	private void _0002(CompositeDisposable _0002)
	{
		ManualRecordingControlsViewModel? viewModel = base.ViewModel;
		ParameterExpression parameterExpression = Expression.Parameter(typeof(ManualRecordingControlsViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<ManualRecordingControlsViewModel, bool>> vmProperty = Expression.Lambda<Func<ManualRecordingControlsViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(li1lll1i1IIl), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel, vmProperty, Expression.Lambda<Func<li1lll1i1IIl, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		ManualRecordingControlsViewModel? viewModel2 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(ManualRecordingControlsViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<ManualRecordingControlsViewModel, bool>> vmProperty2 = Expression.Lambda<Func<ManualRecordingControlsViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(li1lll1i1IIl), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel2, vmProperty2, Expression.Lambda<Func<li1lll1i1IIl, bool>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		ManualRecordingControlsViewModel? viewModel3 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(ManualRecordingControlsViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<ManualRecordingControlsViewModel, List<string>>> vmProperty3 = Expression.Lambda<Func<ManualRecordingControlsViewModel, List<string>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(li1lll1i1IIl), _0003_2007_2009._0002(530473065));
		this.OneWayBind(viewModel3, vmProperty3, Expression.Lambda<Func<li1lll1i1IIl, IEnumerable>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		ManualRecordingControlsViewModel? viewModel4 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(ManualRecordingControlsViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<ManualRecordingControlsViewModel, List<string>>> vmProperty4 = Expression.Lambda<Func<ManualRecordingControlsViewModel, List<string>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(li1lll1i1IIl), _0003_2007_2009._0002(530473065));
		this.OneWayBind(viewModel4, vmProperty4, Expression.Lambda<Func<li1lll1i1IIl, IEnumerable>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		ManualRecordingControlsViewModel? viewModel5 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(ManualRecordingControlsViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<ManualRecordingControlsViewModel, string>> vmProperty5 = Expression.Lambda<Func<ManualRecordingControlsViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(li1lll1i1IIl), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel5, vmProperty5, Expression.Lambda<Func<li1lll1i1IIl, object>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		ManualRecordingControlsViewModel? viewModel6 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(ManualRecordingControlsViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<ManualRecordingControlsViewModel, string>> vmProperty6 = Expression.Lambda<Func<ManualRecordingControlsViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(li1lll1i1IIl), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel6, vmProperty6, Expression.Lambda<Func<li1lll1i1IIl, object>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		ManualRecordingControlsViewModel? viewModel7 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(ManualRecordingControlsViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<ManualRecordingControlsViewModel, ReactiveCommand<Unit, Unit>>> propertyName = Expression.Lambda<Func<ManualRecordingControlsViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(li1lll1i1IIl), _0003_2007_2009._0002(530473358));
		this.BindCommand(viewModel7, propertyName, Expression.Lambda<Func<li1lll1i1IIl, Button>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
	}
}
