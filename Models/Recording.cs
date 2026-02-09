using System;
using System.Runtime.CompilerServices;

namespace ZTRecorder.Data.Model;

internal class Recording
{
	private int _0002;

	private string _0003;

	private string _0005;

	private string _0008;

	private DateTime _0006;

	private TimeSpan _000E;

	private string _000F;

	private bool _0002_2000;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0002;
		}
		[CompilerGenerated]
		set
		{
			_0002 = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return _0003;
		}
		[CompilerGenerated]
		set
		{
			_0003 = value;
		}
	}

	public string App
	{
		[CompilerGenerated]
		get
		{
			return _0005;
		}
		[CompilerGenerated]
		set
		{
			_0005 = value;
		}
	}

	public string Path
	{
		[CompilerGenerated]
		get
		{
			return _0008;
		}
		[CompilerGenerated]
		set
		{
			_0008 = value;
		}
	}

	public DateTime DateTimeOfCall
	{
		[CompilerGenerated]
		get
		{
			return _0006;
		}
		[CompilerGenerated]
		set
		{
			_0006 = value;
		}
	}

	public TimeSpan Length
	{
		[CompilerGenerated]
		get
		{
			return _000E;
		}
		[CompilerGenerated]
		set
		{
			_000E = value;
		}
	}

	public string Comment
	{
		[CompilerGenerated]
		get
		{
			return _000F;
		}
		[CompilerGenerated]
		set
		{
			_000F = value;
		}
	}

	public bool IsDeleted
	{
		[CompilerGenerated]
		get
		{
			return _0002_2000;
		}
		[CompilerGenerated]
		set
		{
			_0002_2000 = value;
		}
	}
}
