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
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using MahApps.Metro.Controls;
using ReactiveUI;
using Splat;
using ZTRecorder.RxUiWpf.ViewModels;

namespace _002D;

public sealed class IllliIiiilli : MetroWindow, IViewFor<LicenseViewModel>, IComponentConnector, IViewFor, IActivatableView
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();

		public static Func<bool, bool> _0003;

		public static Func<bool, Visibility> _0005;

		public static Func<bool, Visibility> _0008;

		public static Func<bool, Visibility> _0006;

		public static Func<bool, Visibility> _000E;

		public static Func<bool, double> _000F;

		public static Func<bool, Brush> _0002_2000;

		public static Func<bool, Brush> _0003_2000;

		public static Func<bool, Brush> _0005_2000;

		public static Func<bool, Thickness> _0008_2000;

		public static Func<bool, Cursor> _0006_2000;

		public static Func<bool, Visibility> _000E_2000;

		public static Func<bool, Visibility> _000F_2000;

		public static Func<bool, Visibility> _0002_2001;

		public static Func<bool, Visibility> _0003_2001;

		public static Func<bool, Visibility> _0005_2001;

		internal bool _0002(bool _0002)
		{
			return _0002;
		}

		internal Visibility _0002(bool _0002)
		{
			if (_0002)
			{
				return (Visibility)2;
			}
			return (Visibility)0;
		}

		internal Visibility _0003(bool _0002)
		{
			if (_0002)
			{
				return (Visibility)0;
			}
			return (Visibility)2;
		}

		internal Visibility _0005(bool _0002)
		{
			if (!_0002)
			{
				return (Visibility)0;
			}
			return (Visibility)2;
		}

		internal Visibility _0008(bool _0002)
		{
			if (_0002)
			{
				return (Visibility)0;
			}
			return (Visibility)2;
		}

		internal double _0002(bool _0002)
		{
			if (!_0002)
			{
				return 1.0;
			}
			return 0.8;
		}

		internal Brush _0002(bool _0002)
		{
			if (!_0002)
			{
				return (Brush)(object)Brushes.White;
			}
			return (Brush)(object)Brushes.LightGray;
		}

		internal Brush _0003(bool _0002)
		{
			if (!_0002)
			{
				return (Brush)(object)Brushes.Black;
			}
			return (Brush)(object)Brushes.DarkGray;
		}

		internal Brush _0005(bool _0002)
		{
			if (!_0002)
			{
				return (Brush)(object)Brushes.Black;
			}
			return (Brush)(object)Brushes.Gray;
		}

		internal Thickness _0002(bool _0002)
		{
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			if (!_0002)
			{
				return new Thickness(2.0);
			}
			return new Thickness(1.0);
		}

		internal Cursor _0002(bool _0002)
		{
			if (!_0002)
			{
				return Cursors.IBeam;
			}
			return Cursors.Arrow;
		}

		internal Visibility _0006(bool _0002)
		{
			if (_0002)
			{
				return (Visibility)0;
			}
			return (Visibility)2;
		}

		internal Visibility _000E(bool _0002)
		{
			if (_0002)
			{
				return (Visibility)0;
			}
			return (Visibility)2;
		}

		internal Visibility _000F(bool _0002)
		{
			if (_0002)
			{
				return (Visibility)2;
			}
			return (Visibility)0;
		}

		internal Visibility _0002_2000(bool _0002)
		{
			if (_0002)
			{
				return (Visibility)0;
			}
			return (Visibility)2;
		}

		internal Visibility _0003_2000(bool _0002)
		{
			if (_0002)
			{
				return (Visibility)0;
			}
			return (Visibility)2;
		}
	}

	public static readonly DependencyProperty _0002 = DependencyProperty.Register(_0003_2007_2009._0002(530473090), typeof(LicenseViewModel), typeof(IllliIiiilli), new PropertyMetadata((PropertyChangedCallback)null));

	private bool _0003;

	internal l1I1il1I1lI1i a;

	internal TextBlock b;

	internal TextBlock c;

	internal TextBox d;

	internal Button e;

	internal Button f;

	internal TextBlock g;

	internal Run h;

	internal TextBlock i;

	internal Run j;

	internal TextBox k;

	internal StackPanel l;

	internal Run m;

	internal StackPanel n;

	internal Button o;

	internal TextBox p;

	internal Run q;

	internal TextBox r;

	private bool _0005;

	public LicenseViewModel ViewModel
	{
		get
		{
			return (LicenseViewModel)((DependencyObject)this).GetValue(IllliIiiilli._0002);
		}
		set
		{
			((DependencyObject)this).SetValue(IllliIiiilli._0002, (object)value);
		}
	}

	public IllliIiiilli(LicenseViewModel _0002)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected O, but got Unknown
		ViewModel = _0002;
		ViewModel.RenewAlertViewModelProp = Locator.Current.GetService<RenewAlertViewModel>();
		_0002.Reset();
		((FrameworkElement)this).SizeChanged += new SizeChangedEventHandler(this._0002);
		this.WhenActivated(this._0002);
		InitializeComponent();
	}

	private void _0002(object _0002, SizeChangedEventArgs _0003)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Rect workArea = SystemParameters.WorkArea;
		((Window)this).Top = (((Rect)(ref workArea)).Height - ((FrameworkElement)this).Height) / 2.0;
	}

	private object _8cfasbabpr4dbf535hnma65yt3k3fj3p_200A_2007_200B_0002()
	{
		return ViewModel;
	}

	object IViewFor.get_ViewModel()
	{
		//ILSpy generated this explicit interface implementation from .override directive in 8cfasbabpr4dbf535hnma65yt3k3fj3p  ​
		return this._8cfasbabpr4dbf535hnma65yt3k3fj3p_200A_2007_200B_0002();
	}

	private void _8cfasbabpr4dbf535hnma65yt3k3fj3p_200A_2007_200B_0002(object _0002)
	{
		ViewModel = (LicenseViewModel)_0002;
	}

	void IViewFor.set_ViewModel(object _0002)
	{
		//ILSpy generated this explicit interface implementation from .override directive in 8cfasbabpr4dbf535hnma65yt3k3fj3p  ​
		this._8cfasbabpr4dbf535hnma65yt3k3fj3p_200A_2007_200B_0002(_0002);
	}

	private void _0002(object _0002, CancelEventArgs _0003)
	{
		this._0003 = true;
	}

	private void _0002(object _0002, RoutedEventArgs _0003)
	{
		if (!this._0003)
		{
			((Window)this).Close();
		}
	}

	private void _0002(object _0002, KeyboardFocusChangedEventArgs _0003)
	{
		IInputElement newFocus = _0003.NewFocus;
		if (!this._0002((DependencyObject)(object)((newFocus is DependencyObject) ? newFocus : null), (DependencyObject)(object)this) && !this._0003)
		{
			((Window)this).Close();
		}
	}

	private bool _0002(DependencyObject _0002, DependencyObject _0003)
	{
		if (_0002 == null || _0003 == null)
		{
			return false;
		}
		if (_0002 == _0003)
		{
			return true;
		}
		return this._0002(VisualTreeHelper.GetParent(_0002), _0003);
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_0005)
		{
			_0005 = true;
			Uri uri = new Uri(_0003_2007_2009._0002(530473323), UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	internal Delegate _0002(Type _0002, string _0003)
	{
		return Delegate.CreateDelegate(_0002, this, _0003);
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	private void _8cfasbabpr4dbf535hnma65yt3k3fj3p_200A_2007_200B_0002(int _0002, object _0003)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected O, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected O, but got Unknown
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected O, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected O, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected O, but got Unknown
		switch (_0002)
		{
		case 1:
			((Window)(IllliIiiilli)_0003).Closing += this._0002;
			break;
		case 2:
			a = (l1I1il1I1lI1i)_0003;
			break;
		case 3:
			b = (TextBlock)_0003;
			break;
		case 4:
			c = (TextBlock)_0003;
			break;
		case 5:
			d = (TextBox)_0003;
			break;
		case 6:
			e = (Button)_0003;
			break;
		case 7:
			f = (Button)_0003;
			break;
		case 8:
			g = (TextBlock)_0003;
			break;
		case 9:
			h = (Run)_0003;
			break;
		case 10:
			i = (TextBlock)_0003;
			break;
		case 11:
			j = (Run)_0003;
			break;
		case 12:
			k = (TextBox)_0003;
			break;
		case 13:
			l = (StackPanel)_0003;
			break;
		case 14:
			m = (Run)_0003;
			break;
		case 15:
			n = (StackPanel)_0003;
			break;
		case 16:
			o = (Button)_0003;
			break;
		case 17:
			p = (TextBox)_0003;
			break;
		case 18:
			q = (Run)_0003;
			break;
		case 19:
			r = (TextBox)_0003;
			break;
		default:
			_0005 = true;
			break;
		}
	}

	[_000E_2009_2007(1)]
	private void _0002(CompositeDisposable _0002)
	{
		LicenseViewModel viewModel = ViewModel;
		ParameterExpression parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, string>> vmProperty = Expression.Lambda<Func<LicenseViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel, vmProperty, Expression.Lambda<Func<IllliIiiilli, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		LicenseViewModel viewModel2 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, RenewAlertViewModel>> vmProperty2 = Expression.Lambda<Func<LicenseViewModel, RenewAlertViewModel>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel2, vmProperty2, Expression.Lambda<Func<IllliIiiilli, RenewAlertViewModel>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/, typeof(ReactiveUserControl<RenewAlertViewModel>).TypeHandle)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		LicenseViewModel viewModel3 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, bool>> vmProperty3 = Expression.Lambda<Func<LicenseViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel3, vmProperty3, Expression.Lambda<Func<IllliIiiilli, bool>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), IllliIiiilli._0002._0002._0002).DisposeWith(_0002);
		LicenseViewModel viewModel4 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, bool>> vmProperty4 = Expression.Lambda<Func<LicenseViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel4, vmProperty4, Expression.Lambda<Func<IllliIiiilli, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), IllliIiiilli._0002._0002._0002).DisposeWith(_0002);
		LicenseViewModel viewModel5 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, bool>> vmProperty5 = Expression.Lambda<Func<LicenseViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel5, vmProperty5, Expression.Lambda<Func<IllliIiiilli, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), IllliIiiilli._0002._0002._0003).DisposeWith(_0002);
		LicenseViewModel viewModel6 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, bool>> vmProperty6 = Expression.Lambda<Func<LicenseViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel6, vmProperty6, Expression.Lambda<Func<IllliIiiilli, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), IllliIiiilli._0002._0002._0005).DisposeWith(_0002);
		LicenseViewModel viewModel7 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, bool>> vmProperty7 = Expression.Lambda<Func<LicenseViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel7, vmProperty7, Expression.Lambda<Func<IllliIiiilli, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), IllliIiiilli._0002._0002._0008).DisposeWith(_0002);
		LicenseViewModel viewModel8 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, bool>> vmProperty8 = Expression.Lambda<Func<LicenseViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel8, vmProperty8, Expression.Lambda<Func<IllliIiiilli, double>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), IllliIiiilli._0002._0002._0002).DisposeWith(_0002);
		LicenseViewModel viewModel9 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, bool>> vmProperty9 = Expression.Lambda<Func<LicenseViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel9, vmProperty9, Expression.Lambda<Func<IllliIiiilli, Brush>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), IllliIiiilli._0002._0002._0002).DisposeWith(_0002);
		LicenseViewModel viewModel10 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, bool>> vmProperty10 = Expression.Lambda<Func<LicenseViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel10, vmProperty10, Expression.Lambda<Func<IllliIiiilli, Brush>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), IllliIiiilli._0002._0002._0003).DisposeWith(_0002);
		LicenseViewModel viewModel11 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, bool>> vmProperty11 = Expression.Lambda<Func<LicenseViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel11, vmProperty11, Expression.Lambda<Func<IllliIiiilli, Brush>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), IllliIiiilli._0002._0002._0005).DisposeWith(_0002);
		LicenseViewModel viewModel12 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, bool>> vmProperty12 = Expression.Lambda<Func<LicenseViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel12, vmProperty12, Expression.Lambda<Func<IllliIiiilli, Thickness>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), IllliIiiilli._0002._0002._0002).DisposeWith(_0002);
		LicenseViewModel viewModel13 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, bool>> vmProperty13 = Expression.Lambda<Func<LicenseViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel13, vmProperty13, Expression.Lambda<Func<IllliIiiilli, Cursor>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), IllliIiiilli._0002._0002._0002).DisposeWith(_0002);
		LicenseViewModel viewModel14 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, string>> vmProperty14 = Expression.Lambda<Func<LicenseViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel14, vmProperty14, Expression.Lambda<Func<IllliIiiilli, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		LicenseViewModel viewModel15 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, string>> vmProperty15 = Expression.Lambda<Func<LicenseViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel15, vmProperty15, Expression.Lambda<Func<IllliIiiilli, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		LicenseViewModel viewModel16 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, bool>> vmProperty16 = Expression.Lambda<Func<LicenseViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel16, vmProperty16, Expression.Lambda<Func<IllliIiiilli, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		LicenseViewModel viewModel17 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, ReactiveCommand<Unit, Unit>>> propertyName = Expression.Lambda<Func<LicenseViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.BindCommand(viewModel17, propertyName, Expression.Lambda<Func<IllliIiiilli, Run>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), _0003_2007_2009._0002(530473347)).DisposeWith(_0002);
		LicenseViewModel viewModel18 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, bool>> vmProperty17 = Expression.Lambda<Func<LicenseViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel18, vmProperty17, Expression.Lambda<Func<IllliIiiilli, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), IllliIiiilli._0002._0002._0006).DisposeWith(_0002);
		LicenseViewModel viewModel19 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, bool>> vmProperty18 = Expression.Lambda<Func<LicenseViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel19, vmProperty18, Expression.Lambda<Func<IllliIiiilli, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), IllliIiiilli._0002._0002._000E).DisposeWith(_0002);
		LicenseViewModel viewModel20 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, ReactiveCommand<Unit, Unit>>> propertyName2 = Expression.Lambda<Func<LicenseViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.BindCommand(viewModel20, propertyName2, Expression.Lambda<Func<IllliIiiilli, Button>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), _0003_2007_2009._0002(530473347)).DisposeWith(_0002);
		LicenseViewModel viewModel21 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, ReactiveCommand<Unit, Unit>>> propertyName3 = Expression.Lambda<Func<LicenseViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.BindCommand(viewModel21, propertyName3, Expression.Lambda<Func<IllliIiiilli, Button>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), _0003_2007_2009._0002(530473347)).DisposeWith(_0002);
		LicenseViewModel viewModel22 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, bool>> vmProperty19 = Expression.Lambda<Func<LicenseViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel22, vmProperty19, Expression.Lambda<Func<IllliIiiilli, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), IllliIiiilli._0002._0002._000F).DisposeWith(_0002);
		LicenseViewModel viewModel23 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, bool>> vmProperty20 = Expression.Lambda<Func<LicenseViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel23, vmProperty20, Expression.Lambda<Func<IllliIiiilli, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), IllliIiiilli._0002._0002._0002_2000).DisposeWith(_0002);
		LicenseViewModel viewModel24 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, bool>> vmProperty21 = Expression.Lambda<Func<LicenseViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel24, vmProperty21, Expression.Lambda<Func<IllliIiiilli, Visibility>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), IllliIiiilli._0002._0002._0003_2000).DisposeWith(_0002);
		LicenseViewModel viewModel25 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, ReactiveCommand<Unit, Unit>>> propertyName4 = Expression.Lambda<Func<LicenseViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.BindCommand(viewModel25, propertyName4, Expression.Lambda<Func<IllliIiiilli, Run>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), _0003_2007_2009._0002(530473347)).DisposeWith(_0002);
		LicenseViewModel viewModel26 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, ReactiveCommand<Unit, Unit>>> propertyName5 = Expression.Lambda<Func<LicenseViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.BindCommand(viewModel26, propertyName5, Expression.Lambda<Func<IllliIiiilli, Run>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression }), _0003_2007_2009._0002(530473347)).DisposeWith(_0002);
		LicenseViewModel viewModel27 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, string>> vmProperty22 = Expression.Lambda<Func<LicenseViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel27, vmProperty22, Expression.Lambda<Func<IllliIiiilli, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		LicenseViewModel viewModel28 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, string>> vmProperty23 = Expression.Lambda<Func<LicenseViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel28, vmProperty23, Expression.Lambda<Func<IllliIiiilli, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		LicenseViewModel viewModel29 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(LicenseViewModel), _0003_2007_2009._0002(530473042));
		Expression<Func<LicenseViewModel, ReactiveCommand<Unit, Unit>>> propertyName6 = Expression.Lambda<Func<LicenseViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(IllliIiiilli), _0003_2007_2009._0002(530473358));
		this.BindCommand(viewModel29, propertyName6, Expression.Lambda<Func<IllliIiiilli, Button>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
	}
}
