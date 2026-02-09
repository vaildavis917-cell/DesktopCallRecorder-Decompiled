using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using NAudio.Wave.Asio;

internal enum _0002_200B
{

}
internal sealed class _0002_200B_2000 : _000F_2004_2000
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();

		public static Func<_0002_200B_2000, bool> _0003;

		internal bool _0002(_0002_200B_2000 _0002)
		{
			if (_0002._000F_2004_2000_200A_2007_200B_0003())
			{
				return !string.IsNullOrWhiteSpace(_0002._000F_2004_2000_200A_2007_200B_0002());
			}
			return false;
		}
	}

	private sealed class _0003
	{
		public List<_0002_200B_2000> _0002;

		internal bool _0002(IntPtr _0002, IntPtr _0003)
		{
			_0002_200B_2000 item = new _0002_200B_2000(_0002);
			this._0002.Add(item);
			return true;
		}
	}

	private sealed class _0005
	{
		public List<_0002_200B_2000> _0002;

		internal bool _0002(IntPtr _0002, IntPtr _0003)
		{
			_0002_200B_2000 item = new _0002_200B_2000(_0002);
			this._0002.Add(item);
			return true;
		}
	}

	private sealed class _0006 : IDisposable, IEnumerator, IEnumerable<_0002_200B_2000>, IEnumerator<_0002_200B_2000>, IEnumerable
	{
		private int _0002;

		private _0002_200B_2000 m__0003;

		private int _0005;

		private IEnumerator<_0002_200B_2000> _0008;

		[DebuggerHidden]
		public _0006(int _0002)
		{
			this._0002 = _0002;
			_0005 = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		private void _0006_200A_2007_200B_0002()
		{
			int num = _0002;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					_0003();
				}
			}
			_0008 = null;
			_0002 = -2;
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			this._0006_200A_2007_200B_0002();
		}

		private bool MoveNext()
		{
			try
			{
				switch (_0002)
				{
				default:
					return false;
				case 0:
					_0002 = -1;
					_0008 = _0002_200B_2000._0002().Where(_0002_200B_2000._0002._0002._0002).GetEnumerator();
					_0002 = -3;
					break;
				case 1:
					_0002 = -3;
					break;
				}
				while (_0008.MoveNext())
				{
					_0002_200B_2000 current = _0008.Current;
					IntPtr intPtr = current._000F_2004_2000_200A_2007_200B_0002();
					if ((_000F_2006_2000._0002(intPtr, -20) & (_000E_200B_2000)262144u) == (_000E_200B_2000)262144u || (!(_000F_2006_2000._0002(intPtr, (_0002_2003_2000)4u) != IntPtr.Zero) && (_000F_2006_2000._0002(intPtr, -20) & (_000E_200B_2000)128u) != (_000E_200B_2000)128u && (_000F_2006_2000._0002(intPtr, -16) & (_000E_200B_2000)1073741824u) != (_000E_200B_2000)1073741824u))
					{
						_000F_2006_2000._0002(intPtr, 14, out bool flag, Marshal.SizeOf<bool>());
						if (!flag)
						{
							this.m__0003 = current;
							_0002 = 1;
							return true;
						}
					}
				}
				_0003();
				_0008 = null;
				return false;
			}
			catch
			{
				//try-fault
				_0006_200A_2007_200B_0002();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _0003()
		{
			_0002 = -1;
			if (_0008 != null)
			{
				_0008.Dispose();
			}
		}

		[DebuggerHidden]
		private _0002_200B_2000 _0006_200A_2007_200B_0002()
		{
			return this.m__0003;
		}

		_0002_200B_2000 IEnumerator<_0002_200B_2000>.get_Current()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			return this._0006_200A_2007_200B_0002();
		}

		[DebuggerHidden]
		private void _0006_200A_2007_200B_0005()
		{
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			this._0006_200A_2007_200B_0005();
		}

		[DebuggerHidden]
		private object _0006_200A_2007_200B_0002()
		{
			return this.m__0003;
		}

		object IEnumerator.get_Current()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			return this._0006_200A_2007_200B_0002();
		}

		[DebuggerHidden]
		private IEnumerator<_0002_200B_2000> _0006_200A_2007_200B_0002()
		{
			if (_0002 == -2 && _0005 == Environment.CurrentManagedThreadId)
			{
				_0002 = 0;
				return this;
			}
			return new _0006(0);
		}

		IEnumerator<_0002_200B_2000> IEnumerable<_0002_200B_2000>.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			return this._0006_200A_2007_200B_0002();
		}

		[DebuggerHidden]
		private IEnumerator _0006_200A_2007_200B_0002()
		{
			return _0006_200A_2007_200B_0002();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			return this._0006_200A_2007_200B_0002();
		}
	}

	private sealed class _0008
	{
		public string _0002;

		internal bool _0002(_0002_200B_2000 _0002)
		{
			return _0002._0002().Equals(this._0002, StringComparison.OrdinalIgnoreCase);
		}
	}

	private readonly IntPtr m__0002;

	private static readonly _0002_200B_2000 m__0003 = new _0002_200B_2000(_000F_2006_2000._0003());

	public _0002_200B_2000(IntPtr _0002)
	{
		if (!_000F_2006_2000._0008(_0002))
		{
			throw new ArgumentException(_0003_2007_2009._0002(530503511), _0003_2007_2009._0002(530503523));
		}
		this.m__0002 = _0002;
	}

	[SpecialName]
	public bool _000F_2004_2000_200A_2007_200B_0002()
	{
		return _000F_2006_2000._0008(this._000F_2004_2000_200A_2007_200B_0002());
	}

	[SpecialName]
	public bool _000F_2004_2000_200A_2007_200B_0003()
	{
		return _000F_2006_2000._0006(this._000F_2004_2000_200A_2007_200B_0002());
	}

	[SpecialName]
	public bool _000F_2004_2000_200A_2007_200B_0005()
	{
		return _000F_2006_2000._000F(this._000F_2004_2000_200A_2007_200B_0002());
	}

	[SpecialName]
	[CompilerGenerated]
	public IntPtr _000F_2004_2000_200A_2007_200B_0002()
	{
		return this.m__0002;
	}

	[SpecialName]
	public string _000F_2004_2000_200A_2007_200B_0002()
	{
		StringBuilder stringBuilder = new StringBuilder(_000F_2006_2000._0002(this._000F_2004_2000_200A_2007_200B_0002()) + 1);
		_000F_2006_2000._0003(this._000F_2004_2000_200A_2007_200B_0002(), stringBuilder, stringBuilder.Capacity);
		return stringBuilder.ToString();
	}

	[SpecialName]
	public uint _000F_2004_2000_200A_2007_200B_0002()
	{
		_000F_2006_2000._0002(this._000F_2004_2000_200A_2007_200B_0002(), out uint result);
		return result;
	}

	public string _0002()
	{
		uint num = this._000F_2004_2000_200A_2007_200B_0002();
		if (num == 0)
		{
			return string.Empty;
		}
		try
		{
			using Process process = Process.GetProcessById((int)num);
			return process.ProcessName;
		}
		catch
		{
			return string.Empty;
		}
	}

	[SpecialName]
	public Rectangle _000F_2004_2000_200A_2007_200B_0002()
	{
		if (_000F_2006_2000._0002(this._000F_2004_2000_200A_2007_200B_0002(), 9, out _0006_2007_2000 obj, Marshal.SizeOf<_0006_2007_2000>()) != 0 && !_000F_2006_2000._0003(this._000F_2004_2000_200A_2007_200B_0002(), out obj))
		{
			return Rectangle.Empty;
		}
		return _000E_2006_2000._0002(obj);
	}

	public static _0002_200B_2000 _0002()
	{
		return _0002_200B_2000.m__0003;
	}

	public static _0002_200B_2000 _0003()
	{
		return new _0002_200B_2000(_000F_2006_2000._0005());
	}

	public static IEnumerable<_0002_200B_2000> _0002()
	{
		_0003 obj = new _0003
		{
			_0002 = new List<_0002_200B_2000>()
		};
		_000F_2006_2000._0002(obj._0002, IntPtr.Zero);
		return obj._0002;
	}

	public IEnumerable<_0002_200B_2000> _0002()
	{
		_0005 obj = new _0005();
		obj._0002 = new List<_0002_200B_2000>();
		_000F_2006_2000._0002(this._000F_2004_2000_200A_2007_200B_0002(), obj._0002, IntPtr.Zero);
		return obj._0002;
	}

	[IteratorStateMachine(typeof(_0006))]
	public static IEnumerable<_0002_200B_2000> _0003()
	{
		return new _0006(-2);
	}

	public override string ToString()
	{
		return this._000F_2004_2000_200A_2007_200B_0002();
	}

	public override bool Equals(object _0002)
	{
		if (_0002 is _0002_200B_2000 obj)
		{
			return obj._000F_2004_2000_200A_2007_200B_0002() == this._000F_2004_2000_200A_2007_200B_0002();
		}
		return false;
	}

	public override int GetHashCode()
	{
		return this._000F_2004_2000_200A_2007_200B_0002().GetHashCode();
	}

	public static IEnumerable<_0002_200B_2000> _0002(string _0002)
	{
		_0008 obj = new _0008();
		obj._0002 = _0002;
		return _0002_200B_2000._0003().Where(obj._0002).ToList();
	}

	public static bool operator ==(_0002_200B_2000 _0002, _0002_200B_2000 _0003)
	{
		IntPtr? intPtr = _0002?._000F_2004_2000_200A_2007_200B_0002();
		IntPtr? intPtr2 = _0003?._000F_2004_2000_200A_2007_200B_0002();
		if (intPtr.HasValue != intPtr2.HasValue)
		{
			return false;
		}
		if (!intPtr.HasValue)
		{
			return true;
		}
		return intPtr.GetValueOrDefault() == intPtr2.GetValueOrDefault();
	}

	public static bool operator !=(_0002_200B_2000 _0002, _0002_200B_2000 _0003)
	{
		return !(_0002 == _0003);
	}
}
internal struct _0002_200B_2001
{
	public Guid _0002;

	public int _0003;

	public _0002_200B_2001(Guid _0002, int _0003)
	{
		this._0002 = _0002;
		this._0003 = _0003;
	}
}
internal sealed class _0002_200B_2004 : _0003_2007_2004
{
	private new ushort _0002;

	public _0002_200B_2004(ushort _0002)
	{
		this._0002 = _0002;
	}

	public _0002_200B_2004(BinaryReader _0002, int _0003)
	{
		if (_0003 != 2)
		{
			throw new FormatException(_0003_2007_2009._0002(530486013));
		}
		this._0002 = (ushort)((_0002.ReadByte() << 8) + _0002.ReadByte());
	}

	public override _000E_2006_2004 _000E_2006_2004_200A_2007_200B_0002()
	{
		return (_0002_200B_2004)MemberwiseClone();
	}

	public override string ToString()
	{
		return string.Format(_0003_2007_2009._0002(530484263), base.ToString(), _0002);
	}

	public override void _000E_2006_2004_200A_2007_200B_0002(ref long _0002, BinaryWriter _0003)
	{
		base._000E_2006_2004_200A_2007_200B_0002(ref _0002, _0003);
		_0003.Write((byte)(this._0002 >> 8));
		_0003.Write((byte)this._0002);
	}
}
internal sealed class _0002_200B_2005 : EventArgs
{
	private IntPtr[] m__0002;

	private IntPtr[] m__0003;

	private bool _0005;

	private int _0008;

	private AsioSampleType _0006;

	public _0002_200B_2005(IntPtr[] _0002, IntPtr[] _0003, int _0005, AsioSampleType _0008)
	{
		this._0002(_0002);
		this._0003(_0003);
		this._0002(_0005);
		this._0002(_0008);
	}

	public IntPtr[] _0002()
	{
		return this.m__0002;
	}

	private void _0002(IntPtr[] _0002)
	{
		this.m__0002 = _0002;
	}

	public IntPtr[] _0003()
	{
		return this.m__0003;
	}

	private void _0003(IntPtr[] _0002)
	{
		this.m__0003 = _0002;
	}

	public bool _0002()
	{
		return _0005;
	}

	public void _0002(bool _0002)
	{
		_0005 = _0002;
	}

	public int _0002()
	{
		return _0008;
	}

	private void _0002(int _0002)
	{
		_0008 = _0002;
	}

	public unsafe int _0002(float[] _0002)
	{
		int num = this._0002().Length;
		if (_0002.Length < this._0002() * num)
		{
			throw new ArgumentException(_0003_2007_2009._0002(530490298));
		}
		int num2 = 0;
		if (this._0002() == AsioSampleType.Int32LSB)
		{
			for (int i = 0; i < this._0002(); i++)
			{
				for (int j = 0; j < num; j++)
				{
					_0002[num2++] = (float)((int*)(void*)this._0002()[j])[i] / 2.1474836E+09f;
				}
			}
		}
		else if (this._0002() == AsioSampleType.Int16LSB)
		{
			for (int k = 0; k < this._0002(); k++)
			{
				for (int l = 0; l < num; l++)
				{
					_0002[num2++] = (float)((short*)(void*)this._0002()[l])[k] / 32767f;
				}
			}
		}
		else if (this._0002() == AsioSampleType.Int24LSB)
		{
			for (int m = 0; m < this._0002(); m++)
			{
				for (int n = 0; n < num; n++)
				{
					byte* ptr = (byte*)(void*)this._0002()[n] + m * 3;
					int num3 = *ptr | (ptr[1] << 8) | ((sbyte)ptr[2] << 16);
					_0002[num2++] = (float)num3 / 8388608f;
				}
			}
		}
		else
		{
			if (this._0002() != AsioSampleType.Float32LSB)
			{
				throw new NotImplementedException(string.Format(_0003_2007_2009._0002(530490206), this._0002()));
			}
			for (int num4 = 0; num4 < this._0002(); num4++)
			{
				for (int num5 = 0; num5 < num; num5++)
				{
					_0002[num2++] = ((float*)(void*)this._0002()[num5])[num4];
				}
			}
		}
		return this._0002() * num;
	}

	public AsioSampleType _0002()
	{
		return _0006;
	}

	private void _0002(AsioSampleType _0002)
	{
		_0006 = _0002;
	}

	public float[] _0002()
	{
		int num = this._0002().Length;
		float[] array = new float[this._0002() * num];
		_0002(array);
		return array;
	}
}
internal sealed class _0002_200B_2006 : _000E_200A_2006
{
	public _0002_200B_2006(_0008_2009 _0002)
		: base(_0002)
	{
	}

	public override int _0008_200B_2005_200A_2007_200B_0002_2008_2003_2008_200A_200B_2003_2009_2003_2002_2001_2002_2006_2003_2007_2004_2004_2008_2000_200A_2002_200B_200B_2007_2004(float[] _0002, int _0003, int _0005)
	{
		int num = _0005 * 3;
		base._0002(num);
		int num2 = base._0002.Read(base._0005, 0, num);
		int num3 = _0003;
		for (int i = 0; i < num2; i += 3)
		{
			_0002[num3++] = (float)(((sbyte)base._0005[i + 2] << 16) | (base._0005[i + 1] << 8) | base._0005[i]) / 8388608f;
		}
		return num2 / 3;
	}
}
internal sealed class _0002_200B_2007
{
	private List<_0002_200B_2008> m__0002 = new List<_0002_200B_2008>();

	public List<_0002_200B_2008> _0002()
	{
		return this.m__0002;
	}

	public void _0002(List<_0002_200B_2008> _0002)
	{
		this.m__0002 = _0002;
	}
}
internal sealed class _0002_200B_2008
{
	private string m__0002;

	private _0008_2002_2008 _0003;

	private int _0005;

	public _0002_200B_2008(string _0002, string _0003)
	{
		this._0002(_0002);
		this._0002(JsonSerializer.Deserialize<_0008_2002_2008>(_0003));
	}

	public string _0002()
	{
		return this.m__0002;
	}

	public void _0002(string _0002)
	{
		this.m__0002 = _0002;
	}

	public _0008_2002_2008 _0002()
	{
		return _0003;
	}

	public void _0002(_0008_2002_2008 _0002)
	{
		_0003 = _0002;
	}

	public int _0002()
	{
		return _0005;
	}

	public void _0002(int _0002)
	{
		_0005 = _0002;
	}
}
internal enum _0003_200B
{

}
internal static class _0003_200B_2000
{
	public static Bitmap _0002(IntPtr _0002)
	{
		if (_0002.ToInt32() > 0)
		{
			_0002_2000_2001._0002(_0003_2007_2009._0002(530503544), Array.Empty<object>());
			Rectangle rectangle = _0003_200B_2000._0002(_0002);
			_0002_2000_2001._0002(_0003_2007_2009._0002(530503452), new object[1] { rectangle.Size.ToString() });
			return _0003_200B_2000._0002(rectangle);
		}
		return null;
	}

	public static Bitmap _0002(Rectangle _0002)
	{
		if (_0002.Width == 0 || _0002.Height == 0)
		{
			return null;
		}
		IntPtr intPtr = _000F_2006_2000._0003();
		IntPtr intPtr2 = _000F_2006_2000._0005(intPtr);
		IntPtr intPtr3 = _000F_2006_2000._0006(intPtr2);
		IntPtr intPtr4 = _000F_2006_2000._0002(intPtr2, _0002.Width, _0002.Height);
		IntPtr intPtr5 = _000F_2006_2000._0002(intPtr3, intPtr4);
		_000F_2006_2000._0002(intPtr3, 0, 0, _0002.Width, _0002.Height, intPtr2, _0002.X, _0002.Y, (CopyPixelOperation)1087111200);
		_000F_2006_2000._0002(intPtr3, intPtr5);
		_000F_2006_2000._0008_2000(intPtr3);
		_000F_2006_2000._0003(intPtr, intPtr2);
		Bitmap val = Image.FromHbitmap(intPtr4);
		_000F_2006_2000._0006_2000(intPtr4);
		_0002_2000_2001._0002(_0003_2007_2009._0002(530503456), new object[1] { ((Image)val).Size.ToString() });
		return val;
	}

	public static Rectangle _0002(IntPtr _0002)
	{
		Rectangle rectangle = Rectangle.Empty;
		if (_000F_2006_2000._0002(_0002, out Rectangle rectangle2))
		{
			rectangle = rectangle2;
		}
		if (rectangle.IsEmpty)
		{
			rectangle = _000F_2006_2000._0002(_0002);
		}
		if (!_000E_2003_2000._0002(-1) && _000F_2006_2000._000F(_0002))
		{
			rectangle = _000F_2006_2000._0002(_0002, rectangle);
		}
		return rectangle;
	}
}
internal static class _0003_200B_2001
{
	public static readonly _0002_200B_2001 _0002 = new _0002_200B_2001(new Guid(40784238, -18412, 16715, 131, 205, 133, 109, 111, 239, 72, 34), 2);

	public static readonly _0002_200B_2001 _0003 = new _0002_200B_2001(new Guid(497408003, -11118, 20189, 140, 35, 224, 192, byte.MaxValue, 238, 127, 14), 0);

	public static readonly _0002_200B_2001 _0005 = new _0002_200B_2001(new Guid(497408003, -11118, 20189, 140, 35, 224, 192, byte.MaxValue, 238, 127, 14), 1);

	public static readonly _0002_200B_2001 _0008 = new _0002_200B_2001(new Guid(497408003, -11118, 20189, 140, 35, 224, 192, byte.MaxValue, 238, 127, 14), 2);

	public static readonly _0002_200B_2001 _0006 = new _0002_200B_2001(new Guid(497408003, -11118, 20189, 140, 35, 224, 192, byte.MaxValue, 238, 127, 14), 3);

	public static readonly _0002_200B_2001 _000E = new _0002_200B_2001(new Guid(497408003, -11118, 20189, 140, 35, 224, 192, byte.MaxValue, 238, 127, 14), 4);

	public static readonly _0002_200B_2001 _000F = new _0002_200B_2001(new Guid(497408003, -11118, 20189, 140, 35, 224, 192, byte.MaxValue, 238, 127, 14), 5);

	public static readonly _0002_200B_2001 _0002_2000 = new _0002_200B_2001(new Guid(497408003, -11118, 20189, 140, 35, 224, 192, byte.MaxValue, 238, 127, 14), 6);

	public static readonly _0002_200B_2001 _0003_2000 = new _0002_200B_2001(new Guid(497408003, -11118, 20189, 140, 35, 224, 192, byte.MaxValue, 238, 127, 14), 7);

	public static readonly _0002_200B_2001 _0005_2000 = new _0002_200B_2001(new Guid(497408003, -11118, 20189, 140, 35, 224, 192, byte.MaxValue, 238, 127, 14), 8);

	public static readonly _0002_200B_2001 _0008_2000 = new _0002_200B_2001(new Guid(-241236403, 2092, 20007, 188, 115, 104, 130, 161, 187, 142, 76), 0);

	public static readonly _0002_200B_2001 _0006_2000 = new _0002_200B_2001(new Guid(-460911066, 15557, 19666, 186, 70, 202, 10, 154, 112, 237, 4), 3);

	public static readonly _0002_200B_2001 _000E_2000 = new _0002_200B_2001(new Guid(-1537465010, -8420, 20221, 128, 32, 103, 209, 70, 168, 80, 224), 14);

	public static readonly _0002_200B_2001 _000F_2000 = new _0002_200B_2001(new Guid(630898684, 20647, 18382, 175, 8, 104, 201, 167, 215, 51, 102), 12);

	public static readonly _0002_200B_2001 _0002_2001 = new _0002_200B_2001(new Guid(_0003_2007_2009._0002(530509260)), 2);

	public static readonly _0002_200B_2001 _0003_2001 = new _0002_200B_2001(new Guid(_0003_2007_2009._0002(530509260)), 3);

	public static readonly _0002_200B_2001 _0005_2001 = new _0002_200B_2001(new Guid(_0003_2007_2009._0002(530509260)), 4);

	public static readonly _0002_200B_2001 _0008_2001 = new _0002_200B_2001(new Guid(_0003_2007_2009._0002(530509260)), 5);

	public static readonly _0002_200B_2001 _0006_2001 = new _0002_200B_2001(new Guid(_0003_2007_2009._0002(530509260)), 6);

	public static readonly _0002_200B_2001 _000E_2001 = new _0002_200B_2001(new Guid(_0003_2007_2009._0002(530509260)), 7);

	public static readonly _0002_200B_2001 _000F_2001 = new _0002_200B_2001(new Guid(_0003_2007_2009._0002(530509260)), 8);

	public static readonly _0002_200B_2001 _0002_2002 = new _0002_200B_2001(new Guid(_0003_2007_2009._0002(530509260)), 9);

	public static readonly _0002_200B_2001 _0003_2002 = new _0002_200B_2001(new Guid(_0003_2007_2009._0002(530509260)), 10);

	public static readonly _0002_200B_2001 _0005_2002 = new _0002_200B_2001(new Guid(_0003_2007_2009._0002(530509260)), 11);

	public static readonly _0002_200B_2001 _0008_2002 = new _0002_200B_2001(new Guid(_0003_2007_2009._0002(530509260)), 12);

	public static readonly _0002_200B_2001 _0006_2002 = new _0002_200B_2001(new Guid(_0003_2007_2009._0002(530509260)), 13);

	public static readonly _0002_200B_2001 _000E_2002 = new _0002_200B_2001(new Guid(_0003_2007_2009._0002(530509260)), 14);

	public static readonly _0002_200B_2001 _000F_2002 = new _0002_200B_2001(new Guid(_0003_2007_2009._0002(530509260)), 15);

	public static readonly _0002_200B_2001 _0002_2003 = new _0002_200B_2001(new Guid(_0003_2007_2009._0002(530509260)), 16);

	public static readonly _0002_200B_2001 _0003_2003 = new _0002_200B_2001(new Guid(_0003_2007_2009._0002(530509260)), 17);

	public static readonly _0002_200B_2001 _0005_2003 = new _0002_200B_2001(new Guid(_0003_2007_2009._0002(530509260)), 18);

	public static readonly _0002_200B_2001 _0008_2003 = new _0002_200B_2001(new Guid(_0003_2007_2009._0002(530509260)), 19);

	public static readonly _0002_200B_2001 _0006_2003 = new _0002_200B_2001(new Guid(_0003_2007_2009._0002(530509260)), 20);

	public static readonly _0002_200B_2001 _000E_2003 = new _0002_200B_2001(new Guid(_0003_2007_2009._0002(530509260)), 21);
}
internal abstract class _0003_200B_2004
{
	internal _0006_2000_2005._0005 _0002;

	internal _0006_2000_2005._0008 _0003;

	protected IntPtr _0005;

	protected int _0008;

	protected _0008_2000_2005 _0006;

	public string Name => this._0002._000F;

	public static IList<_0003_200B_2004> _0002(IntPtr _0002, _000E_2000_2005 _0003, _0008_2000_2005 _0005)
	{
		List<_0003_200B_2004> list = new List<_0003_200B_2004>();
		if (_0003._0008() > 0)
		{
			int num = Marshal.SizeOf(typeof(_0006_2000_2005._0005));
			_0006_2000_2005._0005_2000 structure = default(_0006_2000_2005._0005_2000);
			IntPtr intPtr = Marshal.AllocHGlobal(num * _0003._0008());
			structure._0002 = Marshal.SizeOf(structure);
			structure._0003 = _0003._0002();
			structure._0008 = _0003._0008();
			structure._000E = intPtr;
			structure._0006 = Marshal.SizeOf(typeof(_0006_2000_2005._0005));
			try
			{
				_0008_2001_2005 obj = _0006_2000_2005._0002(_0002, ref structure, (_0008_2000_2005)0 | _0005);
				if (obj != _0008_2001_2005.NoError)
				{
					throw new _0005_2001_2005(obj, _0003_2007_2009._0002(530485868));
				}
				for (int i = 0; i < structure._0008; i++)
				{
					_0006_2000_2005._0005 obj2 = (_0006_2000_2005._0005)Marshal.PtrToStructure((IntPtr)(intPtr.ToInt64() + num * i), typeof(_0006_2000_2005._0005));
					_0003_200B_2004 item = _0003_200B_2004._0002(_0002, _0003._0002(), obj2._0003, _0003._0003(), _0005);
					list.Add(item);
				}
			}
			finally
			{
				Marshal.FreeHGlobal(intPtr);
			}
		}
		return list;
	}

	public static _0003_200B_2004 _0002(IntPtr _0002, int _0003, int _0005, int _0008, _0008_2000_2005 _0006)
	{
		_0006_2000_2005._0005_2000 structure = default(_0006_2000_2005._0005_2000);
		_0006_2000_2005._0005 structure2 = default(_0006_2000_2005._0005);
		IntPtr intPtr = Marshal.AllocCoTaskMem(Marshal.SizeOf(structure2));
		structure._0002 = Marshal.SizeOf(structure);
		structure._0008 = 1;
		structure._0005 = _0005;
		structure._0006 = Marshal.SizeOf(structure2);
		structure._000E = intPtr;
		structure._0003 = _0003;
		_0008_2001_2005 obj = _0006_2000_2005._0002(_0002, ref structure, (_0008_2000_2005)1 | _0006);
		if (obj != _0008_2001_2005.NoError)
		{
			Marshal.FreeCoTaskMem(intPtr);
			throw new _0005_2001_2005(obj, _0003_2007_2009._0002(530485868));
		}
		structure2 = (_0006_2000_2005._0005)Marshal.PtrToStructure(structure._000E, typeof(_0006_2000_2005._0005));
		Marshal.FreeCoTaskMem(intPtr);
		if (_0003_200B_2004._0002(structure2._0005))
		{
			return new _0005_200B_2004(structure2, _0002, _0006, _0008);
		}
		if (_0003_200B_2004._0005(structure2._0005))
		{
			return new _0002_2001_2005(structure2, _0002, _0006, _0008);
		}
		if (_0003_200B_2004._0008(structure2._0005))
		{
			return new _0003_2001_2005(structure2, _0002, _0006, _0008);
		}
		if (_0003_200B_2004._0003(structure2._0005))
		{
			return new _0006_200B_2004(structure2, _0002, _0006, _0008);
		}
		if (_0003_200B_2004._0006(structure2._0005))
		{
			return new _0008_200B_2004(structure2, _0002, _0006, _0008);
		}
		throw new InvalidOperationException(string.Format(_0003_2007_2009._0002(530485873), structure2._0005));
	}

	protected void _0002()
	{
		this._0003._0002 = Marshal.SizeOf(this._0003);
		this._0003._0003 = this._0002._0003;
		if (_0006())
		{
			this._0003._0005 = 0;
		}
		else if ((this._0002._0008 & 1) != 0)
		{
			this._0003._0005 = 1;
		}
		else
		{
			this._0003._0005 = this._0008;
		}
		if ((this._0002._0008 & 2) != 0)
		{
			this._0003._0008 = (IntPtr)this._0002._0006;
		}
		else if (_0006())
		{
			this._0003._0008 = IntPtr.Zero;
		}
		else
		{
			this._0003._0008 = IntPtr.Zero;
		}
		if (this._0002())
		{
			this._0003._0006 = Marshal.SizeOf(default(_0006_2000_2005._0006));
		}
		else if (_0003())
		{
			this._0003._0006 = Marshal.SizeOf(default(_0006_2000_2005._000E));
		}
		else if (_0005())
		{
			this._0003._0006 = Marshal.SizeOf(default(_0006_2000_2005._000F));
		}
		else if (_0008())
		{
			this._0003._0006 = Marshal.SizeOf(default(_0006_2000_2005._0002_2000));
		}
		else
		{
			this._0003._0006 = this._0002._0003_2000._0003;
		}
		int num = this._0003._0006 * this._0003._0005;
		if ((this._0002._0008 & 2) != 0)
		{
			num *= (int)this._0002._0006;
		}
		IntPtr intPtr = Marshal.AllocCoTaskMem(num);
		this._0003._000E = intPtr;
		_0008_2001_2005 obj = _0006_2000_2005._0002(this._0005, ref this._0003, (_0008_2000_2005)0 | this._0006);
		if (obj == _0008_2001_2005.NoError)
		{
			_0003_200B_2004_200A_2007_200B_0002(this._0003._000E);
		}
		Marshal.FreeCoTaskMem(intPtr);
		if (obj != _0008_2001_2005.NoError)
		{
			throw new _0005_2001_2005(obj, _0003_2007_2009._0002(530485804));
		}
	}

	protected abstract void _0003_200B_2004_200A_2007_200B_0002(IntPtr _0002);

	public _0003_2000_2005 _0002()
	{
		return this._0002._0005;
	}

	private static bool _0002(_0003_2000_2005 _0002)
	{
		switch (_0002)
		{
		case _0003_2000_2005.BooleanMeter:
		case _0003_2000_2005.Boolean:
		case _0003_2000_2005.OnOff:
		case _0003_2000_2005.Mute:
		case _0003_2000_2005.Mono:
		case _0003_2000_2005.Loudness:
		case _0003_2000_2005.StereoEnhance:
		case _0003_2000_2005.Button:
		case _0003_2000_2005.SingleSelect:
		case _0003_2000_2005.Mux:
		case _0003_2000_2005.MultipleSelect:
		case _0003_2000_2005.Mixer:
			return true;
		default:
			return false;
		}
	}

	public bool _0002()
	{
		return _0002(this._0002._0005);
	}

	private static bool _0003(_0003_2000_2005 _0002)
	{
		if (_0002 == _0003_2000_2005.Equalizer || (uint)(_0002 - 1879113728) <= 1u || (uint)(_0002 - 1895890944) <= 1u)
		{
			return true;
		}
		return false;
	}

	public bool _0003()
	{
		return _0003(this._0002._0005);
	}

	private static bool _0005(_0003_2000_2005 _0002)
	{
		switch (_0002)
		{
		case _0003_2000_2005.SignedMeter:
		case _0003_2000_2005.PeakMeter:
		case _0003_2000_2005.Signed:
		case _0003_2000_2005.Decibels:
		case _0003_2000_2005.Slider:
		case _0003_2000_2005.Pan:
		case _0003_2000_2005.QSoundPan:
			return true;
		default:
			return false;
		}
	}

	public bool _0005()
	{
		return _0005(this._0002._0005);
	}

	private static bool _0008(_0003_2000_2005 _0002)
	{
		switch (_0002)
		{
		case _0003_2000_2005.UnsignedMeter:
		case _0003_2000_2005.Unsigned:
		case _0003_2000_2005.Percent:
		case _0003_2000_2005.Fader:
		case _0003_2000_2005.Volume:
		case _0003_2000_2005.Bass:
		case _0003_2000_2005.Treble:
		case _0003_2000_2005.Equalizer:
		case _0003_2000_2005.MicroTime:
		case _0003_2000_2005.MilliTime:
			return true;
		default:
			return false;
		}
	}

	public bool _0008()
	{
		return _0008(this._0002._0005);
	}

	private static bool _0006(_0003_2000_2005 _0002)
	{
		return _0002 == _0003_2000_2005.Custom;
	}

	public bool _0006()
	{
		return _0006(this._0002._0005);
	}

	public override string ToString()
	{
		return string.Format(_0003_2007_2009._0002(530484263), Name, this._0002());
	}
}
internal interface _0003_200B_2005 : IDisposable
{
	void _0003_200B_2005_200A_2007_200B_0002();

	void _0003_200B_2005_200A_2007_200B_0003();

	void _0003_200B_2005_200A_2007_200B_0005();

	void _0003_200B_2005_200A_2007_200B_0002(_0008_2009 _0002);

	_0006_2007_2006 _0003_200B_2005_200A_2007_200B_0002();

	float _0003_200B_2005_200A_2007_200B_0002();

	void _0003_200B_2005_200A_2007_200B_0002(float _0002);

	void _0003_200B_2005_200A_2007_200B_0002(EventHandler<_0003_2003_2007> _0002);

	void _0003_200B_2005_200A_2007_200B_0003(EventHandler<_0003_2003_2007> _0002);
}
internal sealed class _0003_200B_2006 : _000E_200A_2006
{
	public _0003_200B_2006(_0008_2009 _0002)
		: base(_0002)
	{
	}

	public override int _0008_200B_2005_200A_2007_200B_0002_2008_2003_2008_200A_200B_2003_2009_2003_2002_2001_2002_2006_2003_2007_2004_2004_2008_2000_200A_2002_200B_200B_2007_2004(float[] _0002, int _0003, int _0005)
	{
		int num = _0005 * 4;
		base._0002(num);
		int num2 = base._0002.Read(base._0005, 0, num);
		int num3 = _0003;
		for (int i = 0; i < num2; i += 4)
		{
			_0002[num3++] = (float)(((sbyte)base._0005[i + 3] << 24) | (base._0005[i + 2] << 16) | (base._0005[i + 1] << 8) | base._0005[i]) / 2.1474836E+09f;
		}
		return num2 / 4;
	}
}
[StructLayout(LayoutKind.Sequential, Pack = 2)]
internal struct _0003_200B_2007
{
	public static readonly short _0002 = 19778;

	public short _0003;

	public int _0005;

	public short _0008;

	public short _0006;

	public int _000E;
}
internal sealed class _0003_200B_2008
{
	private bool m__0002;

	private string m__0003;

	private string _0005;

	public bool _0002()
	{
		return this.m__0002;
	}

	public void _0002(bool _0002)
	{
		this.m__0002 = _0002;
	}

	public string _0002()
	{
		return this.m__0003;
	}

	public void _0002(string _0002)
	{
		this.m__0003 = _0002;
	}

	public string _0003()
	{
		return _0005;
	}

	public void _0003(string _0002)
	{
		_0005 = _0002;
	}
}
internal struct _0005_200B
{
	public int _0002;

	public IntPtr _0003;

	public int _0005;

	public int _0008;

	public _0006_2007_2000 _0006;

	public IntPtr _000E;

	public static _0005_200B _0002()
	{
		return new _0005_200B
		{
			_0002 = Marshal.SizeOf(typeof(_0005_200B))
		};
	}
}
internal sealed class _0005_200B_2000
{
	private readonly IntPtr m__0002;

	public _0005_200B_2000(IntPtr _0002)
	{
		this.m__0002 = _0002;
	}

	public IntPtr _0002()
	{
		return this.m__0002;
	}

	public bool _0002()
	{
		return this._0002() != IntPtr.Zero;
	}

	public string _0002()
	{
		return _000F_2006_2000._0002(this._0002());
	}

	public string _0003()
	{
		return _000F_2006_2000._0003(this._0002());
	}

	public Process _0002()
	{
		return _000F_2006_2000._0002(this._0002());
	}

	public string _0005()
	{
		using Process process = this._0002();
		return process?.ProcessName;
	}

	public Rectangle _0002()
	{
		return _000F_2006_2000._0003(this._0002());
	}

	public _000E_200B_2000 _0002()
	{
		return _000F_2006_2000._0002(this._0002(), -16);
	}

	public Icon _0002()
	{
		return _000F_2006_2000._0005(this._0002());
	}

	public bool _0003()
	{
		return _000F_2006_2000._000F(this._0002());
	}

	public bool _0005()
	{
		return _000F_2006_2000._000E(this._0002());
	}

	public bool _0008()
	{
		if (_000F_2006_2000._0006(this._0002()))
		{
			return !_0006();
		}
		return false;
	}

	public bool _0006()
	{
		return _000F_2006_2000._000F_2000(this._0002());
	}

	public bool _000E()
	{
		return _000F_2006_2000._0005() == this._0002();
	}

	public void _0002()
	{
		if (this._0002())
		{
			_000F_2006_2000._0003_2000(this._0002());
		}
	}

	public void _0003()
	{
		if (this._0002())
		{
			_000F_2006_2000._0002(this._0002(), 9);
		}
	}

	public override string ToString()
	{
		return this._0002();
	}
}
internal sealed class _0005_200B_2001
{
	private readonly _000E_2009_2001 m__0002;

	public _0008_200B_2001 _0002
	{
		get
		{
			_0002_200B_2001 obj = this._0002(_0002);
			Marshal.ThrowExceptionForHR(this.m__0002._000E_2009_2001_200A_2007_200B_0002(ref obj, out var obj2));
			return new _0008_200B_2001(obj, obj2);
		}
	}

	[IndexerName("\u0003")]
	public _0008_200B_2001 this[_0002_200B_2001 _0002]
	{
		get
		{
			for (int i = 0; i < this._0002(); i++)
			{
				_0002_200B_2001 obj = this._0002(i);
				if (obj._0002 == _0002._0002 && obj._0003 == _0002._0003)
				{
					Marshal.ThrowExceptionForHR(this.m__0002._000E_2009_2001_200A_2007_200B_0002(ref obj, out var obj2));
					return new _0008_200B_2001(obj, obj2);
				}
			}
			return null;
		}
		set
		{
		}
	}

	internal _0005_200B_2001(_000E_2009_2001 _0002)
	{
		this.m__0002 = _0002;
	}

	public int _0002()
	{
		Marshal.ThrowExceptionForHR(this.m__0002._000E_2009_2001_200A_2007_200B_0002(out var result));
		return result;
	}

	public bool _0002(_0002_200B_2001 _0002)
	{
		for (int i = 0; i < this._0002(); i++)
		{
			_0002_200B_2001 obj = this._0002(i);
			if (obj._0002 == _0002._0002 && obj._0003 == _0002._0003)
			{
				return true;
			}
		}
		return false;
	}

	public _0002_200B_2001 _0002(int _0002)
	{
		Marshal.ThrowExceptionForHR(this.m__0002._000E_2009_2001_200A_2007_200B_0002(_0002, out var result));
		return result;
	}

	public _0003_200A_2001 _0002(int _0002)
	{
		_0002_200B_2001 obj = this._0002(_0002);
		Marshal.ThrowExceptionForHR(this.m__0002._000E_2009_2001_200A_2007_200B_0002(ref obj, out var result));
		return result;
	}
}
internal sealed class _0005_200B_2004 : _0003_200B_2004
{
	private new _0006_2000_2005._0006 m__0002;

	internal _0005_200B_2004(_0006_2000_2005._0005 _0002, IntPtr _0003, _0008_2000_2005 _0005, int _0008)
	{
		base._0002 = _0002;
		base._0005 = _0003;
		base._0006 = _0005;
		base._0008 = _0008;
		base._0003 = default(_0006_2000_2005._0008);
		base._0002();
	}

	protected override void _0003_200B_2004_200A_2007_200B_0002(IntPtr _0002)
	{
		this.m__0002 = (_0006_2000_2005._0006)Marshal.PtrToStructure(_0002, typeof(_0006_2000_2005._0006));
	}

	public new bool _0002()
	{
		_0002();
		return this.m__0002._0002 == 1;
	}

	public new void _0002(bool _0002)
	{
		this.m__0002._0002 = (_0002 ? 1 : 0);
		base._0003._000E = Marshal.AllocHGlobal(Marshal.SizeOf(this.m__0002));
		Marshal.StructureToPtr(this.m__0002, base._0003._000E, fDeleteOld: false);
		_0005_2001_2005._0002(_0006_2000_2005._0003(base._0005, ref base._0003, (_0008_2000_2005)0 | base._0006), _0003_2007_2009._0002(530485912));
		Marshal.FreeHGlobal(base._0003._000E);
	}
}
internal sealed class _0005_200B_2005 : IDisposable, _0003_200B_2005
{
	private sealed class _0002
	{
		public EventHandler<_0003_2003_2007> _0002;

		public _0005_200B_2005 _0003;

		public Exception _0005;

		internal void _0002(object _0002)
		{
			this._0002(_0003, new _0003_2003_2007(_0005));
		}
	}

	private _000E_2009_2005 m__0002;

	private _0008_2009 m__0003;

	private _0006_2007_2006 m__0005;

	private int m__0008;

	private byte[] m__0006;

	private _0003_200A_2005._0002 m__000E;

	private string m__000F;

	private readonly SynchronizationContext m__0002_2000;

	private bool _0003_2000;

	private EventHandler<_0003_2003_2007> _0005_2000;

	private EventHandler<_0002_200B_2005> _0008_2000;

	private int _0006_2000;

	private int _000E_2000;

	private int _000F_2000;

	private int _0002_2001;

	public _0005_200B_2005()
		: this(0)
	{
	}

	public _0005_200B_2005(string _0002)
	{
		this.m__0002_2000 = SynchronizationContext.Current;
		this._0002(_0002);
	}

	public _0005_200B_2005(int _0002)
	{
		this.m__0002_2000 = SynchronizationContext.Current;
		string[] array = _0005_200B_2005._0002();
		if (array.Length == 0)
		{
			throw new ArgumentException(_0003_2007_2009._0002(530490229));
		}
		if (_0002 < 0 || _0002 > array.Length)
		{
			throw new ArgumentException(string.Format(_0003_2007_2009._0002(530490174), array.Length));
		}
		this._0002(this.m__000F);
	}

	[SpecialName]
	[CompilerGenerated]
	public void _0003_200B_2005_200A_2007_200B_0002(EventHandler<_0003_2003_2007> _0002)
	{
		EventHandler<_0003_2003_2007> eventHandler = _0005_2000;
		EventHandler<_0003_2003_2007> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<_0003_2003_2007> value = (EventHandler<_0003_2003_2007>)Delegate.Combine(eventHandler2, _0002);
			eventHandler = Interlocked.CompareExchange(ref _0005_2000, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	[SpecialName]
	[CompilerGenerated]
	public void _0003_200B_2005_200A_2007_200B_0003(EventHandler<_0003_2003_2007> _0002)
	{
		EventHandler<_0003_2003_2007> eventHandler = _0005_2000;
		EventHandler<_0003_2003_2007> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<_0003_2003_2007> value = (EventHandler<_0003_2003_2007>)Delegate.Remove(eventHandler2, _0002);
			eventHandler = Interlocked.CompareExchange(ref _0005_2000, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	public void _0002(EventHandler<_0002_200B_2005> _0002)
	{
		EventHandler<_0002_200B_2005> eventHandler = _0008_2000;
		EventHandler<_0002_200B_2005> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<_0002_200B_2005> value = (EventHandler<_0002_200B_2005>)Delegate.Combine(eventHandler2, _0002);
			eventHandler = Interlocked.CompareExchange(ref _0008_2000, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	public void _0003(EventHandler<_0002_200B_2005> _0002)
	{
		EventHandler<_0002_200B_2005> eventHandler = _0008_2000;
		EventHandler<_0002_200B_2005> eventHandler2;
		do
		{
			eventHandler2 = eventHandler;
			EventHandler<_0002_200B_2005> value = (EventHandler<_0002_200B_2005>)Delegate.Remove(eventHandler2, _0002);
			eventHandler = Interlocked.CompareExchange(ref _0008_2000, value, eventHandler2);
		}
		while ((object)eventHandler != eventHandler2);
	}

	~_0005_200B_2005()
	{
		Dispose();
	}

	public void Dispose()
	{
		if (this.m__0002 != null)
		{
			if (this.m__0005 != 0)
			{
				this.m__0002._0003();
			}
			this.m__0002._0008();
			this.m__0002 = null;
		}
	}

	public static string[] _0002()
	{
		return _0008_2009_2005._0002();
	}

	public static bool _0002()
	{
		return _0005_200B_2005._0002().Length != 0;
	}

	private void _0002(string _0002)
	{
		this.m__000F = _0002;
		_0008_2009_2005 obj = _0008_2009_2005._0002(_0002);
		this.m__0002 = new _000E_2009_2005(obj);
		_0005(0);
	}

	public void _0002()
	{
		this.m__0002._0005();
	}

	public void _0003_200B_2005_200A_2007_200B_0002()
	{
		if (this.m__0005 != (_0006_2007_2006)1)
		{
			this.m__0005 = (_0006_2007_2006)1;
			this.m__0002._0002();
		}
	}

	public void _0003_200B_2005_200A_2007_200B_0003()
	{
		this.m__0005 = (_0006_2007_2006)0;
		this.m__0002._0003();
		_0002((Exception)null);
	}

	public void _0003_200B_2005_200A_2007_200B_0005()
	{
		this.m__0005 = (_0006_2007_2006)2;
		this.m__0002._0003();
	}

	public void _0003_200B_2005_200A_2007_200B_0002(_0008_2009 _0002)
	{
		this._0002(_0002, 0, -1);
	}

	public void _0002(_0008_2009 _0002, int _0003, int _0005)
	{
		if (_0003_2000)
		{
			throw new InvalidOperationException(_0003_2007_2009._0002(530490596));
		}
		_0003_2000 = true;
		int num = _0002?._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0003() ?? _0005;
		if (_0002 != null)
		{
			this.m__0003 = _0002;
			this._0002(_0002._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0002());
			this.m__000E = _0003_200A_2005._0002(_0002._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008(), this.m__0002._0002()._0006_2000[0]._0006);
		}
		else
		{
			this._0002(0);
		}
		if (!this.m__0002._0002((double)num))
		{
			throw new ArgumentException(_0003_2007_2009._0002(530490546));
		}
		if (this.m__0002._0002()._0005_2000 != (double)num)
		{
			this.m__0002._0002((double)num);
		}
		this.m__0002._0002(this._0002);
		this._0003(_0003);
		this.m__0008 = this.m__0002._0002(this._0003(), this._0005(), _0005: false);
		this.m__0002._0002(_000F(), _0002_2000());
		if (_0002 != null)
		{
			this.m__0006 = new byte[this.m__0008 * this._0003() * _0002._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0006() / 8];
		}
	}

	private unsafe void _0002(IntPtr[] _0002, IntPtr[] _0003)
	{
		if (_0005() > 0)
		{
			EventHandler<_0002_200B_2005> eventHandler = _0008_2000;
			if (eventHandler != null)
			{
				_0002_200B_2005 obj = new _0002_200B_2005(_0002, _0003, this.m__0008, this.m__0002._0002()._0008_2000[0]._0006);
				eventHandler(this, obj);
				if (obj._0002())
				{
					return;
				}
			}
		}
		if (this._0003() > 0)
		{
			int num = this.m__0003.Read(this.m__0006, 0, this.m__0006.Length);
			_ = this.m__0006.LongLength;
			fixed (byte* ptr = &this.m__0006[0])
			{
				void* value = ptr;
				this.m__000E(new IntPtr(value), _0003, this._0003(), this.m__0008);
			}
			if (num == 0)
			{
				_0003_200B_2005_200A_2007_200B_0003();
			}
		}
	}

	public int _0002()
	{
		this.m__0002._0002()._0002(out int _, out int result);
		return result;
	}

	[SpecialName]
	public _0006_2007_2006 _0003_200B_2005_200A_2007_200B_0002()
	{
		return this.m__0005;
	}

	public string _0002()
	{
		return this.m__000F;
	}

	public int _0003()
	{
		return _0006_2000;
	}

	private void _0002(int _0002)
	{
		_0006_2000 = _0002;
	}

	public int _0005()
	{
		return _000E_2000;
	}

	private void _0003(int _0002)
	{
		_000E_2000 = _0002;
	}

	public int _0008()
	{
		return this.m__0002._0002()._0003;
	}

	public int _0006()
	{
		return this.m__0002._0002()._0005;
	}

	public int _000E()
	{
		if (!_0003_2000)
		{
			throw new Exception(_0003_2007_2009._0002(530490448));
		}
		return this.m__0008;
	}

	public int _000F()
	{
		return _000F_2000;
	}

	public void _0005(int _0002)
	{
		_000F_2000 = _0002;
	}

	public int _0002_2000()
	{
		return _0002_2001;
	}

	public void _0008(int _0002)
	{
		_0002_2001 = _0002;
	}

	[SpecialName]
	public float _0003_200B_2005_200A_2007_200B_0002()
	{
		return 1f;
	}

	[SpecialName]
	public void _0003_200B_2005_200A_2007_200B_0002(float _0002)
	{
		if (_0002 != 1f)
		{
			throw new InvalidOperationException(_0003_2007_2009._0002(530490392));
		}
	}

	private void _0002(Exception _0002)
	{
		_0002 obj = new _0002();
		obj._0003 = this;
		obj._0005 = _0002;
		obj._0002 = _0005_2000;
		if (obj._0002 != null)
		{
			if (this.m__0002_2000 == null)
			{
				obj._0002(this, new _0003_2003_2007(obj._0005));
			}
			else
			{
				this.m__0002_2000.Post(obj._0002, null);
			}
		}
	}

	public string _0002(int _0002)
	{
		if (_0002 <= _0008())
		{
			return this.m__0002._0002()._0008_2000[_0002]._000E;
		}
		return string.Empty;
	}

	public string _0003(int _0002)
	{
		if (_0002 <= _0006())
		{
			return this.m__0002._0002()._0006_2000[_0002]._000E;
		}
		return string.Empty;
	}
}
internal sealed class _0005_200B_2006 : _000E_200A_2006
{
	public _0005_200B_2006(_0008_2009 _0002)
		: base(_0002)
	{
	}

	public override int _0008_200B_2005_200A_2007_200B_0002_2008_2003_2008_200A_200B_2003_2009_2003_2002_2001_2002_2006_2003_2007_2004_2004_2008_2000_200A_2002_200B_200B_2007_2004(float[] _0002, int _0003, int _0005)
	{
		base._0002(_0005);
		int num = base._0002.Read(base._0005, 0, _0005);
		int num2 = _0003;
		for (int i = 0; i < num; i++)
		{
			_0002[num2++] = (float)(int)base._0005[i] / 128f - 1f;
		}
		return num;
	}
}
[StructLayout(LayoutKind.Explicit)]
internal struct _0005_200B_2007
{
	[FieldOffset(0)]
	public uint _0002;

	[FieldOffset(4)]
	public int _0003;

	[FieldOffset(8)]
	public int _0005;

	[FieldOffset(12)]
	public ushort _0008;

	[FieldOffset(14)]
	public ushort _0006;

	[FieldOffset(16)]
	public _0006_200B_2007 _000E;

	[FieldOffset(20)]
	public uint _000F;

	[FieldOffset(24)]
	public int _0002_2000;

	[FieldOffset(28)]
	public int _0003_2000;

	[FieldOffset(32)]
	public uint _0005_2000;

	[FieldOffset(36)]
	public uint _0008_2000;

	[FieldOffset(40)]
	public uint _0006_2000;

	[FieldOffset(44)]
	public uint _000E_2000;

	[FieldOffset(48)]
	public uint _000F_2000;

	[FieldOffset(52)]
	public uint _0002_2001;

	[FieldOffset(56)]
	public uint _0003_2001;

	[FieldOffset(60)]
	public _0005_2000_2008 _0005_2001;

	[FieldOffset(96)]
	public uint _0008_2001;

	[FieldOffset(100)]
	public uint _0006_2001;

	[FieldOffset(104)]
	public uint _000E_2001;

	[FieldOffset(108)]
	public uint _000F_2001;

	[FieldOffset(112)]
	public uint _0002_2002;

	[FieldOffset(116)]
	public uint _0003_2002;

	[FieldOffset(120)]
	public uint _0005_2002;

	public _0005_200B_2007(int _0002, int _0003, ushort _0005)
	{
		this._0002 = (uint)Marshal.SizeOf(typeof(_0005_200B_2007));
		_0008 = 1;
		_000E = (_0006_200B_2007)0;
		this._0003 = _0002;
		this._0005 = _0003;
		_0006 = _0005;
		_000F = (uint)(_0002 * _0003 * (_0005 >> 3));
		_0002_2000 = 0;
		_0003_2000 = 0;
		_0005_2000 = 0u;
		_0008_2000 = 0u;
		_0006_2000 = 16711680u;
		_000E_2000 = 65280u;
		_000F_2000 = 255u;
		_0002_2001 = 4278190080u;
		_0003_2001 = 1934772034u;
		_0005_2001 = default(_0005_2000_2008);
		_0005_2001._0005 = new _0003_2000_2008(0u);
		_0005_2001._0003 = new _0003_2000_2008(0u);
		_0005_2001._0002 = new _0003_2000_2008(0u);
		_0008_2001 = 0u;
		_0006_2001 = 0u;
		_000E_2001 = 0u;
		_000F_2001 = 4u;
		_0002_2002 = 0u;
		_0003_2002 = 0u;
		_0005_2002 = 0u;
	}

	public uint _0002()
	{
		if (_000E == (_0006_200B_2007)3)
		{
			return this._0002 + 12;
		}
		return this._0002;
	}
}
internal delegate void _0005_200B_2008(IntPtr _0002, uint _0003, IntPtr _0005, int _0008, int _0006, uint _000E, uint _000F);
[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 1)]
internal struct _0006_200B
{
	[MarshalAs(UnmanagedType.I4)]
	public int _0002;

	[MarshalAs(UnmanagedType.I4)]
	public int _0003;

	[MarshalAs(UnmanagedType.I4)]
	public int _0005;

	[MarshalAs(UnmanagedType.I4)]
	public int _0008;

	[MarshalAs(UnmanagedType.I2)]
	public short _0006;

	[MarshalAs(UnmanagedType.I2)]
	public short _000E;

	[MarshalAs(UnmanagedType.I4)]
	public int _000F;

	[MarshalAs(UnmanagedType.I4)]
	public int _0002_2000;

	[MarshalAs(UnmanagedType.I4)]
	public int _0003_2000;

	[MarshalAs(UnmanagedType.I4)]
	public int _0005_2000;

	[MarshalAs(UnmanagedType.I4)]
	public int _0008_2000;

	[MarshalAs(UnmanagedType.I4)]
	public int _0006_2000;

	[MarshalAs(UnmanagedType.I4)]
	public int _000E_2000;

	[MarshalAs(UnmanagedType.I4)]
	public int _000F_2000;

	[MarshalAs(UnmanagedType.Struct)]
	public _0006_2007_2000 _0002_2001;

	[MarshalAs(UnmanagedType.I4)]
	public int _0003_2001;

	[MarshalAs(UnmanagedType.I4)]
	public int _0005_2001;

	[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
	public string _0008_2001;
}
internal enum _0006_200B_2000 : uint
{

}
internal enum _0006_200B_2001
{

}
internal sealed class _0006_200B_2004 : _0003_200B_2004
{
	internal _0006_200B_2004(_0006_2000_2005._0005 _0002, IntPtr _0003, _0008_2000_2005 _0005, int _0008)
	{
		base._0002 = _0002;
		base._0005 = _0003;
		base._0006 = _0005;
		base._0008 = _0008;
		base._0003 = default(_0006_2000_2005._0008);
		base._0002();
	}

	protected override void _0003_200B_2004_200A_2007_200B_0002(IntPtr _0002)
	{
	}
}
internal sealed class _0006_200B_2005 : _0008_2008_2005, _0008_200B_2005
{
	private _0008_2008_2005 m__0002;

	private readonly _0008_200B_2006 m__0003;

	private readonly int _0005;

	private readonly int _0008;

	private readonly long _0006;

	private readonly object _000E;

	private readonly string _000F;

	public override long Length => _0006;

	public override long Position
	{
		get
		{
			return _0002(this.m__0002.Position);
		}
		set
		{
			lock (_000E)
			{
				this.m__0002.Position = _0003(value);
			}
		}
	}

	public _0006_200B_2005(string _0002)
	{
		_000E = new object();
		_000F = _0002;
		this._0002(_0002);
		_0008 = this.m__0002._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0006() / 8 * this.m__0002._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0002();
		this.m__0003 = new _0008_200B_2006(this.m__0002, _0003: false);
		_0005 = 4 * this.m__0003._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0002();
		_0006 = this._0002(this.m__0002.Length);
	}

	private void _0002(string _0002)
	{
		if (_0002.EndsWith(_0003_2007_2009._0002(530490847), StringComparison.OrdinalIgnoreCase))
		{
			this.m__0002 = new _0006_2003_2006(_0002);
			if (this.m__0002._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0002() != _000F_2005_2007.Pcm && this.m__0002._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0002() != _000F_2005_2007.IeeeFloat)
			{
				this.m__0002 = _0006_2005_2007._0002(this.m__0002);
				this.m__0002 = new _000E_200B_2005(this.m__0002);
			}
		}
		else if (_0002.EndsWith(_0003_2007_2009._0002(530498113), StringComparison.OrdinalIgnoreCase))
		{
			this.m__0002 = new _0003_2006_2006(_0002);
		}
		else if (_0002.EndsWith(_0003_2007_2009._0002(530490836)))
		{
			this.m__0002 = new _0006_2008_2005(_0002);
		}
		else
		{
			this.m__0002 = new _0008_2005_2006(_0002);
		}
	}

	public string _0003_200A_2007_2004_2004_2005_2008_2008_2009_2004_2003()
	{
		return _000F;
	}

	[SpecialName]
	public override _0003_2008_2005 _0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()
	{
		return this.m__0003._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008();
	}

	public override int Read(byte[] _0002, int _0003, int _0005)
	{
		_0008_2004_2007 obj = new _0008_2004_2007(_0002);
		int num = _0005 / 4;
		return _0008_200B_2005_200A_2007_200B_0002_2008_2003_2008_200A_200B_2003_2009_2003_2002_2001_2002_2006_2003_2007_2004_2004_2008_2000_200A_2002_200B_200B_2007_2004(obj._000E_2004_2006_200A_2007_200B_0002(), _0003 / 4, num) * 4;
	}

	public int _0008_200B_2005_200A_2007_200B_0002_2008_2003_2008_200A_200B_2003_2009_2003_2002_2001_2002_2006_2003_2007_2004_2004_2008_2000_200A_2002_200B_200B_2007_2004(float[] _0002, int _0003, int _0005)
	{
		lock (_000E)
		{
			return this.m__0003._0008_200B_2005_200A_2007_200B_0002_2008_2003_2008_200A_200B_2003_2009_2003_2002_2001_2002_2006_2003_2007_2004_2004_2008_2000_200A_2002_200B_200B_2007_2004(_0002, _0003, _0005);
		}
	}

	public float _000E_2009_2000_2005_2000_2008_2000_2005_200A_2004_2002_2007_2006_2009_2003_2005_2005_200B_2001()
	{
		return this.m__0003._0002();
	}

	public void _0003_2000_2001_2006_2007_200A_2002_2006_2006_2000_2004_2003_2002_2005_2008_2003(float _0002)
	{
		this.m__0003._0002(_0002);
	}

	private long _0002(long _0002)
	{
		return _0005 * (_0002 / _0008);
	}

	private long _0003(long _0002)
	{
		return _0008 * (_0002 / _0005);
	}

	protected override void Dispose(bool _0002)
	{
		if (_0002 && this.m__0002 != null)
		{
			this.m__0002.Dispose();
			this.m__0002 = null;
		}
		base.Dispose(_0002);
	}
}
internal static class _0006_200B_2006
{
	public static _0008_200B_2005 _0002(_0008_2009 _0002)
	{
		if (_0002._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0002() == _000F_2005_2007.Pcm)
		{
			if (_0002._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0006() == 8)
			{
				return new _0005_200B_2006(_0002);
			}
			if (_0002._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0006() == 16)
			{
				return new _000F_200A_2006(_0002);
			}
			if (_0002._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0006() == 24)
			{
				return new _0002_200B_2006(_0002);
			}
			if (_0002._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0006() == 32)
			{
				return new _0003_200B_2006(_0002);
			}
			throw new InvalidOperationException(_0003_2007_2009._0002(530494491));
		}
		if (_0002._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0002() == _000F_2005_2007.IeeeFloat)
		{
			if (_0002._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0006() == 64)
			{
				return new _0008_2002_2007(_0002);
			}
			return new _0005_2002_2007(_0002);
		}
		throw new ArgumentException(_0003_2007_2009._0002(530494527));
	}
}
internal enum _0006_200B_2007
{

}
internal static class _0006_200B_2008
{
	public static IEnumerable<_0005_2004_2008> _0002()
	{
		return _0008_200B_2008._0003().Cast<_0005_2004_2008>();
	}

	public static IEnumerable<_0005_2004_2008> _0002(string _0002)
	{
		return _0008_200B_2008._0002(_0002).Cast<_0005_2004_2008>();
	}

	public static _0005_2004_2008 _0002()
	{
		return _0008_200B_2008._0003();
	}

	public static _0005_2004_2008 _0003()
	{
		return _0008_200B_2008._0002();
	}
}
[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal struct _0008_200B
{
	[MarshalAs(UnmanagedType.I4)]
	public int _0002;

	[MarshalAs(UnmanagedType.I4)]
	public int _0003;

	[MarshalAs(UnmanagedType.I4)]
	public int _0005;

	[MarshalAs(UnmanagedType.I4)]
	public int _0008;

	[MarshalAs(UnmanagedType.I4)]
	public int _0006;

	[MarshalAs(UnmanagedType.I4)]
	public int _000E;

	[MarshalAs(UnmanagedType.I4)]
	public int _000F;

	[MarshalAs(UnmanagedType.I4)]
	public int _0002_2000;

	[MarshalAs(UnmanagedType.I4)]
	public int _0003_2000;

	[MarshalAs(UnmanagedType.I4)]
	public int _0005_2000;

	[MarshalAs(UnmanagedType.I4)]
	public int _0008_2000;
}
internal enum _0008_200B_2000 : uint
{

}
internal sealed class _0008_200B_2001
{
	internal _0002_200B_2001 _0002;

	internal _0003_200A_2001 _0003;

	internal _0008_200B_2001(_0002_200B_2001 _0002, _0003_200A_2001 _0003)
	{
		this._0002 = _0002;
		this._0003 = _0003;
	}

	public _0002_200B_2001 _0002()
	{
		return this._0002;
	}

	public object _0002()
	{
		return _0003._0002();
	}
}
internal sealed class _0008_200B_2004 : _0003_200B_2004
{
	internal _0008_200B_2004(_0006_2000_2005._0005 _0002, IntPtr _0003, _0008_2000_2005 _0005, int _0008)
	{
		base._0002 = _0002;
		base._0005 = _0003;
		base._0006 = _0005;
		base._0008 = _0008;
		base._0003 = default(_0006_2000_2005._0008);
		base._0002();
	}

	protected override void _0003_200B_2004_200A_2007_200B_0002(IntPtr _0002)
	{
	}
}
internal interface _0008_200B_2005
{
	_0003_2008_2005 _0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008();

	int _0008_200B_2005_200A_2007_200B_0002_2008_2003_2008_200A_200B_2003_2009_2003_2002_2001_2002_2006_2003_2007_2004_2004_2008_2000_200A_2002_200B_200B_2007_2004(float[] _0002, int _0003, int _0005);
}
internal sealed class _0008_200B_2006 : _0008_200B_2005
{
	private readonly _0003_2002_2007 m__0002;

	private readonly _0003_2009_2006 m__0003;

	private readonly _0003_2008_2005 _0005;

	public _0008_200B_2006(_0008_2009 _0002)
		: this(_0002, _0003: false)
	{
	}

	public _0008_200B_2006(_0008_2009 _0002, bool _0003)
	{
		_0008_200B_2005 obj = _0006_200B_2006._0002(_0002);
		if (obj._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0002() == 1 && _0003)
		{
			obj = new _0002_200A_2006(obj);
		}
		_0005 = obj._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008();
		this.m__0003 = new _0003_2009_2006(obj);
		this.m__0002 = new _0003_2002_2007(this.m__0003);
	}

	public int _0008_200B_2005_200A_2007_200B_0002_2008_2003_2008_200A_200B_2003_2009_2003_2002_2001_2002_2006_2003_2007_2004_2004_2008_2000_200A_2002_200B_200B_2007_2004(float[] _0002, int _0003, int _0005)
	{
		return this.m__0002._0008_200B_2005_200A_2007_200B_0002_2008_2003_2008_200A_200B_2003_2009_2003_2002_2001_2002_2006_2003_2007_2004_2004_2008_2000_200A_2002_200B_200B_2007_2004(_0002, _0003, _0005);
	}

	[SpecialName]
	public _0003_2008_2005 _0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()
	{
		return _0005;
	}

	public float _0002()
	{
		return this.m__0002._0002();
	}

	public void _0002(float _0002)
	{
		this.m__0002._0002(_0002);
	}

	public void _0002(EventHandler<_0002_2002_2007> _0002)
	{
		this.m__0003._0002(_0002);
	}

	public void _0003(EventHandler<_0002_2002_2007> _0002)
	{
		this.m__0003._0003(_0002);
	}
}
internal struct _0008_200B_2007
{
	public uint _0002;

	public int _0003;

	public int _0005;

	public ushort _0008;

	public ushort _0006;

	public uint _000E;

	public uint _000F;

	public int _0002_2000;

	public int _0003_2000;

	public ushort _0005_2000;

	public ushort _0008_2000;

	public ushort _0006_2000;

	public ushort _000E_2000;

	public ushort _000F_2000;

	public ushort _0002_2001;

	public ushort _0003_2001;

	public IntPtr _0005_2001;

	public ushort _0008_2001;

	public ushort _0006_2001;

	public ushort _000E_2001;

	public ushort _000F_2001;

	public ushort _0002_2002;

	public ushort _0003_2002;

	public ushort _0005_2002;
}
internal sealed class _0008_200B_2008 : _0005_2004_2008
{
	[Serializable]
	private sealed class _0002
	{
		public static readonly _0002 _0002 = new _0002();

		public static Func<_0008_200B_2008, bool> _0003;

		internal bool _0002(_0008_200B_2008 _0002)
		{
			if (_0002._0006())
			{
				return !string.IsNullOrWhiteSpace(_0002._0003());
			}
			return false;
		}
	}

	private sealed class _0003
	{
		public List<_0008_200B_2008> _0002;

		internal bool _0002(IntPtr _0002, IntPtr _0003)
		{
			_0008_200B_2008 item = new _0008_200B_2008(_0002);
			this._0002.Add(item);
			return true;
		}
	}

	private sealed class _0005
	{
		public List<_0008_200B_2008> _0002;

		internal bool _0002(IntPtr _0002, IntPtr _0003)
		{
			_0008_200B_2008 item = new _0008_200B_2008(_0002);
			this._0002.Add(item);
			return true;
		}
	}

	private sealed class _0006 : IDisposable, IEnumerator, IEnumerable, IEnumerable<_0008_200B_2008>, IEnumerator<_0008_200B_2008>
	{
		private int _0002;

		private _0008_200B_2008 m__0003;

		private int _0005;

		private IEnumerator<_0008_200B_2008> _0008;

		[DebuggerHidden]
		public _0006(int _0002)
		{
			this._0002 = _0002;
			_0005 = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		private void _0006_200A_2007_200B_0002()
		{
			int num = _0002;
			if (num == -3 || num == 1)
			{
				try
				{
				}
				finally
				{
					_0003();
				}
			}
			_0008 = null;
			_0002 = -2;
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			this._0006_200A_2007_200B_0002();
		}

		private bool MoveNext()
		{
			try
			{
				switch (_0002)
				{
				default:
					return false;
				case 0:
					_0002 = -1;
					_0008 = _0008_200B_2008._0002().Where(_0008_200B_2008._0002._0002._0002).GetEnumerator();
					_0002 = -3;
					break;
				case 1:
					_0002 = -3;
					break;
				}
				while (_0008.MoveNext())
				{
					_0008_200B_2008 current = _0008.Current;
					IntPtr intPtr = current._0003();
					if ((_0005_2006_2008._0002(intPtr, -20) & (_0003_2000_2009)262144u) == (_0003_2000_2009)262144u || (!(_0005_2006_2008._0002(intPtr, (_000E_2002_2008)4u) != IntPtr.Zero) && (_0005_2006_2008._0002(intPtr, -20) & (_0003_2000_2009)128u) != (_0003_2000_2009)128u && (_0005_2006_2008._0002(intPtr, -16) & (_0003_2000_2009)1073741824u) != (_0003_2000_2009)1073741824u))
					{
						_0005_2006_2008._0002(intPtr, 14, out bool flag, Marshal.SizeOf<bool>());
						if (!flag)
						{
							this.m__0003 = current;
							_0002 = 1;
							return true;
						}
					}
				}
				_0003();
				_0008 = null;
				return false;
			}
			catch
			{
				//try-fault
				_0006_200A_2007_200B_0002();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _0003()
		{
			_0002 = -1;
			if (_0008 != null)
			{
				_0008.Dispose();
			}
		}

		[DebuggerHidden]
		private _0008_200B_2008 _0006_200A_2007_200B_0002()
		{
			return this.m__0003;
		}

		_0008_200B_2008 IEnumerator<_0008_200B_2008>.get_Current()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			return this._0006_200A_2007_200B_0002();
		}

		[DebuggerHidden]
		private void _0006_200A_2007_200B_0005()
		{
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			this._0006_200A_2007_200B_0005();
		}

		[DebuggerHidden]
		private object _0006_200A_2007_200B_0002()
		{
			return this.m__0003;
		}

		object IEnumerator.get_Current()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			return this._0006_200A_2007_200B_0002();
		}

		[DebuggerHidden]
		private IEnumerator<_0008_200B_2008> _0006_200A_2007_200B_0002()
		{
			if (_0002 == -2 && _0005 == Environment.CurrentManagedThreadId)
			{
				_0002 = 0;
				return this;
			}
			return new _0006(0);
		}

		IEnumerator<_0008_200B_2008> IEnumerable<_0008_200B_2008>.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			return this._0006_200A_2007_200B_0002();
		}

		[DebuggerHidden]
		private IEnumerator _0006_200A_2007_200B_0002()
		{
			return _0006_200A_2007_200B_0002();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			return this._0006_200A_2007_200B_0002();
		}
	}

	private sealed class _0008
	{
		public string _0002;

		internal bool _0002(_0008_200B_2008 _0002)
		{
			return _0002._0005().Equals(this._0002, StringComparison.OrdinalIgnoreCase);
		}
	}

	private readonly IntPtr m__0002;

	private static readonly _0008_200B_2008 m__0003 = new _0008_200B_2008(_0005_2006_2008._0003());

	internal _0008_200B_2008(IntPtr _0002)
	{
		if (!_0005_2006_2008._0008(_0002))
		{
			throw new ArgumentException(_0003_2007_2009._0002(530503511), _0003_2007_2009._0002(530464945));
		}
		this.m__0002 = _0002;
	}

	private bool _0008_200B_2008_200A_2007_200B_0002()
	{
		return _0008();
	}

	bool _0005_2004_2008._0005_2004_2008_200A_2007_200B_0002()
	{
		//ILSpy generated this explicit interface implementation from .override directive in ​   ​
		return this._0008_200B_2008_200A_2007_200B_0002();
	}

	private bool _0008_200B_2008_200A_2007_200B_0003()
	{
		return _0006();
	}

	bool _0005_2004_2008._0005_2004_2008_200A_2007_200B_0003()
	{
		//ILSpy generated this explicit interface implementation from .override directive in ​   ​
		return this._0008_200B_2008_200A_2007_200B_0003();
	}

	private bool _0008_200B_2008_200A_2007_200B_0005()
	{
		return _000E();
	}

	bool _0005_2004_2008._0005_2004_2008_200A_2007_200B_0005()
	{
		//ILSpy generated this explicit interface implementation from .override directive in ​   ​
		return this._0008_200B_2008_200A_2007_200B_0005();
	}

	private IntPtr _0008_200B_2008_200A_2007_200B_0002()
	{
		return this._0003();
	}

	IntPtr _0005_2004_2008._0005_2004_2008_200A_2007_200B_0002()
	{
		//ILSpy generated this explicit interface implementation from .override directive in ​   ​
		return this._0008_200B_2008_200A_2007_200B_0002();
	}

	private string _0008_200B_2008_200A_2007_200B_0002()
	{
		return this._0003();
	}

	string _0005_2004_2008._0005_2004_2008_200A_2007_200B_0002()
	{
		//ILSpy generated this explicit interface implementation from .override directive in ​   ​
		return this._0008_200B_2008_200A_2007_200B_0002();
	}

	private Rectangle _0008_200B_2008_200A_2007_200B_0002()
	{
		return this._0003();
	}

	Rectangle _0005_2004_2008._0005_2004_2008_200A_2007_200B_0002()
	{
		//ILSpy generated this explicit interface implementation from .override directive in ​   ​
		return this._0008_200B_2008_200A_2007_200B_0002();
	}

	private uint _0008_200B_2008_200A_2007_200B_0002()
	{
		return this._0003();
	}

	uint _0005_2004_2008._0005_2004_2008_200A_2007_200B_0002()
	{
		//ILSpy generated this explicit interface implementation from .override directive in ​   ​
		return this._0008_200B_2008_200A_2007_200B_0002();
	}

	internal bool _0008()
	{
		return _0005_2006_2008._0008(this._0003());
	}

	internal bool _0006()
	{
		return _0005_2006_2008._0006(this._0003());
	}

	internal bool _000E()
	{
		return _0005_2006_2008._000F(this._0003());
	}

	internal IntPtr _0003()
	{
		return this.m__0002;
	}

	internal string _0003()
	{
		StringBuilder stringBuilder = new StringBuilder(_0005_2006_2008._0002(this._0003()) + 1);
		_0005_2006_2008._0003(this._0003(), stringBuilder, stringBuilder.Capacity);
		return stringBuilder.ToString();
	}

	internal uint _0003()
	{
		_0005_2006_2008._0002(this._0003(), out uint result);
		return result;
	}

	internal string _0005()
	{
		uint num = this._0003();
		if (num == 0)
		{
			return string.Empty;
		}
		try
		{
			using Process process = Process.GetProcessById((int)num);
			return process.ProcessName;
		}
		catch
		{
			return string.Empty;
		}
	}

	internal Rectangle _0003()
	{
		if (_0005_2006_2008._0002(this._0003(), 9, out _0003_2007_2008 obj, Marshal.SizeOf<_0003_2007_2008>()) != 0 && !_0005_2006_2008._0003(this._0003(), out obj))
		{
			return Rectangle.Empty;
		}
		return _0003_2006_2008._0002(obj);
	}

	internal static _0008_200B_2008 _0002()
	{
		return _0008_200B_2008.m__0003;
	}

	internal static _0008_200B_2008 _0003()
	{
		return new _0008_200B_2008(_0005_2006_2008._0005());
	}

	internal static IEnumerable<_0008_200B_2008> _0002()
	{
		_0003 obj = new _0003
		{
			_0002 = new List<_0008_200B_2008>()
		};
		_0005_2006_2008._0002(obj._0002, IntPtr.Zero);
		return obj._0002;
	}

	internal IEnumerable<_0008_200B_2008> _0002()
	{
		_0005 obj = new _0005();
		obj._0002 = new List<_0008_200B_2008>();
		_0005_2006_2008._0002(this._0003(), obj._0002, IntPtr.Zero);
		return obj._0002;
	}

	[IteratorStateMachine(typeof(_0006))]
	internal static IEnumerable<_0008_200B_2008> _0003()
	{
		return new _0006(-2);
	}

	public override string ToString()
	{
		return this._0003();
	}

	public override bool Equals(object _0002)
	{
		if (_0002 is _0008_200B_2008 obj)
		{
			return obj._0003() == this._0003();
		}
		return false;
	}

	public override int GetHashCode()
	{
		return this._0003().GetHashCode();
	}

	internal static IEnumerable<_0008_200B_2008> _0002(string _0002)
	{
		_0008 obj = new _0008();
		obj._0002 = _0002;
		return _0008_200B_2008._0003().Where(obj._0002).ToList();
	}

	public static bool operator ==(_0008_200B_2008 _0002, _0008_200B_2008 _0003)
	{
		IntPtr? intPtr = _0002?._0003();
		IntPtr? intPtr2 = _0003?._0003();
		if (intPtr.HasValue != intPtr2.HasValue)
		{
			return false;
		}
		if (!intPtr.HasValue)
		{
			return true;
		}
		return intPtr.GetValueOrDefault() == intPtr2.GetValueOrDefault();
	}

	public static bool operator !=(_0008_200B_2008 _0002, _0008_200B_2008 _0003)
	{
		return !(_0002 == _0003);
	}
}
internal enum _000E_200B
{

}
internal enum _000E_200B_2000 : uint
{

}
internal sealed class _000E_200B_2001
{
	private readonly _0006_2008_2001 m__0002;

	[IndexerName("\u0002")]
	public _0008_2004_2001 this[int _0002]
	{
		get
		{
			Marshal.ThrowExceptionForHR(this.m__0002._0006_2008_2001_200A_2007_200B_0002(_0002, out var obj));
			return new _0008_2004_2001(obj);
		}
	}

	internal _000E_200B_2001(_0006_2008_2001 _0002)
	{
		this.m__0002 = _0002;
	}

	public int _0002()
	{
		Marshal.ThrowExceptionForHR(this.m__0002._0006_2008_2001_200A_2007_200B_0002(out var result));
		return result;
	}
}
internal sealed class _000E_200B_2004
{
	private sealed class _0002 : IDisposable, IEnumerator, IEnumerable<_000E_2000_2005>, IEnumerator<_000E_2000_2005>, IEnumerable
	{
		private int m__0002;

		private _000E_2000_2005 _0003;

		private int _0005;

		public _000E_200B_2004 _0008;

		private int _0006;

		[DebuggerHidden]
		public _0002(int _0002)
		{
			this.m__0002 = _0002;
			_0005 = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		private void _0002_200A_2007_200B_0002()
		{
			m__0002 = -2;
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			this._0002_200A_2007_200B_0002();
		}

		private bool MoveNext()
		{
			int num = m__0002;
			_000E_200B_2004 obj = _0008;
			switch (num)
			{
			default:
				return false;
			case 0:
				m__0002 = -1;
				_0006 = 0;
				break;
			case 1:
				m__0002 = -1;
				_0006++;
				break;
			}
			if (_0006 < obj._0002())
			{
				_0003 = obj._0002(_0006);
				m__0002 = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		private _000E_2000_2005 _0002_200A_2007_200B_0002()
		{
			return _0003;
		}

		_000E_2000_2005 IEnumerator<_000E_2000_2005>.get_Current()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			return this._0002_200A_2007_200B_0002();
		}

		[DebuggerHidden]
		private void _0002_200A_2007_200B_0003()
		{
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			this._0002_200A_2007_200B_0003();
		}

		[DebuggerHidden]
		private object _0002_200A_2007_200B_0002()
		{
			return _0003;
		}

		object IEnumerator.get_Current()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			return this._0002_200A_2007_200B_0002();
		}

		[DebuggerHidden]
		private IEnumerator<_000E_2000_2005> _0002_200A_2007_200B_0002()
		{
			_0002 obj;
			if (m__0002 == -2 && _0005 == Environment.CurrentManagedThreadId)
			{
				m__0002 = 0;
				obj = this;
			}
			else
			{
				obj = new _0002(0);
				obj._0008 = _0008;
			}
			return obj;
		}

		IEnumerator<_000E_2000_2005> IEnumerable<_000E_2000_2005>.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			return this._0002_200A_2007_200B_0002();
		}

		[DebuggerHidden]
		private IEnumerator _0002_200A_2007_200B_0002()
		{
			return _0002_200A_2007_200B_0002();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			return this._0002_200A_2007_200B_0002();
		}
	}

	private sealed class _0003 : IDisposable, IEnumerator, IEnumerable<_000E_200B_2004>, IEnumerator<_000E_200B_2004>, IEnumerable
	{
		private int _0002;

		private _000E_200B_2004 m__0003;

		private int _0005;

		private int _0008;

		[DebuggerHidden]
		public _0003(int _0002)
		{
			this._0002 = _0002;
			_0005 = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		private void _0003_200A_2007_200B_0002()
		{
			_0002 = -2;
		}

		void IDisposable.Dispose()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			this._0003_200A_2007_200B_0002();
		}

		private bool MoveNext()
		{
			switch (_0002)
			{
			default:
				return false;
			case 0:
				_0002 = -1;
				_0008 = 0;
				break;
			case 1:
				_0002 = -1;
				_0008++;
				break;
			}
			if (_0008 < _000E_200B_2004._0002())
			{
				m__0003 = new _000E_200B_2004(_0008);
				_0002 = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		private _000E_200B_2004 _0003_200A_2007_200B_0002()
		{
			return m__0003;
		}

		_000E_200B_2004 IEnumerator<_000E_200B_2004>.get_Current()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			return this._0003_200A_2007_200B_0002();
		}

		[DebuggerHidden]
		private void _0003_200A_2007_200B_0003()
		{
			throw new NotSupportedException();
		}

		void IEnumerator.Reset()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			this._0003_200A_2007_200B_0003();
		}

		[DebuggerHidden]
		private object _0003_200A_2007_200B_0002()
		{
			return m__0003;
		}

		object IEnumerator.get_Current()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			return this._0003_200A_2007_200B_0002();
		}

		[DebuggerHidden]
		private IEnumerator<_000E_200B_2004> _0003_200A_2007_200B_0002()
		{
			if (_0002 == -2 && _0005 == Environment.CurrentManagedThreadId)
			{
				_0002 = 0;
				return this;
			}
			return new _0003(0);
		}

		IEnumerator<_000E_200B_2004> IEnumerable<_000E_200B_2004>.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			return this._0003_200A_2007_200B_0002();
		}

		[DebuggerHidden]
		private IEnumerator _0003_200A_2007_200B_0002()
		{
			return _0003_200A_2007_200B_0002();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			//ILSpy generated this explicit interface implementation from .override directive in   ​
			return this._0003_200A_2007_200B_0002();
		}
	}

	private _0006_2000_2005._0003 m__0002;

	private IntPtr m__0003;

	private _0008_2000_2005 _0005;

	public string Name => this.m__0002._0008;

	public _000E_200B_2004(int _0002)
	{
		if (_0002 < 0 || _0002 >= _000E_200B_2004._0002())
		{
			throw new ArgumentOutOfRangeException(_0003_2007_2009._0002(530485947));
		}
		this.m__0002 = default(_0006_2000_2005._0003);
		_0005_2001_2005._0002(_0006_2000_2005._0002((IntPtr)_0002, ref this.m__0002, Marshal.SizeOf(this.m__0002)), _0003_2007_2009._0002(530485837));
		this.m__0003 = (IntPtr)_0002;
		_0005 = (_0008_2000_2005)0;
	}

	public static int _0002()
	{
		return _0006_2000_2005._0002();
	}

	public int _0002()
	{
		return (int)this.m__0002._000E;
	}

	public _0002_2001_2004 _0002()
	{
		return (_0002_2001_2004)this.m__0002._0002;
	}

	public int _0003()
	{
		return this.m__0002._0003;
	}

	public _000E_2000_2005 _0002(int _0002)
	{
		if (_0002 < 0 || _0002 >= this._0002())
		{
			throw new ArgumentOutOfRangeException(_0003_2007_2009._0002(530485847));
		}
		return new _000E_2000_2005(this.m__0003, _0002, _0005);
	}

	[IteratorStateMachine(typeof(_0002))]
	public IEnumerable<_000E_2000_2005> _0002()
	{
		return new _0002(-2)
		{
			_0008 = this
		};
	}

	[IteratorStateMachine(typeof(_0003))]
	public static IEnumerable<_000E_200B_2004> _0002()
	{
		return new _0003(-2);
	}
}
internal sealed class _000E_200B_2005 : _0008_2008_2005
{
	private _0008_2008_2005 m__0002;

	private long _0003;

	private readonly _0002_2006_2005 _0005;

	private long _0008;

	private byte[] _0006;

	private readonly object _000E = new object();

	public override long Length => this.m__0002.Length;

	public override long Position
	{
		get
		{
			return _0003;
		}
		set
		{
			lock (_000E)
			{
				if (_0003 != value)
				{
					if (_0003 % _0008_2008_2005_200A_2007_200B_0002_2006_2003_2006_2004_2007_2000_200B_200A_200B_200B_200A_2003_2000_2005_2002_2003() != 0L)
					{
						throw new ArgumentException(_0003_2007_2009._0002(530490856));
					}
					long num = value - value % this.m__0002._0008_2008_2005_200A_2007_200B_0002_2006_2003_2006_2004_2007_2000_200B_200A_200B_200B_200A_2003_2000_2005_2002_2003();
					if (this.m__0002.Position != num)
					{
						this.m__0002.Position = num;
						_0005._0002();
						_0008 = this.m__0002.Position;
					}
					_0003 = value;
				}
			}
		}
	}

	public _000E_200B_2005(_0008_2008_2005 _0002)
	{
		this.m__0002 = _0002;
		_0005 = new _0002_2006_2005(_0002._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0005() * 4);
	}

	private byte[] _0002(int _0002)
	{
		if (_0006 == null || _0006.Length < _0002)
		{
			_0006 = new byte[_0002 * 2];
		}
		return _0006;
	}

	[SpecialName]
	public override int _0008_2008_2005_200A_2007_200B_0002_2006_2003_2006_2004_2007_2000_200B_200A_200B_200B_200A_2003_2000_2005_2002_2003()
	{
		return _0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0006() / 8 * _0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0002();
	}

	[SpecialName]
	public override _0003_2008_2005 _0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()
	{
		return this.m__0002._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008();
	}

	private long _0002()
	{
		return _0008 + _0005._0003();
	}

	protected override void Dispose(bool _0002)
	{
		if (_0002 && this.m__0002 != null)
		{
			this.m__0002.Dispose();
			this.m__0002 = null;
		}
		base.Dispose(_0002);
	}

	public override int Read(byte[] _0002, int _0003, int _0005)
	{
		lock (_000E)
		{
			while (this._0002() < this._0003 + _0005)
			{
				int num = _0005;
				if (num % this.m__0002._0008_2008_2005_200A_2007_200B_0002_2006_2003_2006_2004_2007_2000_200B_200A_200B_200B_200A_2003_2000_2005_2002_2003() != 0)
				{
					num = _0005 + this.m__0002._0008_2008_2005_200A_2007_200B_0002_2006_2003_2006_2004_2007_2000_200B_200A_200B_200B_200A_2003_2000_2005_2002_2003() - _0005 % this.m__0002._0008_2008_2005_200A_2007_200B_0002_2006_2003_2006_2004_2007_2000_200B_200A_200B_200B_200A_2003_2000_2005_2002_2003();
				}
				int num2 = this.m__0002.Read(this._0002(num), 0, num);
				this._0005._0002(this._0002(num), 0, num2);
				if (num2 == 0)
				{
					break;
				}
			}
			if (_0008 < this._0003)
			{
				this._0005._0002((int)(this._0003 - _0008));
				_0008 = this._0003;
			}
			int num3 = this._0005._0003(_0002, _0003, _0005);
			this._0003 += num3;
			_0008 = this._0003;
			return num3;
		}
	}
}
internal sealed class _000E_200B_2006 : EventArgs
{
	private _0008_200B_2005 m__0002;

	public _000E_200B_2006(_0008_200B_2005 _0002)
	{
		this._0002(_0002);
	}

	public _0008_200B_2005 _0002()
	{
		return this.m__0002;
	}

	private void _0002(_0008_200B_2005 _0002)
	{
		this.m__0002 = _0002;
	}
}
internal struct _000E_200B_2007
{
	public byte _0002;

	public byte _0003;

	public byte _0005;

	public byte _0008;
}
internal sealed class _000E_200B_2008
{
	private readonly IntPtr m__0002;

	public _000E_200B_2008(IntPtr _0002)
	{
		this.m__0002 = _0002;
	}

	public IntPtr _0002()
	{
		return this.m__0002;
	}

	public bool _0002()
	{
		return this._0002() != IntPtr.Zero;
	}

	public string _0002()
	{
		return _0005_2006_2008._0002(this._0002());
	}

	public string _0003()
	{
		return _0005_2006_2008._0003(this._0002());
	}

	public Process _0002()
	{
		return _0005_2006_2008._0002(this._0002());
	}

	public string _0005()
	{
		using Process process = this._0002();
		return process?.ProcessName;
	}

	public Rectangle _0002()
	{
		return _0005_2006_2008._0003(this._0002());
	}

	public _0003_2000_2009 _0002()
	{
		return _0005_2006_2008._0002(this._0002(), -16);
	}

	public Icon _0002()
	{
		return _0005_2006_2008._0005(this._0002());
	}

	public bool _0003()
	{
		return _0005_2006_2008._000F(this._0002());
	}

	public bool _0005()
	{
		return _0005_2006_2008._000E(this._0002());
	}

	public bool _0008()
	{
		if (_0005_2006_2008._0006(this._0002()))
		{
			return !_0006();
		}
		return false;
	}

	public bool _0006()
	{
		return _0005_2006_2008._000F_2000(this._0002());
	}

	public bool _000E()
	{
		return _0005_2006_2008._0005() == this._0002();
	}

	public void _0002()
	{
		if (this._0002())
		{
			_0005_2006_2008._0003_2000(this._0002());
		}
	}

	public void _0003()
	{
		if (this._0002())
		{
			_0005_2006_2008._0002(this._0002(), 9);
		}
	}

	public override string ToString()
	{
		return this._0002();
	}
}
[StructLayout(LayoutKind.Sequential, Pack = 2)]
internal struct _000F_200B
{
	public static readonly short _0002 = 19778;

	public short _0003;

	public int _0005;

	public short _0008;

	public short _0006;

	public int _000E;
}
internal enum _000F_200B_2000 : uint
{

}
internal sealed class _000F_200B_2001 : IDisposable
{
	private readonly _000F_2009_2001 m__0002;

	internal _000F_200B_2001(_000F_2009_2001 _0002)
	{
		this.m__0002 = _0002;
	}

	public void Dispose()
	{
		GC.SuppressFinalize(this);
	}

	~_000F_200B_2001()
	{
		Dispose();
	}

	public float _0002()
	{
		Marshal.ThrowExceptionForHR(this.m__0002._000F_2009_2001_200A_2007_200B_0002(out float result));
		return result;
	}

	public void _0002(float _0002)
	{
		if ((double)_0002 >= 0.0 && (double)_0002 <= 1.0)
		{
			Marshal.ThrowExceptionForHR(this.m__0002._000F_2009_2001_200A_2007_200B_0002(_0002, Guid.Empty));
		}
	}

	public bool _0002()
	{
		Marshal.ThrowExceptionForHR(this.m__0002._000F_2009_2001_200A_2007_200B_0002(out bool result));
		return result;
	}

	public void _0002(bool _0002)
	{
		Marshal.ThrowExceptionForHR(this.m__0002._000F_2009_2001_200A_2007_200B_0002(_0002, Guid.Empty));
	}
}
internal enum _000F_200B_2004
{

}
internal sealed class _000F_200B_2005 : _0008_2009
{
	private _0002_2006_2005 m__0002;

	private readonly _0003_2008_2005 m__0003;

	private bool _0005;

	private int _0008;

	private bool _0006;

	public _000F_200B_2005(_0003_2008_2005 _0002)
	{
		this.m__0003 = _0002;
		this._0002(_0002._0005() * 5);
		this._0002(_0002: true);
	}

	public bool _0002()
	{
		return _0005;
	}

	public void _0002(bool _0002)
	{
		_0005 = _0002;
	}

	public int _0002()
	{
		return _0008;
	}

	public void _0002(int _0002)
	{
		_0008 = _0002;
	}

	public TimeSpan _0002()
	{
		return TimeSpan.FromSeconds((double)this._0002() / (double)_0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0005());
	}

	public void _0002(TimeSpan _0002)
	{
		this._0002((int)(_0002.TotalSeconds * (double)_0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0005()));
	}

	public bool _0003()
	{
		return _0006;
	}

	public void _0003(bool _0002)
	{
		_0006 = _0002;
	}

	public int _0003()
	{
		if (this.m__0002 != null)
		{
			return this.m__0002._0003();
		}
		return 0;
	}

	public TimeSpan _0003()
	{
		return TimeSpan.FromSeconds((double)this._0003() / (double)_0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0005());
	}

	[SpecialName]
	public _0003_2008_2005 _0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()
	{
		return this.m__0003;
	}

	public void _0002(byte[] _0002, int _0003, int _0005)
	{
		if (this.m__0002 == null)
		{
			this.m__0002 = new _0002_2006_2005(this._0002());
		}
		if (this.m__0002._0002(_0002, _0003, _0005) < _0005 && !this._0003())
		{
			throw new InvalidOperationException(_0003_2007_2009._0002(530503085));
		}
	}

	public int Read(byte[] _0002, int _0003, int _0005)
	{
		int num = 0;
		if (this.m__0002 != null)
		{
			num = this.m__0002._0003(_0002, _0003, _0005);
		}
		if (this._0002() && num < _0005)
		{
			Array.Clear(_0002, _0003 + num, _0005 - num);
			num = _0005;
		}
		return num;
	}

	public void _0002()
	{
		if (this.m__0002 != null)
		{
			this.m__0002._0002();
		}
	}
}
internal sealed class _000F_200B_2006 : _0008_2009
{
	private readonly _0008_200B_2005 _0002;

	public _000F_200B_2006(_0008_200B_2005 _0002)
	{
		if (_0002._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()._0002() != _000F_2005_2007.IeeeFloat)
		{
			throw new ArgumentException(_0003_2007_2009._0002(530494941));
		}
		this._0002 = _0002;
	}

	public int Read(byte[] _0002, int _0003, int _0005)
	{
		int num = _0005 / 4;
		_0008_2004_2007 obj = new _0008_2004_2007(_0002);
		return this._0002._0008_200B_2005_200A_2007_200B_0002_2008_2003_2008_200A_200B_2003_2009_2003_2002_2001_2002_2006_2003_2007_2004_2004_2008_2000_200A_2002_200B_200B_2007_2004(obj._000E_2004_2006_200A_2007_200B_0002(), _0003 / 4, num) * 4;
	}

	[SpecialName]
	public _0003_2008_2005 _0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008()
	{
		return _0002._0008_200B_2005_200A_2007_200B_000F_2005_2004_2005_2004_2006_2009_2009_2003_2002_2007_200A_200A_2000_2006_2003_2007_2007_2001_2007_2006_2008();
	}
}
internal sealed class _000F_200B_2007
{
	private bool m__0002;

	private string m__0003;

	private string _0005;

	public bool _0002()
	{
		return this.m__0002;
	}

	public void _0002(bool _0002)
	{
		this.m__0002 = _0002;
	}

	public string _0002()
	{
		return this.m__0003;
	}

	public void _0002(string _0002)
	{
		this.m__0003 = _0002;
	}

	public string _0003()
	{
		return _0005;
	}

	public void _0003(string _0002)
	{
		_0005 = _0002;
	}
}
internal enum _000F_200B_2008 : uint
{

}
