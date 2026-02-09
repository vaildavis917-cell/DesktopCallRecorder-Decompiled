using System;

namespace AC;

[Serializable]
internal struct SSS
{
	public string CN;

	public string PI;

	public string PR;

	public string h;

	public bool _0002(SSS _0002)
	{
		if (h != _0002.h || PI != _0002.PI || PR != _0002.PR || CN != _0002.CN)
		{
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return _0003_2007_2009._0002(530500153) + CN + _0003_2007_2009._0002(530500559) + h + _0003_2007_2009._0002(530500548) + PI + _0003_2007_2009._0002(530500568) + PR;
	}
}
