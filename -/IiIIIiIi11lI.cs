using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reflection;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Markup;
using ReactiveUI;
using ZTRecorder.RxUiWpf.ViewModels;

namespace _002D;

public sealed class IiIIIiIi11lI : ReactiveUserControl<FolderAccessViewModel>, IComponentConnector
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();
	}

	internal Run a;

	private bool m__0002;

	public IiIIIiIi11lI()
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
			Uri uri = new Uri(_0003_2007_2009._0002(530473388), UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	private void _6q24gslmy8qcjanj4b29e7l3tcacw6h8_200A_2007_200B_0002(int _0002, object _0003)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected O, but got Unknown
		if (_0002 == 1)
		{
			a = (Run)_0003;
		}
		else
		{
			this.m__0002 = true;
		}
	}

	[_000E_2009_2007(1)]
	private void _0002(CompositeDisposable _0002)
	{
		FolderAccessViewModel? viewModel = base.ViewModel;
		ParameterExpression parameterExpression = Expression.Parameter(typeof(FolderAccessViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<FolderAccessViewModel, string>> vmProperty = Expression.Lambda<Func<FolderAccessViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IiIIIiIi11lI), _0003_2007_2009._0002(530473065));
		this.OneWayBind(viewModel, vmProperty, Expression.Lambda<Func<IiIIIiIi11lI, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		FolderAccessViewModel? viewModel2 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(FolderAccessViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<FolderAccessViewModel, ReactiveCommand<Unit, Unit>>> propertyName = Expression.Lambda<Func<FolderAccessViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IiIIIiIi11lI), _0003_2007_2009._0002(530473358));
		this.BindCommand(viewModel2, propertyName, Expression.Lambda<Func<IiIIIiIi11lI, Run>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), _0003_2007_2009._0002(530473347)).DisposeWith(_0002);
	}
}
