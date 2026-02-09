using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using MahApps.Metro.Controls;
using ReactiveUI;

namespace _002D;

public sealed class I1iIil1Il1II : MetroWindow, IViewFor<_000F_2006_2009>, IComponentConnector, IViewFor, IActivatableView
{
	private bool m__0002;

	private bool _0003;

	public _000F_2006_2009 ViewModel
	{
		get
		{
			throw new NotImplementedException();
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	public I1iIil1Il1II()
	{
		InitializeComponent();
	}

	private object glgln79jp5gzgye68gp5tkfqqwtzv7qd_200A_2007_200B_0002()
	{
		throw new NotImplementedException();
	}

	object IViewFor.get_ViewModel()
	{
		//ILSpy generated this explicit interface implementation from .override directive in glgln79jp5gzgye68gp5tkfqqwtzv7qd  ​
		return this.glgln79jp5gzgye68gp5tkfqqwtzv7qd_200A_2007_200B_0002();
	}

	private void glgln79jp5gzgye68gp5tkfqqwtzv7qd_200A_2007_200B_0002(object _0002)
	{
		throw new NotImplementedException();
	}

	void IViewFor.set_ViewModel(object _0002)
	{
		//ILSpy generated this explicit interface implementation from .override directive in glgln79jp5gzgye68gp5tkfqqwtzv7qd  ​
		this.glgln79jp5gzgye68gp5tkfqqwtzv7qd_200A_2007_200B_0002(_0002);
	}

	private void _0002(object _0002, CancelEventArgs _0003)
	{
		this.m__0002 = true;
	}

	private void _0002(object _0002, RoutedEventArgs _0003)
	{
		if (!this.m__0002)
		{
			((Window)this).Close();
		}
	}

	private void _0002(object _0002, KeyboardFocusChangedEventArgs _0003)
	{
		IInputElement newFocus = _0003.NewFocus;
		if (!this._0002((DependencyObject)(object)((newFocus is DependencyObject) ? newFocus : null), (DependencyObject)(object)this) && !this.m__0002)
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

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_0003)
		{
			_0003 = true;
			Uri uri = new Uri(_0003_2007_2009._0002(530473156), UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	private void glgln79jp5gzgye68gp5tkfqqwtzv7qd_200A_2007_200B_0002(int _0002, object _0003)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		if (_0002 == 1)
		{
			((UIElement)(I1iIil1Il1II)_0003).LostFocus += new RoutedEventHandler(this._0002);
			((UIElement)(I1iIil1Il1II)_0003).LostKeyboardFocus += new KeyboardFocusChangedEventHandler(this._0002);
			((Window)(I1iIil1Il1II)_0003).Closing += this._0002;
		}
		else
		{
			this._0003 = true;
		}
	}
}
