using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using MahApps.Metro.Controls.Dialogs;

namespace _002D;

public sealed class l1lIiIillIii1 : CustomDialog, IComponentConnector
{
	private _000F_2005_2009 m__0002;

	internal PasswordBox _0003;

	internal PasswordBox _0005;

	internal TextBlock _0008;

	internal Button _0006;

	private bool _000E;

	public l1lIiIillIii1(ref _000F_2005_2009 _0002)
	{
		InitializeComponent();
		this.m__0002 = _0002;
	}

	private void _0002(object _0002, RoutedEventArgs _0003)
	{
		this.m__0002._0002(this._0003.Password);
		if (this._0003.Password == _0005.Password)
		{
			this.m__0002._0002(_0002: true);
			((UIElement)_0008).Visibility = (Visibility)2;
		}
		else
		{
			((UIElement)_0008).Visibility = (Visibility)0;
			this.m__0002._0002(_0002: false);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_000E)
		{
			_000E = true;
			Uri uri = new Uri(_0003_2007_2009._0002(530474355), UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	private void _2xlquccndsbfcvldpkqp6vx223xggsbh_200A_2007_200B_0002(int _0002, object _0003)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		switch (_0002)
		{
		case 1:
			this._0003 = (PasswordBox)_0003;
			this._0003.PasswordChanged += new RoutedEventHandler(this._0002);
			break;
		case 2:
			_0005 = (PasswordBox)_0003;
			_0005.PasswordChanged += new RoutedEventHandler(this._0002);
			break;
		case 3:
			_0008 = (TextBlock)_0003;
			break;
		case 4:
			_0006 = (Button)_0003;
			break;
		default:
			_000E = true;
			break;
		}
	}
}
