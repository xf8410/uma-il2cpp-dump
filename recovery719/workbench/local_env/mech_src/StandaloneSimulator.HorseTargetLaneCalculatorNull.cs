public sealed class HorseTargetLaneCalculatorNull : IHorseTargetLaneCalculator
{
	private bool <IsForceCheckNextLaneOneTime>k__BackingField;

	private readonly bool <IsUseExtraMove>k__BackingField;

	private readonly float <ExtraMoveLane>k__BackingField;

	private readonly IHorseRaceAI _ownerAI;

	[SpecialName]
	public float get_TargetLane()
	{
		IHorseRaceAI ownerAI = _ownerAI;
		return ownerAI.GetTargetLane();
	}

	[SpecialName]
	public bool get_IsForceCheckNextLaneOneTime()
	{
		return <IsForceCheckNextLaneOneTime>k__BackingField;
	}

	[SpecialName]
	public void set_IsForceCheckNextLaneOneTime(bool value)
	{
		<IsForceCheckNextLaneOneTime>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsUseExtraMove()
	{
		return <IsUseExtraMove>k__BackingField;
	}

	[SpecialName]
	public float get_ExtraMoveLane()
	{
		return <ExtraMoveLane>k__BackingField;
	}

	public HorseTargetLaneCalculatorNull(IHorseRaceAI ownerAI)
	{
		_ownerAI = ownerAI;
	}

	public void Update(float deltaTime)
	{
	}

	public bool IsTargetLaneFixed()
	{
		return false;
	}
}

