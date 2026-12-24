public sealed class HorseTemptationCalculatorNull : IHorseTemptationCalculator
{
	public void LotTemptationStartEnable()
	{
	}

	[SpecialName]
	public TemptationMode get_Mode()
	{
		return TemptationMode.Null;
	}

	[SpecialName]
	public bool get_IsTemptation()
	{
		return false;
	}

	[SpecialName]
	public int get_TemptationCount()
	{
		return 0;
	}

	[SpecialName]
	public bool get_IsTemptationStartEnable()
	{
		return false;
	}

	public void Update(float deltaTime)
	{
	}

	public void SetForceEndTimeBySkill(float time)
	{
	}
}

