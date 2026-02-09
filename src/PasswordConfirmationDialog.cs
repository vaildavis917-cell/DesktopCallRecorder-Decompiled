'''
using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using MahApps.Metro.Controls.Dialogs;

namespace CallRecorder.Views.Dialogs;

public sealed class PasswordConfirmationDialog : CustomDialog, IComponentConnector
{
    private PasswordContext _passwordContext;

    internal PasswordBox passwordBox1;

    internal PasswordBox passwordBox2;

    internal TextBlock passwordMismatchError;

    internal Button confirmButton;

    private bool _isInitialized;

    public PasswordConfirmationDialog(ref PasswordContext passwordContext)
    {
        InitializeComponent();
        this._passwordContext = passwordContext;
    }

    private void Password_Changed(object sender, RoutedEventArgs e)
    {
        this._passwordContext.SetPassword(this.passwordBox1.Password);
        if (this.passwordBox1.Password == passwordBox2.Password)
        {
            this._passwordContext.SetPasswordConfirmed(isConfirmed: true);
            ((UIElement)passwordMismatchError).Visibility = (Visibility)2;
        }
        else
        {
            ((UIElement)passwordMismatchError).Visibility = (Visibility)0;
            this._passwordContext.SetPasswordConfirmed(isConfirmed: false);
        }
    }

    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
    public void InitializeComponent()
    {
        if (!_isInitialized)
        {
            _isInitialized = true;
            Uri uri = new Uri("PathToYourXamlFile.xaml", UriKind.Relative);
            Application.LoadComponent((object)this, uri);
        }
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    [DebuggerNonUserCode]
    [GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
    void IComponentConnector.Connect(int connectionId, object target)
    {
        switch (connectionId)
        {
            case 1:
                this.passwordBox1 = (PasswordBox)target;
                this.passwordBox1.PasswordChanged += new RoutedEventHandler(this.Password_Changed);
                break;
            case 2:
                passwordBox2 = (PasswordBox)target;
                passwordBox2.PasswordChanged += new RoutedEventHandler(this.Password_Changed);
                break;
            case 3:
                passwordMismatchError = (TextBlock)target;
                break;
            case 4:
                confirmButton = (Button)target;
                break;
            default:
                _isInitialized = true;
                break;
        }
    }
}
'''))                 
