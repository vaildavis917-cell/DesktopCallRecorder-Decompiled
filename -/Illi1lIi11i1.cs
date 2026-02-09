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

public sealed class Illi1lIi11i1 : ReactiveUserControl<MenuViewModel>, IComponentConnector
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();
	}

	internal MenuItem a;

	internal MenuItem b;

	internal MenuItem c;

	private bool m__0002;

	public Illi1lIi11i1()
	{
		InitializeComponent();
		this.WhenActivated(_0002);
	}

	private void _0002(object _0002, RoutedEventArgs _0003)
	{
		Application.Current.Shutdown();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!this.m__0002)
		{
			this.m__0002 = true;
			Uri uri = new Uri(_0003_2007_2009._0002(530473970), UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	private void whjjffmqxsdgjp4gn9k64hfz7nfx8vt6_200A_2007_200B_0002(int _0002, object _0003)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		switch (_0002)
		{
		case 1:
			a = (MenuItem)_0003;
			break;
		case 2:
			b = (MenuItem)_0003;
			break;
		case 3:
			c = (MenuItem)_0003;
			break;
		case 4:
			((MenuItem)_0003).Click += new RoutedEventHandler(this._0002);
			break;
		default:
			this.m__0002 = true;
			break;
		}
	}

	[_000E_2009_2007(1)]
	private void _0002(CompositeDisposable _0002)
	{
		MenuViewModel? viewModel = base.ViewModel;
		ParameterExpression parameterExpression = Expression.Parameter(typeof(MenuViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<MenuViewModel, ReactiveCommand<Unit, Unit>>> propertyName = Expression.Lambda<Func<MenuViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(Illi1lIi11i1), _0003_2007_2009._0002(530473358));
		this.BindCommand(viewModel, propertyName, Expression.Lambda<Func<Illi1lIi11i1, MenuItem>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		MenuViewModel? viewModel2 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(MenuViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<MenuViewModel, ReactiveCommand<Unit, Unit>>> propertyName2 = Expression.Lambda<Func<MenuViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(Illi1lIi11i1), _0003_2007_2009._0002(530473358));
		this.BindCommand(viewModel2, propertyName2, Expression.Lambda<Func<Illi1lIi11i1, MenuItem>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		MenuViewModel? viewModel3 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(MenuViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<MenuViewModel, ReactiveCommand<Unit, Unit>>> propertyName3 = Expression.Lambda<Func<MenuViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(Illi1lIi11i1), _0003_2007_2009._0002(530473065));
		this.BindCommand(viewModel3, propertyName3, Expression.Lambda<Func<Illi1lIi11i1, MenuItem>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
	}
}
