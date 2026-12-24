public sealed class HorseTeamInfo
{
	private int <TeamId>k__BackingField;

	private IHorseRaceInfo[] <TeamMemberArray>k__BackingField;

	private readonly TeamScoreCalculator _scoreCalc;

	private readonly int _selfEvaluate;

	private readonly int _opponentEvaluate;

	private readonly int _supportCardScoreBonus;

	[SpecialName]
	public int get_TeamId()
	{
		return <TeamId>k__BackingField;
	}

	[SpecialName]
	private void set_TeamId(int value)
	{
		<TeamId>k__BackingField = value;
	}

	[SpecialName]
	public IHorseRaceInfo[] get_TeamMemberArray()
	{
		return <TeamMemberArray>k__BackingField;
	}

	[SpecialName]
	private void set_TeamMemberArray(IHorseRaceInfo[] value)
	{
		<TeamMemberArray>k__BackingField = value;
	}

	[SpecialName]
	public List<ScoreData> get_ScoreList()
	{
		TeamScoreCalculator scoreCalc = _scoreCalc;
		return scoreCalc.<ScoreList>k__BackingField;
	}

	public HorseTeamInfo(int teamId, IHorseRaceInfo[] teamMemberArray)
	{
		<TeamId>k__BackingField = teamId;
		<TeamMemberArray>k__BackingField = teamMemberArray;
		TeamScoreCalculator scoreCalc = new TeamScoreCalculator(teamMemberArray);
		_scoreCalc = scoreCalc;
	}
}

