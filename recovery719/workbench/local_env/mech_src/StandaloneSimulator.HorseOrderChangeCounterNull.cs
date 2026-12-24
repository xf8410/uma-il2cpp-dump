public class HorseOrderChangeCounterNull : IHorseOrderChangeCounter
{
	[SpecialName]
	public int get_ChangeCountPhaseStart()
	{
		return 0;
	}

	[SpecialName]
	public int get_ChangeCountPhaseMiddle()
	{
		return 0;
	}

	[SpecialName]
	public int get_ChangeCountPhaseEndAfter()
	{
		return 0;
	}

	[SpecialName]
	public int get_ChangeCountCorner()
	{
		return 0;
	}

	[SpecialName]
	public int get_ChangeCountCornerPhaseEndAfter()
	{
		return 0;
	}

	[SpecialName]
	public int get_ChangeCountLastSpurt()
	{
		return 0;
	}

	[SpecialName]
	public int get_ChangeCountDistance1()
	{
		return 0;
	}

	[SpecialName]
	public int get_ChangeCountFinalCornerAfter()
	{
		return 0;
	}

	[SpecialName]
	public int get_ChangeCountLaterHalf()
	{
		return 0;
	}

	[SpecialName]
	public bool get_IsOrderChangePerFrame()
	{
		return false;
	}

	public void Update(float deltaTime)
	{
	}
}

