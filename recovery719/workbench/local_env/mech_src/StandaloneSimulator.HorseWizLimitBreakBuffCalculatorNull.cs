public class HorseWizLimitBreakBuffCalculatorNull : IHorseWizLimitBreakBuffCalculator
{
	private static HorseWizLimitBreakBuffCalculatorNull _instance;

	[SpecialName]
	public static HorseWizLimitBreakBuffCalculatorNull get_Instance()
	{
		HorseWizLimitBreakBuffCalculatorNull horseWizLimitBreakBuffCalculatorNull = _instance;
		if (horseWizLimitBreakBuffCalculatorNull == null)
		{
			horseWizLimitBreakBuffCalculatorNull = (_instance = new HorseWizLimitBreakBuffCalculatorNull());
		}
		return horseWizLimitBreakBuffCalculatorNull;
	}

	public float GetValue()
	{
		//IL_0006: Expected F4, but got I4
		return 0f;
	}

	public void Setup()
	{
	}
}

