using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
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
using Splat;
using ZTRecorder.RxUiWpf.ViewModels;

namespace _002D;

public sealed class II11IliI1lI1 : ReactiveUserControl<RecordingsListViewModel>, IViewFor<RecordingsListViewModel>, IComponentConnector, IViewFor, IActivatableView
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();
	}

	public static readonly DependencyProperty _0002 = DependencyProperty.Register(_0003_2007_2009._0002(530473090), typeof(RecordingsListViewModel), typeof(II11IliI1lI1));

	private IDisposable m__0003;

	internal Grid a;

	internal TextBlock b;

	internal ListBox c;

	private bool _0005;

	public new RecordingsListViewModel ViewModel
	{
		get
		{
			return (RecordingsListViewModel)((DependencyObject)this).GetValue(II11IliI1lI1._0002);
		}
		set
		{
			((DependencyObject)this).SetValue(II11IliI1lI1._0002, (object)value);
		}
	}

	public II11IliI1lI1()
	{
		ViewModel = Locator.Current.GetService<RecordingsListViewModel>();
		InitializeComponent();
		((IActivatableView)this).WhenActivated((Action<CompositeDisposable>)_0002, (IViewFor?)null);
		IObservable<EventPattern<NotifyCollectionChangedEventArgs>> source = Observable.FromEventPattern<NotifyCollectionChangedEventHandler, NotifyCollectionChangedEventArgs>(_0002, _0003);
		this.m__0003 = source.Throttle(TimeSpan.FromSeconds(5.0)).Subscribe(_0002);
	}

	private object ynkgu8cbahxkr3fqplf37khpmywapuv5_200A_2007_200B_0002()
	{
		return ViewModel;
	}

	object IViewFor.get_ViewModel()
	{
		//ILSpy generated this explicit interface implementation from .override directive in ynkgu8cbahxkr3fqplf37khpmywapuv5  ​
		return this.ynkgu8cbahxkr3fqplf37khpmywapuv5_200A_2007_200B_0002();
	}

	private void ynkgu8cbahxkr3fqplf37khpmywapuv5_200A_2007_200B_0002(object _0002)
	{
		ViewModel = (RecordingsListViewModel)_0002;
	}

	void IViewFor.set_ViewModel(object _0002)
	{
		//ILSpy generated this explicit interface implementation from .override directive in ynkgu8cbahxkr3fqplf37khpmywapuv5  ​
		this.ynkgu8cbahxkr3fqplf37khpmywapuv5_200A_2007_200B_0002(_0002);
	}

	private void _0002()
	{
		((INotifyCollectionChanged)((ItemsControl)c).Items).CollectionChanged += _0002;
		this.m__0003?.Dispose();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_0005)
		{
			_0005 = true;
			Uri uri = new Uri(_0003_2007_2009._0002(530474048), UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	private void ynkgu8cbahxkr3fqplf37khpmywapuv5_200A_2007_200B_0002(int _0002, object _0003)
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
			a = (Grid)_0003;
			break;
		case 2:
			b = (TextBlock)_0003;
			break;
		case 3:
			c = (ListBox)_0003;
			break;
		default:
			_0005 = true;
			break;
		}
	}

	[_000E_2009_2007(1)]
	private void _0002(CompositeDisposable _0002)
	{
		RecordingsListViewModel viewModel = ViewModel;
		ParameterExpression parameterExpression = Expression.Parameter(typeof(RecordingsListViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<RecordingsListViewModel, ReadOnlyObservableCollection<RecordingViewModel>>> vmProperty = Expression.Lambda<Func<RecordingsListViewModel, ReadOnlyObservableCollection<RecordingViewModel>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(II11IliI1lI1), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel, vmProperty, Expression.Lambda<Func<II11IliI1lI1, IEnumerable>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		RecordingsListViewModel viewModel2 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(RecordingsListViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<RecordingsListViewModel, bool>> vmProperty2 = Expression.Lambda<Func<RecordingsListViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(II11IliI1lI1), _0003_2007_2009._0002(530473065));
		this.OneWayBind(viewModel2, vmProperty2, Expression.Lambda<Func<II11IliI1lI1, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		RecordingsListViewModel viewModel3 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(RecordingsListViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<RecordingsListViewModel, string>> vmProperty3 = Expression.Lambda<Func<RecordingsListViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(II11IliI1lI1), _0003_2007_2009._0002(530473065));
		this.OneWayBind(viewModel3, vmProperty3, Expression.Lambda<Func<II11IliI1lI1, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		RecordingsListViewModel viewModel4 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(RecordingsListViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<RecordingsListViewModel, bool>> vmProperty4 = Expression.Lambda<Func<RecordingsListViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(II11IliI1lI1), _0003_2007_2009._0002(530473065));
		this.OneWayBind(viewModel4, vmProperty4, Expression.Lambda<Func<II11IliI1lI1, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
	}

	private void _0002(NotifyCollectionChangedEventHandler _0002)
	{
		((INotifyCollectionChanged)((ItemsControl)c).Items).CollectionChanged += _0002;
	}

	private void _0003(NotifyCollectionChangedEventHandler _0002)
	{
		((INotifyCollectionChanged)((ItemsControl)c).Items).CollectionChanged -= _0002;
	}

	private void _0002(EventPattern<NotifyCollectionChangedEventArgs> _0002)
	{
		this._0002();
	}

	private void _0002(object _0002, NotifyCollectionChangedEventArgs _0003)
	{
		if (_0003.Action == NotifyCollectionChangedAction.Add)
		{
			c.ScrollIntoView(_0003.NewItems[0]);
		}
	}
}
