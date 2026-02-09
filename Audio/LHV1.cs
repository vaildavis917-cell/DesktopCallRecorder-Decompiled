using System;
using System.Runtime.InteropServices;

namespace AudioStreamer.Mp3;

[Serializable]
[StructLayout(LayoutKind.Sequential, Pack = 4, Size = 327)]
internal struct LHV1
{
	public uint dwStructVersion;

	public uint dwStructSize;

	public uint dwSampleRate;

	public uint dwReSampleRate;

	public MpegMode nMode;

	public uint dwBitrate;

	public uint dwMaxBitrate;

	public LAME_QUALITY_PRESET nPreset;

	public uint dwMpegVersion;

	public uint dwPsyModel;

	public uint dwEmphasis;

	public int bPrivate;

	public int bCRC;

	public int bCopyright;

	public int bOriginal;

	public int bWriteVBRHeader;

	public int bEnableVBR;

	public int nVBRQuality;

	public uint dwVbrAbr_bps;

	public VBRMETHOD nVbrMethod;

	public int bNoRes;

	public int bStrictIso;

	public ushort nQuality;

	public LHV1(_0002_2009 _0002, uint _0003)
	{
		if (_0002._0002 != 1)
		{
			throw new ArgumentOutOfRangeException(_0003_2007_2009._0002(530502809), _0003_2007_2009._0002(530502830));
		}
		if (_0002._000E != 16)
		{
			throw new ArgumentOutOfRangeException(_0003_2007_2009._0002(530502734), _0003_2007_2009._0002(530502723));
		}
		dwStructVersion = 1u;
		dwStructSize = (uint)Marshal.SizeOf(typeof(BE_CONFIG));
		switch (_0002._0005)
		{
		case 16000:
		case 22050:
		case 24000:
			dwMpegVersion = 0u;
			break;
		case 32000:
		case 44100:
		case 48000:
			dwMpegVersion = 1u;
			break;
		default:
			throw new ArgumentOutOfRangeException(_0003_2007_2009._0002(530502782), _0003_2007_2009._0002(530502771));
		}
		dwSampleRate = (uint)_0002._0005;
		dwReSampleRate = 0u;
		switch (_0002._0003)
		{
		case 1:
			nMode = MpegMode.MONO;
			break;
		case 2:
			nMode = MpegMode.STEREO;
			break;
		default:
			throw new ArgumentOutOfRangeException(_0003_2007_2009._0002(530502677), _0003_2007_2009._0002(530502698));
		}
		switch (_0003)
		{
		case 192u:
		case 224u:
		case 256u:
		case 320u:
			if (dwMpegVersion != 1)
			{
				throw new ArgumentOutOfRangeException(_0003_2007_2009._0002(530503113), _0003_2007_2009._0002(530503128));
			}
			break;
		case 8u:
		case 16u:
		case 24u:
		case 144u:
			if (dwMpegVersion != 0)
			{
				throw new ArgumentOutOfRangeException(_0003_2007_2009._0002(530503113), _0003_2007_2009._0002(530503128));
			}
			break;
		default:
			throw new ArgumentOutOfRangeException(_0003_2007_2009._0002(530503113), _0003_2007_2009._0002(530503048));
		case 32u:
		case 40u:
		case 48u:
		case 56u:
		case 64u:
		case 80u:
		case 96u:
		case 112u:
		case 128u:
		case 160u:
			break;
		}
		dwBitrate = _0003;
		nPreset = LAME_QUALITY_PRESET.LQP_NORMAL_QUALITY;
		dwPsyModel = 0u;
		dwEmphasis = 0u;
		bOriginal = 1;
		bWriteVBRHeader = 0;
		bNoRes = 0;
		bCopyright = 0;
		bCRC = 0;
		bEnableVBR = 0;
		bPrivate = 0;
		bStrictIso = 0;
		dwMaxBitrate = 0u;
		dwVbrAbr_bps = 0u;
		nQuality = 0;
		nVbrMethod = VBRMETHOD.VBR_METHOD_NONE;
		nVBRQuality = 0;
	}
}
