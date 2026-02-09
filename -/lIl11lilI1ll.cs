using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using MahApps.Metro.Controls;
using MahApps.Metro.Controls.Dialogs;
using Ookii.Dialogs.Wpf;
using ReactiveUI;
using ZTRecorder.RxUiWpf.ViewModels;

namespace _002D;

public sealed class lIl11lilI1ll : MetroWindow, IViewFor<SettingsEditViewModel>, IComponentConnector, IViewFor, IActivatableView
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();
	}

	private sealed class _0003
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _0002 : IAsyncStateMachine
		{
			public int _0002;

			public AsyncVoidMethodBuilder _0003;

			public lIl11lilI1ll._0003 _0005;

			private TaskAwaiter _0008;

			private void MoveNext()
			{
				int num = _0002;
				lIl11lilI1ll._0003 obj = _0005;
				try
				{
					TaskAwaiter awaiter;
					if (num != 0)
					{
						obj._0002.ViewModel.StealthMode = false;
						obj._0003.IsOn = false;
						awaiter = obj._0008.HideMetroDialogAsync(obj._0006).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_0002 = 0);
							_0008 = awaiter;
							_0003.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _0008;
						_0008 = default(TaskAwaiter);
						num = (_0002 = -1);
					}
					awaiter.GetResult();
					obj._0005?.Dispose();
				}
				catch (Exception exception)
				{
					_0002 = -2;
					_0003.SetException(exception);
					return;
				}
				_0002 = -2;
				_0003.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine _0002)
			{
				_0003.SetStateMachine(_0002);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _0002)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(_0002);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		private struct _0003 : IAsyncStateMachine
		{
			public int _0002;

			public AsyncVoidMethodBuilder _0003;

			public lIl11lilI1ll._0003 _0005;

			private TaskAwaiter _0008;

			private void MoveNext()
			{
				int num = _0002;
				lIl11lilI1ll._0003 obj = _0005;
				try
				{
					TaskAwaiter awaiter;
					if (num == 0)
					{
						awaiter = _0008;
						_0008 = default(TaskAwaiter);
						num = (_0002 = -1);
						goto IL_00d2;
					}
					if (string.IsNullOrEmpty(obj._000E._0002()) || obj._000E._0002())
					{
						obj._0002.ViewModel.StealthMode = true;
						obj._0003.IsOn = true;
						obj._0002.ViewModel.SetStealthModePassword(obj._000E._0002());
						awaiter = obj._0008.HideMetroDialogAsync(obj._0006).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_0002 = 0);
							_0008 = awaiter;
							_0003.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00d2;
					}
					goto end_IL_000e;
					IL_00d2:
					awaiter.GetResult();
					obj._0005.Dispose();
					end_IL_000e:;
				}
				catch (Exception exception)
				{
					_0002 = -2;
					_0003.SetException(exception);
					return;
				}
				_0002 = -2;
				_0003.SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine _0002)
			{
				_0003.SetStateMachine(_0002);
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _0002)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(_0002);
			}
		}

		public lIl11lilI1ll _0002;

		public ToggleSwitch _0003;

		public IDisposable _0005;

		public MetroWindow _0008;

		public l1lIiIillIii1 _0006;

		public _000F_2005_2009 _000E;

		internal async void _0002(object _0002, RoutedEventArgs _0003)
		{
			this._0002.ViewModel.StealthMode = false;
			this._0003.IsOn = false;
			await _0008.HideMetroDialogAsync(_0006);
			_0005?.Dispose();
		}

		internal async void _0002(Unit _0002)
		{
			if (string.IsNullOrEmpty(_000E._0002()) || _000E._0002())
			{
				this._0002.ViewModel.StealthMode = true;
				this._0003.IsOn = true;
				this._0002.ViewModel.SetStealthModePassword(_000E._0002());
				await _0008.HideMetroDialogAsync(_0006);
				_0005.Dispose();
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	private struct _0005 : IAsyncStateMachine
	{
		public int _0002;

		public AsyncVoidMethodBuilder _0003;

		public lIl11lilI1ll _0005;

		public object _0008;

		private _0003 _0006;

		private TaskAwaiter _000E;

		private void MoveNext()
		{
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Expected O, but got Unknown
			int num = _0002;
			lIl11lilI1ll lIl11lilI1ll2 = _0005;
			try
			{
				if (num == 0)
				{
					goto IL_0077;
				}
				_0006 = new _0003();
				_0006._0002 = _0005;
				_0006._0003 = (ToggleSwitch)_0008;
				_0006._0005 = null;
				if (_0006._0003.IsOn)
				{
					if (!lIl11lilI1ll2.ViewModel.StealthMode)
					{
						goto IL_0077;
					}
				}
				else
				{
					lIl11lilI1ll2.ViewModel.StealthMode = false;
					lIl11lilI1ll2.ViewModel.SetStealthModePassword(string.Empty);
				}
				goto end_IL_000e;
				IL_0077:
				try
				{
					TaskAwaiter awaiter;
					if (num != 0)
					{
						new MetroDialogSettings
						{
							AffirmativeButtonText = _0003_2007_2009._0002(530474462),
							AnimateShow = true,
							AnimateHide = true
						};
						_0006._0008 = lIl11lilI1ll2;
						_0006._000E = new _000F_2005_2009();
						_0006._0006 = new l1lIiIillIii1(ref _0006._000E);
						((ButtonBase)_0006._0006._0006).Click += new RoutedEventHandler(_0006._0002);
						_0006._0005 = lIl11lilI1ll2.m__0005.Subscribe(_0006._0002);
						awaiter = _0006._0008.ShowMetroDialogAsync(_0006._0006).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_0002 = 0);
							_000E = awaiter;
							_0003.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _000E;
						_000E = default(TaskAwaiter);
						num = (_0002 = -1);
					}
					awaiter.GetResult();
				}
				catch
				{
					lIl11lilI1ll2.ViewModel.StealthMode = false;
					_0006._0003.IsOn = false;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_0002 = -2;
				_0006 = null;
				_0003.SetException(exception);
				return;
			}
			_0002 = -2;
			_0006 = null;
			_0003.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine _0002)
		{
			_0003.SetStateMachine(_0002);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _0002)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(_0002);
		}
	}

	private bool m__0002;

	public static readonly DependencyProperty _0003 = DependencyProperty.Register(_0003_2007_2009._0002(530473090), typeof(SettingsEditViewModel), typeof(lIl11lilI1ll), new PropertyMetadata((PropertyChangedCallback)null));

	private _0008_2004_2009 m__0005;

	private bool _0008;

	internal TextBox a;

	internal ToggleSwitch b;

	internal ToggleSwitch c;

	internal ToggleSwitch d;

	internal ToggleSwitch e;

	internal ToggleSwitch f;

	internal ToggleSwitch g;

	internal Run h;

	internal ComboBox i;

	internal ComboBox j;

	internal ComboBox k;

	internal ToggleSwitch l;

	internal ToggleSwitch m;

	internal ToggleSwitch n;

	internal ToggleSwitch o;

	internal ToggleSwitch p;

	private bool _0006;

	public SettingsEditViewModel ViewModel
	{
		get
		{
			return (SettingsEditViewModel)((DependencyObject)this).GetValue(lIl11lilI1ll._0003);
		}
		set
		{
			((DependencyObject)this).SetValue(lIl11lilI1ll._0003, (object)value);
		}
	}

	public lIl11lilI1ll(SettingsEditViewModel _0002, _0008_2004_2009 _0003)
	{
		ViewModel = _0002;
		this.m__0005 = _0003;
		InitializeComponent();
		this.WhenActivated(this._0002);
		((Window)this).Closing += this._0002;
	}

	public void _0002(object _0002, MouseButtonEventArgs _0003)
	{
		this.m__0002 = true;
		string text = this._0002(ViewModel.RecordingsPath);
		if (!string.IsNullOrEmpty(text))
		{
			ViewModel.RecordingsPath = text;
		}
		this.m__0002 = false;
	}

	private string _0002(string _0002)
	{
		VistaFolderBrowserDialog vistaFolderBrowserDialog = new VistaFolderBrowserDialog();
		vistaFolderBrowserDialog.Description = _0003_2007_2009._0002(530474449);
		vistaFolderBrowserDialog.SelectedPath = _0002;
		vistaFolderBrowserDialog.UseDescriptionForTitle = true;
		if (vistaFolderBrowserDialog.ShowDialog().Value)
		{
			return vistaFolderBrowserDialog.SelectedPath;
		}
		return string.Empty;
	}

	private object pbrnu52e6mb7rgdhvzr4rmm4bb35cefn_200A_2007_200B_0002()
	{
		return ViewModel;
	}

	object IViewFor.get_ViewModel()
	{
		//ILSpy generated this explicit interface implementation from .override directive in pbrnu52e6mb7rgdhvzr4rmm4bb35cefn  ​
		return this.pbrnu52e6mb7rgdhvzr4rmm4bb35cefn_200A_2007_200B_0002();
	}

	private void pbrnu52e6mb7rgdhvzr4rmm4bb35cefn_200A_2007_200B_0002(object _0002)
	{
		ViewModel = (SettingsEditViewModel)_0002;
	}

	void IViewFor.set_ViewModel(object _0002)
	{
		//ILSpy generated this explicit interface implementation from .override directive in pbrnu52e6mb7rgdhvzr4rmm4bb35cefn  ​
		this.pbrnu52e6mb7rgdhvzr4rmm4bb35cefn_200A_2007_200B_0002(_0002);
	}

	private void _0002(object _0002, RoutedEventArgs _0003)
	{
		if (((FrameworkElement)this).IsLoaded && !_0008)
		{
			_0008 = true;
			if (this != null)
			{
				((Window)this).Close();
			}
		}
	}

	private void _0002(object _0002, EventArgs _0003)
	{
		if (!this.m__0002 && !_0008)
		{
			_0008 = true;
			if (((FrameworkElement)this).IsLoaded && this != null)
			{
				((Window)this).Close();
			}
		}
	}

	private async void _0003(object _0002, RoutedEventArgs _0003)
	{
		_0003 obj = new _0003
		{
			_0002 = this,
			_0003 = (ToggleSwitch)_0002,
			_0005 = null
		};
		if (obj._0003.IsOn)
		{
			if (!ViewModel.StealthMode)
			{
				try
				{
					new MetroDialogSettings
					{
						AffirmativeButtonText = _0003_2007_2009._0002(530474462),
						AnimateShow = true,
						AnimateHide = true
					};
					obj._0008 = this;
					obj._000E = new _000F_2005_2009();
					obj._0006 = new l1lIiIillIii1(ref obj._000E);
					((ButtonBase)obj._0006._0006).Click += new RoutedEventHandler(obj._0002);
					obj._0005 = this.m__0005.Subscribe(obj._0002);
					await obj._0008.ShowMetroDialogAsync(obj._0006);
				}
				catch
				{
					ViewModel.StealthMode = false;
					obj._0003.IsOn = false;
				}
			}
		}
		else
		{
			ViewModel.StealthMode = false;
			ViewModel.SetStealthModePassword(string.Empty);
		}
	}

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		if (!_0006)
		{
			_0006 = true;
			Uri uri = new Uri(_0003_2007_2009._0002(530474483), UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	private void pbrnu52e6mb7rgdhvzr4rmm4bb35cefn_200A_2007_200B_0002(int _0002, object _0003)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected O, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected O, but got Unknown
		switch (_0002)
		{
		case 1:
			((Window)(lIl11lilI1ll)_0003).Deactivated += this._0002;
			break;
		case 2:
			((ButtonBase)(Button)_0003).Click += new RoutedEventHandler(this._0002);
			break;
		case 3:
			a = (TextBox)_0003;
			((UIElement)a).PreviewMouseDown += new MouseButtonEventHandler(this._0002);
			break;
		case 4:
			b = (ToggleSwitch)_0003;
			break;
		case 5:
			c = (ToggleSwitch)_0003;
			break;
		case 6:
			d = (ToggleSwitch)_0003;
			break;
		case 7:
			e = (ToggleSwitch)_0003;
			break;
		case 8:
			f = (ToggleSwitch)_0003;
			break;
		case 9:
			g = (ToggleSwitch)_0003;
			g.Toggled += new RoutedEventHandler(this._0003);
			break;
		case 10:
			h = (Run)_0003;
			break;
		case 11:
			i = (ComboBox)_0003;
			break;
		case 12:
			j = (ComboBox)_0003;
			break;
		case 13:
			k = (ComboBox)_0003;
			break;
		case 14:
			l = (ToggleSwitch)_0003;
			break;
		case 15:
			m = (ToggleSwitch)_0003;
			break;
		case 16:
			n = (ToggleSwitch)_0003;
			break;
		case 17:
			o = (ToggleSwitch)_0003;
			break;
		case 18:
			p = (ToggleSwitch)_0003;
			break;
		default:
			_0006 = true;
			break;
		}
	}

	[_000E_2009_2007(1)]
	private void _0002(CompositeDisposable _0002)
	{
		SettingsEditViewModel viewModel = ViewModel;
		ParameterExpression parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsEditViewModel, string>> vmProperty = Expression.Lambda<Func<SettingsEditViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(lIl11lilI1ll), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel, vmProperty, Expression.Lambda<Func<lIl11lilI1ll, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsEditViewModel viewModel2 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsEditViewModel, bool>> vmProperty2 = Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(lIl11lilI1ll), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel2, vmProperty2, Expression.Lambda<Func<lIl11lilI1ll, bool>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsEditViewModel viewModel3 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsEditViewModel, bool>> vmProperty3 = Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(lIl11lilI1ll), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel3, vmProperty3, Expression.Lambda<Func<lIl11lilI1ll, bool>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsEditViewModel viewModel4 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsEditViewModel, bool>> vmProperty4 = Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(lIl11lilI1ll), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel4, vmProperty4, Expression.Lambda<Func<lIl11lilI1ll, bool>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsEditViewModel viewModel5 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsEditViewModel, bool>> vmProperty5 = Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(lIl11lilI1ll), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel5, vmProperty5, Expression.Lambda<Func<lIl11lilI1ll, bool>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsEditViewModel viewModel6 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsEditViewModel, bool>> vmProperty6 = Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(lIl11lilI1ll), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel6, vmProperty6, Expression.Lambda<Func<lIl11lilI1ll, bool>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsEditViewModel viewModel7 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsEditViewModel, int>> vmProperty7 = Expression.Lambda<Func<SettingsEditViewModel, int>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(lIl11lilI1ll), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel7, vmProperty7, Expression.Lambda<Func<lIl11lilI1ll, object>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsEditViewModel viewModel8 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsEditViewModel, int>> vmProperty8 = Expression.Lambda<Func<SettingsEditViewModel, int>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(lIl11lilI1ll), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel8, vmProperty8, Expression.Lambda<Func<lIl11lilI1ll, object>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsEditViewModel viewModel9 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsEditViewModel, bool>> vmProperty9 = Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(lIl11lilI1ll), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel9, vmProperty9, Expression.Lambda<Func<lIl11lilI1ll, bool>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsEditViewModel viewModel10 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsEditViewModel, bool>> vmProperty10 = Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(lIl11lilI1ll), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel10, vmProperty10, Expression.Lambda<Func<lIl11lilI1ll, bool>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsEditViewModel viewModel11 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsEditViewModel, string>> vmProperty11 = Expression.Lambda<Func<SettingsEditViewModel, string>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(lIl11lilI1ll), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel11, vmProperty11, Expression.Lambda<Func<lIl11lilI1ll, string>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsEditViewModel viewModel12 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsEditViewModel, bool>> vmProperty12 = Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(lIl11lilI1ll), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel12, vmProperty12, Expression.Lambda<Func<lIl11lilI1ll, bool>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsEditViewModel viewModel13 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsEditViewModel, bool>> vmProperty13 = Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(lIl11lilI1ll), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel13, vmProperty13, Expression.Lambda<Func<lIl11lilI1ll, bool>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsEditViewModel viewModel14 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsEditViewModel, bool>> vmProperty14 = Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(lIl11lilI1ll), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel14, vmProperty14, Expression.Lambda<Func<lIl11lilI1ll, bool>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsEditViewModel viewModel15 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsEditViewModel, ReactiveCommand<Unit, Unit>>> propertyName = Expression.Lambda<Func<SettingsEditViewModel, ReactiveCommand<Unit, Unit>>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(lIl11lilI1ll), _0003_2007_2009._0002(530473358));
		this.BindCommand(viewModel15, propertyName, Expression.Lambda<Func<lIl11lilI1ll, Run>>(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsEditViewModel viewModel16 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsEditViewModel, bool>> vmProperty15 = Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(lIl11lilI1ll), _0003_2007_2009._0002(530473358));
		this.OneWayBind(viewModel16, vmProperty15, Expression.Lambda<Func<lIl11lilI1ll, bool>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
		SettingsEditViewModel viewModel17 = ViewModel;
		parameterExpression = Expression.Parameter(typeof(SettingsEditViewModel), _0003_2007_2009._0002(530473470));
		Expression<Func<SettingsEditViewModel, bool>> vmProperty16 = Expression.Lambda<Func<SettingsEditViewModel, bool>>(Expression.Property(parameterExpression, (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression });
		parameterExpression = Expression.Parameter(typeof(lIl11lilI1ll), _0003_2007_2009._0002(530473358));
		this.Bind(viewModel17, vmProperty16, Expression.Lambda<Func<lIl11lilI1ll, bool>>(Expression.Property(Expression.Field(parameterExpression, FieldInfo.GetFieldFromHandle((RuntimeFieldHandle)/*OpCode not supported: LdMemberToken*/)), (MethodInfo)MethodBase.GetMethodFromHandle((RuntimeMethodHandle)/*OpCode not supported: LdMemberToken*/)), new ParameterExpression[1] { parameterExpression })).DisposeWith(_0002);
	}

	private void _0002(object _0002, CancelEventArgs _0003)
	{
		if (!this.m__0002)
		{
			_0008 = true;
		}
	}
}
