using System;
using System.Runtime.InteropServices;

namespace AudioStreamer.Mp3;

[Serializable]
[StructLayout(LayoutKind.Explicit)]
internal sealed class Format
{
	[FieldOffset(0)]
	public MP3 mp3;

	[FieldOffset(0)]
	public LHV1 lhv1;

	[FieldOffset(0)]
	public ACC acc;

	public Format(_0002_2009 _0002, uint _0003)
	{
		lhv1 = new LHV1(_0002, _0003);
	}
}
