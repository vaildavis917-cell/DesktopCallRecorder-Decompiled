using System;

namespace AudioStreamer.Mp3;

[Serializable]
internal struct ACC
{
	public uint dwSampleRate;

	public byte byMode;

	public ushort wBitrate;

	public byte byEncodingMethod;
}
