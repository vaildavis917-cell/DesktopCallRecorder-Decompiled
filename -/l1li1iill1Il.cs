using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using MahApps.Metro.Controls;

namespace _002D;

public sealed class l1li1iill1Il : MetroWindow, IComponentConnector
{
	private string m__0002;

	internal PasswordBox _0003;

	private bool _0005;

	public l1li1iill1Il()
	{
		InitializeComponent();
		((Window)this).WindowStyle = (WindowStyle)3;
		((Window)this).ResizeMode = (ResizeMode)0;
		((Window)this).ShowInTaskbar = false;
		((Window)this).Topmost = true;
		((Window)this).Activate();
		((UIElement)this).Focus();
	}

	public string _0002()
	{
		return this.m__0002;
	}

	private void _0002(string _0002)
	{
		this.m__0002 = _0002;
	}

	private void _0002(object _0002, KeyEventArgs _0003)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)_0003.Key == 6)
		{
			this._0002(this._0003.Password);
			this._0002(this._0003.Password);
			((Window)this).DialogResult = true;
			((Window)this).Close();
		}
	}

	private void _0002(object _0002, RoutedEventArgs _0003)
	{
		this._0002(this._0003.Password);
		((Window)this).DialogResult = true;
		((Window)this).Close();
	}

	private void _0002(object _0002, EventArgs _0003)
	{
		if (((FrameworkElement)this).IsLoaded)
		{
			_ = ((UIElement)this).IsVisible;
		}
	}

	private void _0003(object _0002, RoutedEventArgs _0003)
	{
		((UIElement)this).Focus();
		((UIElement)this._0003).Focus();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_0005)
		{
			_0005 = true;
			Uri uri = new Uri(_0003_2007_2009._0002(530473778), UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	private void pdm2efngckrpyjrqhcmp9mqwxlspk72u_200A_2007_200B_0002(int _0002, object _0003)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		switch (_0002)
		{
		case 1:
			((Window)(l1li1iill1Il)_0003).Deactivated += this._0002;
			((FrameworkElement)(l1li1iill1Il)_0003).Loaded += new RoutedEventHandler(this._0003);
			break;
		case 2:
			this._0003 = (PasswordBox)_0003;
			((UIElement)this._0003).KeyDown += new KeyEventHandler(this._0002);
			break;
		case 3:
			((ButtonBase)(Button)_0003).Click += new RoutedEventHandler(this._0002);
			break;
		default:
			_0005 = true;
			break;
		}
	}
}
