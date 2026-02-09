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

namespace ZTRecorder.RxUiWpf.Views;

public class NotificationView : ReactiveUserControl<NotificationViewModel>, IComponentConnector
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();
	}

	internal TextBlock Title;

	internal TextBlock Text;

	internal Button HideButton;

	internal TextBlock Link;

	private bool _contentLoaded;

	public NotificationView()
	{
		InitializeComponent();
		this.WhenActivated([_000E_2009_2007(1)] (CompositeDisposable disposalReg) =>
		{
			NotificationViewModel? viewModel = base.ViewModel;
			ParameterExpression parameterExpression = Expression.Parameter(typeof(NotificationViewModel), _0003_2007_2009._0002(530473470));
			Expression<Func<NotificationViewModel, string>> vmProperty = Expression.Lambda<Func<NotificationViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
			parameterExpression = Expression.Parameter(typeof(NotificationView), _0003_2007_2009._0002(530473358));
			this.OneWayBind(viewModel, vmProperty, Expression.Lambda<Func<NotificationView, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(disposalReg);
			NotificationViewModel? viewModel2 = base.ViewModel;
			parameterExpression = Expression.Parameter(typeof(NotificationViewModel), _0003_2007_2009._0002(530473470));
			Expression<Func<NotificationViewModel, string>> vmProperty2 = Expression.Lambda<Func<NotificationViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
			parameterExpression = Expression.Parameter(typeof(NotificationView), _0003_2007_2009._0002(530473358));
			this.OneWayBind(viewModel2, vmProperty2, Expression.Lambda<Func<NotificationView, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(disposalReg);
			NotificationViewModel? viewModel3 = base.ViewModel;
			parameterExpression = Expression.Parameter(typeof(NotificationViewModel), _0003_2007_2009._0002(530473470));
			Expression<Func<NotificationViewModel, ReactiveCommand<Unit, Unit>>> propertyName = Expression.Lambda<Func<NotificationViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
			parameterExpression = Expression.Parameter(typeof(NotificationView), _0003_2007_2009._0002(530473358));
			this.BindCommand(viewModel3, propertyName, Expression.Lambda<Func<NotificationView, Button>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(disposalReg);
			NotificationViewModel? viewModel4 = base.ViewModel;
			parameterExpression = Expression.Parameter(typeof(NotificationViewModel), _0003_2007_2009._0002(530473042));
			Expression<Func<NotificationViewModel, bool>> vmProperty3 = Expression.Lambda<Func<NotificationViewModel, bool>>(Expression.Property(Expression.Property(Expression.Constant(this, typeof(NotificationView)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/, typeof(ReactiveUserControl<NotificationViewModel>).TypeHandle)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
			parameterExpression = Expression.Parameter(typeof(NotificationView), _0003_2007_2009._0002(530473065));
			this.OneWayBind(viewModel4, vmProperty3, Expression.Lambda<Func<NotificationView, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), new BooleanToVisibilityTypeConverter()).DisposeWith(disposalReg);
			NotificationViewModel? viewModel5 = base.ViewModel;
			parameterExpression = Expression.Parameter(typeof(NotificationViewModel), _0003_2007_2009._0002(530473042));
			Expression<Func<NotificationViewModel, string>> vmProperty4 = Expression.Lambda<Func<NotificationViewModel, string>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
			parameterExpression = Expression.Parameter(typeof(NotificationView), _0003_2007_2009._0002(530473065));
			this.OneWayBind(viewModel5, vmProperty4, Expression.Lambda<Func<NotificationView, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(disposalReg);
			NotificationViewModel? viewModel6 = base.ViewModel;
			parameterExpression = Expression.Parameter(typeof(NotificationViewModel), _0003_2007_2009._0002(530473042));
			Expression<Func<NotificationViewModel, ReactiveCommand<Unit, Unit>>> propertyName2 = Expression.Lambda<Func<NotificationViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
			parameterExpression = Expression.Parameter(typeof(NotificationView), _0003_2007_2009._0002(530473065));
			this.BindCommand(viewModel6, propertyName2, Expression.Lambda<Func<NotificationView, TextBlock>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), _0003_2007_2009._0002(530473347)).DisposeWith(disposalReg);
		});
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri(_0003_2007_2009._0002(530473913), UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			Title = (TextBlock)target;
			break;
		case 2:
			Text = (TextBlock)target;
			break;
		case 3:
			HideButton = (Button)target;
			break;
		case 4:
			Link = (TextBlock)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
