public sealed class TeamScoreCalculator
{
	private List<ScoreData> <ScoreList>k__BackingField = new List<ScoreData>();

	private readonly IHorseRaceInfo[] _teamMember;

	[SpecialName]
	public List<ScoreData> get_ScoreList()
	{
		return <ScoreList>k__BackingField;
	}

	[SpecialName]
	private void set_ScoreList(List<ScoreData> value)
	{
		<ScoreList>k__BackingField = value;
	}

	public TeamScoreCalculator(IHorseRaceInfo[] teamMember)
	{
		_teamMember = teamMember;
	}
}

