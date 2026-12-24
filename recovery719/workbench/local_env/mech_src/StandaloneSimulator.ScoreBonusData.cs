public class ScoreBonusData
{
	private int <score_bonus_id>k__BackingField;

	private int <bonus_score>k__BackingField;

	[SpecialName]
	public int get_score_bonus_id()
	{
		return <score_bonus_id>k__BackingField;
	}

	[SpecialName]
	public void set_score_bonus_id(int value)
	{
		<score_bonus_id>k__BackingField = value;
	}

	[SpecialName]
	public int get_bonus_score()
	{
		return <bonus_score>k__BackingField;
	}

	[SpecialName]
	public void set_bonus_score(int value)
	{
		<bonus_score>k__BackingField = value;
	}

	[SpecialName]
	public string get_BonusName()
	{
		int index = <score_bonus_id>k__BackingField;
		return TextUtil.GetMasterText((Category)148, index);
	}

	public ScoreBonusData(TeamStadiumBonusData response)
	{
		int score_bonus_id = response.score_bonus_id;
		base..ctor();
		<score_bonus_id>k__BackingField = score_bonus_id;
	}

	public ScoreBonusData(ScoreBonusData from)
	{
		int num = from.<score_bonus_id>k__BackingField;
		base..ctor();
		<score_bonus_id>k__BackingField = num;
	}

	public ScoreBonusData(int score_bonus_id, int bonus_score)
	{
		<score_bonus_id>k__BackingField = score_bonus_id;
		<bonus_score>k__BackingField = bonus_score;
	}
}

