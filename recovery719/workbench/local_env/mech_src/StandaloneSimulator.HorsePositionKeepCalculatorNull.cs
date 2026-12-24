public class HorsePositionKeepCalculatorNull : IHorsePositionKeepCalculator
{
	private readonly bool <IsPositionKeep>k__BackingField;

	private readonly bool <IsPositionKeepSection>k__BackingField;

	private readonly PositionKeepMode <PositionKeepMode>k__BackingField;

	private readonly float <BaseTargetSpeedMultiply>k__BackingField;

	[SpecialName]
	public bool get_IsPositionKeep()
	{
		return <IsPositionKeep>k__BackingField;
	}

	[SpecialName]
	public bool get_IsPositionKeepSection()
	{
		return <IsPositionKeepSection>k__BackingField;
	}

	[SpecialName]
	public PositionKeepMode get_PositionKeepMode()
	{
		return <PositionKeepMode>k__BackingField;
	}

	[SpecialName]
	public float get_BaseTargetSpeedMultiply()
	{
		return <BaseTargetSpeedMultiply>k__BackingField;
	}

	public void Update(float deltaTime)
	{
	}
}

