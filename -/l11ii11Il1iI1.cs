using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reflection;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Markup;
using MahApps.Metro.Controls;
using ReactiveUI;
using Splat;
using ZTRecorder.RxUiWpf.ViewModels;

namespace _002D;

public sealed class l11ii11Il1iI1 : MetroWindow, IViewFor<MainViewModel>, IComponentConnector, IViewFor, IActivatableView
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();
	}

	private _0008_2005 m__0002;

	public static readonly DependencyProperty _0003 = DependencyProperty.Register(_0003_2007_2009._0002(530473090), typeof(MainViewModel), typeof(l11ii11Il1iI1), new PropertyMetadata((PropertyChangedCallback)null));

	private bool m__0005;

	internal Illi1lIi11i1 a;

	internal l1I1il1I1lI1i b;

	internal iilIIiiiliIl c;

	internal lIi1iIlIIIII _0008;

	internal li1lll1i1IIl d;

	internal l1IllliilI1li e;

	internal ii1i1i1IIlll f;

	internal II11IliI1lI1 g;

	internal IiIIIiIi11lI h;

	internal IlIiI1IlI1lI i;

	private bool m__0006;

	public MainViewModel ViewModel
	{
		get
		{
			return (MainViewModel)((DependencyObject)this).GetValue(l11ii11Il1iI1._0003);
		}
		set
		{
			((DependencyObject)this).SetValue(l11ii11Il1iI1._0003, (object)value);
		}
	}

	public l11ii11Il1iI1(MainViewModel _0002, _0008_2004_2009 _0003, _0008_2005 _0005)
	{
		this.m__0002 = _0005;
		ViewModel = _0002;
		ViewModel.RenewAlertViewModelProp = Locator.Current.GetService<RenewAlertViewModel>();
		ViewModel.FairUsageViewModelProp = Locator.Current.GetService<FairUsageViewModel>();
		ViewModel.MenuViewModelProp = Locator.Current.GetService<MenuViewModel>();
		ViewModel.SettingsModelProp = Locator.Current.GetService<SettingsViewModel>();
		ViewModel.ManualRecordingControlsViewModelProp = Locator.Current.GetService<ManualRecordingControlsViewModel>();
		ViewModel.CurrentRecordingViewModelProp = Locator.Current.GetService<CurrentRecordingViewModel>();
		ViewModel.FolderAccessViewModelProp = Locator.Current.GetService<FolderAccessViewModel>();
		((IActivatableView)this).WhenActivated((Action<CompositeDisposable>)this._0002, (IViewFor?)null);
		InitializeComponent();
		try
		{
			_0005.Subscribe(Observer.Create<_000E_2005>(this._0002));
			_0003.Subscribe(Observer.Create<Unit>(this._0002));
		}
		catch (Exception ex)
		{
			_0002_2000_2001._0003(_0003_2007_2009._0002(530473261), new object[1] { ex.Message });
		}
	}

	private object tya7t64ag58dfe673eavfr7z859j2z7y_200A_2007_200B_0002()
	{
		return ViewModel;
	}

	object IViewFor.get_ViewModel()
	{
		//ILSpy generated this explicit interface implementation from .override directive in tya7t64ag58dfe673eavfr7z859j2z7y  ​
		return this.tya7t64ag58dfe673eavfr7z859j2z7y_200A_2007_200B_0002();
	}

	private void tya7t64ag58dfe673eavfr7z859j2z7y_200A_2007_200B_0002(object _0002)
	{
		ViewModel = (MainViewModel)_0002;
	}

	void IViewFor.set_ViewModel(object _0002)
	{
		//ILSpy generated this explicit interface implementation from .override directive in tya7t64ag58dfe673eavfr7z859j2z7y  ​
		this.tya7t64ag58dfe673eavfr7z859j2z7y_200A_2007_200B_0002(_0002);
	}

	private bool _0002()
	{
		return this.m__0005;
	}

	private void _0002(bool _0002)
	{
		this.m__0005 = _0002;
		if (_0002)
		{
			_0003();
		}
		else
		{
			_0006();
		}
	}

	protected override void OnClosing(CancelEventArgs _0002)
	{
		base.OnClosing(_0002);
		_0002.Cancel = true;
		((Window)this).WindowState = (WindowState)1;
		((Window)this).ShowInTaskbar = false;
		if (this._0002())
		{
			_0003();
		}
	}

	protected override void OnActivated(EventArgs _0002)
	{
		((Window)this).ShowInTaskbar = true;
		((Window)this).OnActivated(_0002);
	}

	public void _0002()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		if ((int)((Window)this).WindowState == 1 || (int)((UIElement)this).Visibility == 1)
		{
			((Window)this).Show();
			((Window)this).WindowState = (WindowState)0;
		}
		((Window)this).Activate();
		((Window)this).Topmost = true;
		((Window)this).Topmost = false;
		((Window)this).ShowInTaskbar = true;
		((UIElement)this).Focus();
	}

	private void _0003()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			IntPtr handle = new WindowInteropHelper((Window)(object)this).Handle;
			((Window)this).ShowInTaskbar = false;
			((Window)this).WindowStyle = (WindowStyle)0;
			_0002_2006_2009._0002(handle);
		}
		catch (Exception ex)
		{
			_0002_2000_2001._0003(_0003_2007_2009._0002(530473697), new object[1] { ex.Message });
		}
	}

	public void _0005()
	{
		if (_0002())
		{
			_0008();
		}
		else
		{
			this._0002();
		}
	}

	internal void _0008()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((int)((Window)this).WindowStyle != 0)
			{
				return;
			}
			if (this.m__0002._0008_2005_200A_2007_200B_0002())
			{
				((Window)this).Topmost = true;
				((Window)this).Topmost = false;
				((UIElement)this).Focus();
				l1li1iill1Il l1li1iill1Il2 = new l1li1iill1Il();
				if (((Window)l1li1iill1Il2).ShowDialog() != true || !this.m__0002._0008_2005_200A_2007_200B_0002(l1li1iill1Il2._0002()))
				{
					return;
				}
			}
			((Window)this).ShowInTaskbar = true;
			((Window)this).WindowStyle = (WindowStyle)1;
			((Window)this).Show();
			this._0002();
		}
		catch (Exception ex)
		{
			_0002_2000_2001._0003(_0003_2007_2009._0002(530473616), new object[1] { ex.Message });
		}
	}

	private void _0002(object _0002, EventArgs _0003)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		if (this._0002() && (int)((Window)this).WindowState == 1)
		{
			this._0003();
		}
	}

	private void _0006()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			((Window)this).ShowInTaskbar = true;
			((Window)this).WindowStyle = (WindowStyle)1;
			_0002_2006_2009._0003(new WindowInteropHelper((Window)(object)this).Handle);
		}
		catch (Exception ex)
		{
			_0002_2000_2001._0003(_0003_2007_2009._0002(530473567), new object[1] { ex.Message });
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!this.m__0006)
		{
			this.m__0006 = true;
			Uri uri = new Uri(_0003_2007_2009._0002(530473591), UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal Delegate _0002(Type _0002, string _0003)
	{
		return Delegate.CreateDelegate(_0002, this, _0003);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	private void tya7t64ag58dfe673eavfr7z859j2z7y_200A_2007_200B_0002(int _0002, object _0003)
	{
		switch (_0002)
		{
		case 1:
			((Window)(l11ii11Il1iI1)_0003).StateChanged += this._0002;
			break;
		case 2:
			a = (Illi1lIi11i1)_0003;
			break;
		case 3:
			b = (l1I1il1I1lI1i)_0003;
			break;
		case 4:
			c = (iilIIiiiliIl)_0003;
			break;
		case 5:
			this._0008 = (lIi1iIlIIIII)_0003;
			break;
		case 6:
			d = (li1lll1i1IIl)_0003;
			break;
		case 7:
			e = (l1IllliilI1li)_0003;
			break;
		case 8:
			f = (ii1i1i1IIlll)_0003;
			break;
		case 9:
			g = (II11IliI1lI1)_0003;
			break;
		case 10:
			h = (IiIIIiIi11lI)_0003;
			break;
		case 11:
			i = (IlIiI1IlI1lI)_0003;
			break;
		default:
			this.m__0006 = true;
			break;
		}
	}

	[_000E_2009_2007(1)]
	private void _0002(CompositeDisposable _0002)
	{
		MainViewModel viewModel = ViewModel;
		ParameterExpression parameterExpression = Expression.Parameter(typeof(MainViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<MainViewModel, RenewAlertViewModel>> vmProperty = Expression.Lambda<Func<MainViewModel, RenewAlertViewModel>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11ii11Il1iI1), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel, vmProperty, Expression.Lambda<Func<l11ii11Il1iI1, RenewAlertViewModel>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/, typeof(ReactiveUserControl<RenewAlertViewModel>).TypeHandle)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		MainViewModel viewModel2 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(MainViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<MainViewModel, MenuViewModel>> vmProperty2 = Expression.Lambda<Func<MainViewModel, MenuViewModel>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11ii11Il1iI1), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel2, vmProperty2, Expression.Lambda<Func<l11ii11Il1iI1, MenuViewModel>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/, typeof(ReactiveUserControl<MenuViewModel>).TypeHandle)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		MainViewModel viewModel3 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(MainViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<MainViewModel, SettingsViewModel>> vmProperty3 = Expression.Lambda<Func<MainViewModel, SettingsViewModel>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11ii11Il1iI1), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel3, vmProperty3, Expression.Lambda<Func<l11ii11Il1iI1, SettingsViewModel>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/, typeof(ReactiveUserControl<SettingsViewModel>).TypeHandle)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		MainViewModel viewModel4 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(MainViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<MainViewModel, ManualRecordingControlsViewModel>> vmProperty4 = Expression.Lambda<Func<MainViewModel, ManualRecordingControlsViewModel>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11ii11Il1iI1), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel4, vmProperty4, Expression.Lambda<Func<l11ii11Il1iI1, ManualRecordingControlsViewModel>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/, typeof(ReactiveUserControl<ManualRecordingControlsViewModel>).TypeHandle)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		MainViewModel viewModel5 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(MainViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<MainViewModel, CurrentRecordingViewModel>> vmProperty5 = Expression.Lambda<Func<MainViewModel, CurrentRecordingViewModel>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11ii11Il1iI1), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel5, vmProperty5, Expression.Lambda<Func<l11ii11Il1iI1, CurrentRecordingViewModel>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/, typeof(ReactiveUserControl<CurrentRecordingViewModel>).TypeHandle)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		MainViewModel viewModel6 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(MainViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<MainViewModel, FolderAccessViewModel>> vmProperty6 = Expression.Lambda<Func<MainViewModel, FolderAccessViewModel>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11ii11Il1iI1), _0003_2007_2009._0002(530473065));
		this.Bind(viewModel6, vmProperty6, Expression.Lambda<Func<l11ii11Il1iI1, FolderAccessViewModel>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/, typeof(ReactiveUserControl<FolderAccessViewModel>).TypeHandle)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		MainViewModel viewModel7 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(MainViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<MainViewModel, FairUsageViewModel>> vmProperty7 = Expression.Lambda<Func<MainViewModel, FairUsageViewModel>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11ii11Il1iI1), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel7, vmProperty7, Expression.Lambda<Func<l11ii11Il1iI1, FairUsageViewModel>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/, typeof(ReactiveUserControl<FairUsageViewModel>).TypeHandle)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		MainViewModel viewModel8 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(MainViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<MainViewModel, bool>> vmProperty8 = Expression.Lambda<Func<MainViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11ii11Il1iI1), _0003_2007_2009._0002(530473065));
		this.OneWayBind(viewModel8, vmProperty8, Expression.Lambda<Func<l11ii11Il1iI1, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		MainViewModel viewModel9 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(MainViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<MainViewModel, bool>> vmProperty9 = Expression.Lambda<Func<MainViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11ii11Il1iI1), _0003_2007_2009._0002(530473065));
		this.OneWayBind(viewModel9, vmProperty9, Expression.Lambda<Func<l11ii11Il1iI1, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		MainViewModel viewModel10 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(MainViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<MainViewModel, bool>> vmProperty10 = Expression.Lambda<Func<MainViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11ii11Il1iI1), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel10, vmProperty10, Expression.Lambda<Func<l11ii11Il1iI1, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		MainViewModel viewModel11 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(MainViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<MainViewModel, bool>> vmProperty11 = Expression.Lambda<Func<MainViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11ii11Il1iI1), _0003_2007_2009._0002(530473065));
		this.OneWayBind(viewModel11, vmProperty11, Expression.Lambda<Func<l11ii11Il1iI1, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		MainViewModel viewModel12 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(MainViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<MainViewModel, bool>> vmProperty12 = Expression.Lambda<Func<MainViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11ii11Il1iI1), _0003_2007_2009._0002(530473065));
		this.OneWayBind(viewModel12, vmProperty12, Expression.Lambda<Func<l11ii11Il1iI1, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		MainViewModel viewModel13 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(MainViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<MainViewModel, string>> vmProperty13 = Expression.Lambda<Func<MainViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(l11ii11Il1iI1), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel13, vmProperty13, Expression.Lambda<Func<l11ii11Il1iI1, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
	}

	private void _0002(_000E_2005 _0002)
	{
		this._0002(_0002._0003());
	}

	private void _0002(Unit _0002)
	{
		if (this._0002())
		{
			_0008();
		}
	}
}
