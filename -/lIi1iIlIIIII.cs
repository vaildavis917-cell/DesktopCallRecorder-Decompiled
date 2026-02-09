using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reactive.Disposables;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ReactiveUI;
using Splat;
using ZTRecorder.RxUiWpf.ViewModels;

namespace _002D;

public sealed class lIi1iIlIIIII : ReactiveUserControl<NotificationsListViewModel>, IComponentConnector
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();
	}

	internal Grid a;

	internal ListBox b;

	private bool m__0002;

	public lIi1iIlIIIII()
	{
		base.ViewModel = Locator.Current.GetService<NotificationsListViewModel>();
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
			Uri uri = new Uri(_0003_2007_2009._0002(530473848), UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	private void _7gen2fthfh7ugfpvr5ks4v6mmavuc3qv_200A_2007_200B_0002(int _0002, object _0003)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		switch (_0002)
		{
		case 1:
			a = (Grid)_0003;
			break;
		case 2:
			b = (ListBox)_0003;
			break;
		default:
			this.m__0002 = true;
			break;
		}
	}

	[_000E_2009_2007(1)]
	private void _0002(CompositeDisposable _0002)
	{
		NotificationsListViewModel? viewModel = base.ViewModel;
		ParameterExpression parameterExpression = Expression.Parameter(typeof(NotificationsListViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<NotificationsListViewModel, ReadOnlyObservableCollection<NotificationViewModel>>> vmProperty = Expression.Lambda<Func<NotificationsListViewModel, ReadOnlyObservableCollection<NotificationViewModel>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(lIi1iIlIIIII), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel, vmProperty, Expression.Lambda<Func<lIi1iIlIIIII, IEnumerable>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		NotificationsListViewModel? viewModel2 = base.ViewModel;
		parameterExpression = Expression.Parameter(typeof(NotificationsListViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<NotificationsListViewModel, bool>> vmProperty2 = Expression.Lambda<Func<NotificationsListViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(lIi1iIlIIIII), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel2, vmProperty2, Expression.Lambda<Func<lIi1iIlIIIII, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
	}
}
