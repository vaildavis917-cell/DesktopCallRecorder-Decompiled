using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Navigation;
using ReactiveUI;

namespace _002D;

public sealed class ii1i1i1IIlll : ReactiveUserControl<_000E_2006_2009>, IComponentConnector
{
	private bool m__0002;

	public ii1i1i1IIlll()
	{
		InitializeComponent();
	}

	private void _0002(object _0002, RequestNavigateEventArgs _0003)
	{
		Process.Start(new ProcessStartInfo(_0003.Uri.AbsoluteUri));
		((RoutedEventArgs)_0003).Handled = true;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!this.m__0002)
		{
			this.m__0002 = true;
			Uri uri = new Uri(_0003_2007_2009._0002(530476803), UriKind.Relative);
			Application.LoadComponent((object)this, uri);
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	private void nq5n8hpbsmwzcseb5vcpvbtlau5julb8_200A_2007_200B_0002(int _0002, object _0003)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		if (_0002 == 1)
		{
			((Hyperlink)_0003).RequestNavigate += new RequestNavigateEventHandler(this._0002);
		}
		else
		{
			this.m__0002 = true;
		}
	}
}
