using System.Diagnostics;
using System.Reactive;
using System.Runtime.CompilerServices;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace ZTRecorder.RxUiWpf.ViewModels;

public class FolderAccessViewModel : ReactiveObject
{
	private readonly ReactiveCommand<Unit, Unit> m__0002;

	private string _0003;

	[Reactive]
	public string FolderPath
	{
		[CompilerGenerated]
		get
		{
			return _0003;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0003, value, _0003_2007_2009._0002(530475338));
		}
	}

	public ReactiveCommand<Unit, Unit> OpenFolderCommand
	{
		[CompilerGenerated]
		get
		{
			return this.m__0002;
		}
	}

	public FolderAccessViewModel(_0008_2005 recorderSettingsService)
	{
		this.m__0002 = ReactiveCommand.Create(_0002);
		recorderSettingsService.Subscribe(Observer.Create<_000E_2005>(_0002));
		recorderSettingsService._0008_2005_200A_2007_200B_0002();
	}

	private void _0002()
	{
		Process.Start(FolderPath);
	}

	private void _0002(_000E_2005 _0002)
	{
		FolderPath = _0002._0002_2000;
	}
}
