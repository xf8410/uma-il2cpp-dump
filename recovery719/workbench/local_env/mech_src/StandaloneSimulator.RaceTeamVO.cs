public sealed class RaceTeamVO
{
	private readonly int <Id>k__BackingField;

	[SpecialName]
	public int get_Id()
	{
		return <Id>k__BackingField;
	}

	public RaceTeamVO(int id)
	{
		<Id>k__BackingField = id;
	}

	[SpecialName]
	public bool get_IsUnassigned()
	{
		int num = <Id>k__BackingField;
		return num == 0;
	}

	public bool IsSameTeam(RaceTeamVO raceTeamVo)
	{
		if (raceTeamVo != null)
		{
			int num = <Id>k__BackingField;
			if (num != 0)
			{
				int num2 = raceTeamVo.<Id>k__BackingField;
				int num3 = num - num2;
				return num3 == 0;
			}
		}
		return false;
	}

	public bool IsDifferentTeam(RaceTeamVO raceTeamVo)
	{
		if (raceTeamVo != null)
		{
			int num = <Id>k__BackingField;
			if (num != 0)
			{
				int num2 = raceTeamVo.<Id>k__BackingField;
				int num3 = num - num2;
				bool flag = num3 == 0;
				return !flag;
			}
		}
		return true;
	}
}

