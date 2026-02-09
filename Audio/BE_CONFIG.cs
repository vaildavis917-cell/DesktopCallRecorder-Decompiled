using System;
using System.Runtime.InteropServices;

namespace AudioStreamer.Mp3;

[Serializable]
[StructLayout(LayoutKind.Sequential)]
internal sealed class BE_CONFIG
{
	public uint dwConfig;

	public Format format;

	public BE_CONFIG(_0002_2009 _0002, uint _0003)
	{
		dwConfig = 256u;
		format = new Format(_0002, _0003);
	}

	public BE_CONFIG(_0002_2009 _0002)
		: this(_0002, 128u)
	{
	}
}
