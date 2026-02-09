using System;

namespace AC;

[Serializable]
internal struct AP
{
	public ActivationStatus Status { get; set; }

	public string As { get; set; }

	public string U { get; set; }

	public string Us { get; set; }

	public string E { get; set; }

	public string ES { get; set; }
}
