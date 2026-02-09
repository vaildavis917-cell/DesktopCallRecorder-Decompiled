using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace ZTRecorder.Data.Model;

internal class NotificationHideStatus
{
	private int _0002;

	private bool _0003;

	[Key]
	public int ServerId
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

	public bool Hide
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
}
