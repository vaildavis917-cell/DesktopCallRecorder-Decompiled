using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ReactiveUI;
using ZTRecorder.RxUiWpf.ViewModels;

namespace ZTRecorder.RxUiWpf.Views;

public class RecordingView : ReactiveUserControl<RecordingViewModel>, IComponentConnector
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();

		public static Func<bool, bool> _0003;

		internal bool _0002(bool _0002)
		{
			return _0002;
		}
	}

	internal TextBlock Path;

	internal Button PlayButton;

	internal TextBlock DateTimeStr;

	internal TextBlock Title;

	internal TextBlock Duration;

	internal Button ToggleCommentButton;

	internal Button DeleteButton;

	internal StackPanel CommentRegion;

	internal TextBlock CommentLabel;

	internal TextBox CommentBox;

	internal TextBlock CommentField;

	private bool _contentLoaded;

	public RecordingView()
	{
		InitializeComponent();
		this.WhenActivated([_000E_2009_2007(1)] (CompositeDisposable disposalReg) =>
		{
			RecordingViewModel? viewModel = base.ViewModel;
			ParameterExpression parameterExpression = Expression.Parameter(typeof(RecordingViewModel), _0003_2007_2009._0002(530473470));
			Expression<Func<RecordingViewModel, string>> vmProperty = Expression.Lambda<Func<RecordingViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
			parameterExpression = Expression.Parameter(typeof(RecordingView), _0003_2007_2009._0002(530473358));
			this.OneWayBind(viewModel, vmProperty, Expression.Lambda<Func<RecordingView, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(disposalReg);
			RecordingViewModel? viewModel2 = base.ViewModel;
			parameterExpression = Expression.Parameter(typeof(RecordingViewModel), _0003_2007_2009._0002(530473470));
			Expression<Func<RecordingViewModel, string>> vmProperty2 = Expression.Lambda<Func<RecordingViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
			parameterExpression = Expression.Parameter(typeof(RecordingView), _0003_2007_2009._0002(530473358));
			this.OneWayBind(viewModel2, vmProperty2, Expression.Lambda<Func<RecordingView, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(disposalReg);
			RecordingViewModel? viewModel3 = base.ViewModel;
			parameterExpression = Expression.Parameter(typeof(RecordingViewModel), _0003_2007_2009._0002(530473470));
			Expression<Func<RecordingViewModel, string>> vmProperty3 = Expression.Lambda<Func<RecordingViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
			parameterExpression = Expression.Parameter(typeof(RecordingView), _0003_2007_2009._0002(530473358));
			this.OneWayBind(viewModel3, vmProperty3, Expression.Lambda<Func<RecordingView, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(disposalReg);
			RecordingViewModel? viewModel4 = base.ViewModel;
			parameterExpression = Expression.Parameter(typeof(RecordingViewModel), _0003_2007_2009._0002(530473470));
			Expression<Func<RecordingViewModel, string>> vmProperty4 = Expression.Lambda<Func<RecordingViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
			parameterExpression = Expression.Parameter(typeof(RecordingView), _0003_2007_2009._0002(530473358));
			this.OneWayBind(viewModel4, vmProperty4, Expression.Lambda<Func<RecordingView, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(disposalReg);
			RecordingViewModel? viewModel5 = base.ViewModel;
			parameterExpression = Expression.Parameter(typeof(RecordingViewModel), _0003_2007_2009._0002(530473470));
			Expression<Func<RecordingViewModel, ReactiveCommand<Unit, Unit>>> propertyName = Expression.Lambda<Func<RecordingViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
			parameterExpression = Expression.Parameter(typeof(RecordingView), _0003_2007_2009._0002(530473358));
			this.BindCommand(viewModel5, propertyName, Expression.Lambda<Func<RecordingView, Button>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(disposalReg);
			RecordingViewModel? viewModel6 = base.ViewModel;
			parameterExpression = Expression.Parameter(typeof(RecordingViewModel), _0003_2007_2009._0002(530473470));
			Expression<Func<RecordingViewModel, ReactiveCommand<Unit, Unit>>> propertyName2 = Expression.Lambda<Func<RecordingViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
			parameterExpression = Expression.Parameter(typeof(RecordingView), _0003_2007_2009._0002(530473358));
			this.BindCommand(viewModel6, propertyName2, Expression.Lambda<Func<RecordingView, Button>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(disposalReg);
			RecordingViewModel? viewModel7 = base.ViewModel;
			parameterExpression = Expression.Parameter(typeof(RecordingViewModel), _0003_2007_2009._0002(530473470));
			Expression<Func<RecordingViewModel, ReactiveCommand<Unit, Unit>>> propertyName3 = Expression.Lambda<Func<RecordingViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
			parameterExpression = Expression.Parameter(typeof(RecordingView), _0003_2007_2009._0002(530473358));
			this.BindCommand(viewModel7, propertyName3, Expression.Lambda<Func<RecordingView, Button>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(disposalReg);
			RecordingViewModel? viewModel8 = base.ViewModel;
			parameterExpression = Expression.Parameter(typeof(RecordingViewModel), _0003_2007_2009._0002(530473470));
			Expression<Func<RecordingViewModel, bool>> vmProperty5 = Expression.Lambda<Func<RecordingViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
			parameterExpression = Expression.Parameter(typeof(RecordingView), _0003_2007_2009._0002(530473358));
			this.OneWayBind(viewModel8, vmProperty5, Expression.Lambda<Func<RecordingView, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(disposalReg);
			RecordingViewModel? viewModel9 = base.ViewModel;
			parameterExpression = Expression.Parameter(typeof(RecordingViewModel), _0003_2007_2009._0002(530473470));
			Expression<Func<RecordingViewModel, bool>> vmProperty6 = Expression.Lambda<Func<RecordingViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
			parameterExpression = Expression.Parameter(typeof(RecordingView), _0003_2007_2009._0002(530473358));
			this.OneWayBind(viewModel9, vmProperty6, Expression.Lambda<Func<RecordingView, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(disposalReg);
			RecordingViewModel? viewModel10 = base.ViewModel;
			parameterExpression = Expression.Parameter(typeof(RecordingViewModel), _0003_2007_2009._0002(530473470));
			Expression<Func<RecordingViewModel, bool>> vmProperty7 = Expression.Lambda<Func<RecordingViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
			parameterExpression = Expression.Parameter(typeof(RecordingView), _0003_2007_2009._0002(530473358));
			this.OneWayBind(viewModel10, vmProperty7, Expression.Lambda<Func<RecordingView, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }));
			RecordingViewModel? viewModel11 = base.ViewModel;
			parameterExpression = Expression.Parameter(typeof(RecordingViewModel), _0003_2007_2009._0002(530473470));
			Expression<Func<RecordingViewModel, string>> vmProperty8 = Expression.Lambda<Func<RecordingViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
			parameterExpression = Expression.Parameter(typeof(RecordingView), _0003_2007_2009._0002(530473358));
			this.OneWayBind(viewModel11, vmProperty8, Expression.Lambda<Func<RecordingView, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(disposalReg);
			RecordingViewModel? viewModel12 = base.ViewModel;
			parameterExpression = Expression.Parameter(typeof(RecordingViewModel), _0003_2007_2009._0002(530473470));
			Expression<Func<RecordingViewModel, string>> vmProperty9 = Expression.Lambda<Func<RecordingViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
			parameterExpression = Expression.Parameter(typeof(RecordingView), _0003_2007_2009._0002(530473358));
			this.Bind(viewModel12, vmProperty9, Expression.Lambda<Func<RecordingView, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(disposalReg);
			RecordingViewModel? viewModel13 = base.ViewModel;
			parameterExpression = Expression.Parameter(typeof(RecordingViewModel), _0003_2007_2009._0002(530473470));
			Expression<Func<RecordingViewModel, ReactiveCommand<Unit, Unit>>> propertyName4 = Expression.Lambda<Func<RecordingViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
			parameterExpression = Expression.Parameter(typeof(RecordingView), _0003_2007_2009._0002(530473358));
			this.BindCommand(viewModel13, propertyName4, Expression.Lambda<Func<RecordingView, TextBox>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), _0003_2007_2009._0002(530474160)).DisposeWith(disposalReg);
			parameterExpression = Expression.Parameter(typeof(RecordingView), _0003_2007_2009._0002(530465896));
			this.WhenAnyValue(Expression.Lambda<Func<RecordingView, bool>>(Expression.Property(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/, typeof(ReactiveUserControl<RecordingViewModel>).TypeHandle)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).Where(_0002._0002._0002).Do(delegate
			{
				((UIElement)CommentBox).Focus();
			})
				.Subscribe()
				.DisposeWith(disposalReg);
		});
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri uri = new Uri(_0003_2007_2009._0002(530474126), UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		switch (connectionId)
		{
		case 1:
			Path = (TextBlock)target;
			break;
		case 2:
			PlayButton = (Button)target;
			break;
		case 3:
			DateTimeStr = (TextBlock)target;
			break;
		case 4:
			Title = (TextBlock)target;
			break;
		case 5:
			Duration = (TextBlock)target;
			break;
		case 6:
			ToggleCommentButton = (Button)target;
			break;
		case 7:
			DeleteButton = (Button)target;
			break;
		case 8:
			CommentRegion = (StackPanel)target;
			break;
		case 9:
			CommentLabel = (TextBlock)target;
			break;
		case 10:
			CommentBox = (TextBox)target;
			break;
		case 11:
			CommentField = (TextBlock)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
