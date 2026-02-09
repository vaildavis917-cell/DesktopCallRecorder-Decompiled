using System;
using System.Diagnostics;
using System.Reactive;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;

namespace ZTRecorder.RxUiWpf.ViewModels;

public class RecordingViewModel : ReactiveObject
{
	private sealed class _0002
	{
		public _000F_2005 _0002;

		public RecordingViewModel _0003;

		internal void _0002()
		{
			Process.Start(new ProcessStartInfo(this._0002._0008)
			{
				UseShellExecute = true
			});
		}

		internal void _0003()
		{
			this._0002._0005_2000(this._0003.Comment);
		}

		internal void _0005()
		{
			this._0002._0005_2000(this._0003.Comment);
		}

		internal void _0008()
		{
			this._0002._0003_2000();
		}

		internal void _0006()
		{
			this._0003.CommentBoxVisibility = !this._0003.CommentBoxVisibility;
			this._0003.CommentFieldVisibility = false;
			if (!string.IsNullOrEmpty(this._0003.Comment) && !this._0003.CommentBoxVisibility)
			{
				this._0003.CommentFieldVisibility = true;
				this._0002._0005_2000(this._0003.Comment);
			}
			else
			{
				this._0003.CommentFieldVisibility = false;
			}
		}
	}

	private readonly _000F_2005 m__0002;

	private readonly ReactiveCommand<KeyEventArgs, Unit> _0003;

	private readonly ReactiveCommand<Unit, Unit> _0005;

	private readonly ReactiveCommand<Unit, Unit> _0008;

	private readonly ReactiveCommand<Unit, Unit> _0006;

	private readonly ReactiveCommand<Unit, Unit> _000E;

	private readonly ReactiveCommand<Unit, Unit> _000F;

	private bool _0002_2000;

	private string _0003_2000;

	private bool _0005_2000;

	private bool _0008_2000;

	[Reactive]
	public bool Selected
	{
		[CompilerGenerated]
		get
		{
			return _0002_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0002_2000, value, _0003_2007_2009._0002(530476786));
		}
	}

	public string Title => this.m__0002._0003;

	public string App => this.m__0002._0005;

	public string Path => this.m__0002._0008;

	public DateTime DateTimeOfCall => this.m__0002._0006;

	public string DateStr => this.m__0002._000E;

	public string LengthStr => _0002(this.m__0002._000F);

	[Reactive]
	public string Comment
	{
		[CompilerGenerated]
		get
		{
			return _0003_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0003_2000, value, _0003_2007_2009._0002(530470289));
		}
	}

	[Reactive]
	public bool CommentFieldVisibility
	{
		[CompilerGenerated]
		get
		{
			return _0005_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0005_2000, value, _0003_2007_2009._0002(530476675));
		}
	}

	[Reactive]
	public bool CommentBoxVisibility
	{
		[CompilerGenerated]
		get
		{
			return _0008_2000;
		}
		[CompilerGenerated]
		set
		{
			this.RaiseAndSetIfChanged(ref _0008_2000, value, _0003_2007_2009._0002(530476710));
		}
	}

	public ReactiveCommand<KeyEventArgs, Unit> CommentBoxKeyDown
	{
		[CompilerGenerated]
		get
		{
			return _0003;
		}
	}

	public ReactiveCommand<Unit, Unit> PlayRecording
	{
		[CompilerGenerated]
		get
		{
			return _0005;
		}
	}

	public ReactiveCommand<Unit, Unit> DeleteRecording
	{
		[CompilerGenerated]
		get
		{
			return _0008;
		}
	}

	public ReactiveCommand<Unit, Unit> ToggleComment
	{
		[CompilerGenerated]
		get
		{
			return _0006;
		}
	}

	public ReactiveCommand<Unit, Unit> SaveComment
	{
		[CompilerGenerated]
		get
		{
			return _000E;
		}
	}

	public ReactiveCommand<Unit, Unit> SaveCommentOnLostFocus
	{
		[CompilerGenerated]
		get
		{
			return _000F;
		}
	}

	public RecordingViewModel(_000F_2005 recording)
	{
		_0002 obj = new _0002
		{
			_0002 = recording
		};
		base._002Ector();
		obj._0003 = this;
		_0005 = ReactiveCommand.Create(obj._0002);
		this.m__0002 = obj._0002;
		Comment = this.m__0002._0002_2000;
		_000E = ReactiveCommand.Create(obj._0003);
		_000F = ReactiveCommand.Create(obj._0005);
		if (string.IsNullOrEmpty(this.m__0002._0002_2000))
		{
			CommentBoxVisibility = false;
			CommentFieldVisibility = false;
		}
		else
		{
			CommentBoxVisibility = false;
			CommentFieldVisibility = true;
		}
		_0008 = ReactiveCommand.Create(obj._0008);
		_0006 = ReactiveCommand.Create(obj._0006);
	}

	private string _0002(TimeSpan _0002)
	{
		string text = string.Format(_0003_2007_2009._0002(530475162), (_0002.Duration().Hours > 0) ? string.Format(_0003_2007_2009._0002(530475178), _0002.Hours, (_0002.Hours == 1) ? string.Empty : _0003_2007_2009._0002(530475189)) : string.Empty, (_0002.Duration().Minutes > 0) ? string.Format(_0003_2007_2009._0002(530475085), _0002.Minutes, (_0002.Minutes == 1) ? string.Empty : _0003_2007_2009._0002(530475189)) : string.Empty, (_0002.Duration().Hours <= 0 && _0002.Duration().Seconds > 0) ? string.Format(_0003_2007_2009._0002(530475094), _0002.Seconds, (_0002.Seconds == 1) ? string.Empty : _0003_2007_2009._0002(530475189)) : string.Empty);
		if (text.EndsWith(_0003_2007_2009._0002(530500504)))
		{
			text = text.Substring(0, text.Length - 2);
		}
		if (string.IsNullOrEmpty(text))
		{
			text = _0003_2007_2009._0002(530475104);
		}
		return text;
	}
}
