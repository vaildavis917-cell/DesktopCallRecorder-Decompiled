using System;

namespace AudioStreamer.Mp3;

[Serializable]
internal struct MP3
{
	public uint dwSampleRate;

	public byte byMode;

	public ushort wBitrate;

	public int bPrivate;

	public int bCRC;

	public int bCopyright;

	public int bOriginal;
}
