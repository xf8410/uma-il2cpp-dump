public class ScoreData
{
	private int <raw_score_id>k__BackingField;

	private int <num>k__BackingField;

	private int <score>k__BackingField;

	private int <bonus_num>k__BackingField;

	private ScoreBonusData[] <bonus_array>k__BackingField = new ScoreBonusData[0];

	[SpecialName]
	public int get_raw_score_id()
	{
		return <raw_score_id>k__BackingField;
	}

	[SpecialName]
	public void set_raw_score_id(int value)
	{
		<raw_score_id>k__BackingField = value;
	}

	[SpecialName]
	public int get_num()
	{
		return <num>k__BackingField;
	}

	[SpecialName]
	public void set_num(int value)
	{
		<num>k__BackingField = value;
	}

	[SpecialName]
	public int get_score()
	{
		return <score>k__BackingField;
	}

	[SpecialName]
	public void set_score(int value)
	{
		<score>k__BackingField = value;
	}

	[SpecialName]
	public int get_bonus_num()
	{
		return <bonus_num>k__BackingField;
	}

	[SpecialName]
	public void set_bonus_num(int value)
	{
		<bonus_num>k__BackingField = value;
	}

	[SpecialName]
	public ScoreBonusData[] get_bonus_array()
	{
		return <bonus_array>k__BackingField;
	}

	[SpecialName]
	public void set_bonus_array(ScoreBonusData[] value)
	{
		<bonus_array>k__BackingField = value;
	}

	public ScoreData(TeamStadiumScoreData score)
		: this(score.raw_score_id, score.num, score.score, score.bonus_array)
	{
	}

	private ScoreData(int raw_score_id, int num, int score, TeamStadiumBonusData[] bonus_array)
	{
		<num>k__BackingField = num;
		<score>k__BackingField = score;
		<raw_score_id>k__BackingField = raw_score_id;
		ScoreBonusData[] array = new ScoreBonusData[<bonus_num>k__BackingField = bonus_array.Length];
		int num2 = <bonus_num>k__BackingField;
		<bonus_array>k__BackingField = array;
		if (num2 < 1)
		{
			return;
		}
		int num3 = 4;
		ScoreBonusData[] array2 = default;
		while (true)
		{
			int num4 = num3 - 4;
			TeamStadiumBonusData response = bonus_array[num4];
			ScoreBonusData scoreBonusData = new ScoreBonusData(response);
			if (scoreBonusData != null)
			{
			}
			int num5 = num3 - 4;
			array2[num5] = scoreBonusData;
			int num6 = <bonus_num>k__BackingField;
			int num7 = num3 - 3;
			if (num7 < num6)
			{
				array2 = <bonus_array>k__BackingField;
				num3++;
				continue;
			}
			break;
		}
	}

	public ScoreData(int raw_score_id)
		: this(raw_score_id, 0, 0, new ScoreBonusData[0])
	{
	}

	public ScoreData(int raw_score_id, int num, int score, ScoreBonusData[] bonus_array)
	{
		<num>k__BackingField = num;
		<score>k__BackingField = score;
		<raw_score_id>k__BackingField = raw_score_id;
		<bonus_num>k__BackingField = bonus_array.Length;
		<bonus_array>k__BackingField = (ScoreBonusData[])Enumerable.ToArray(bonus_array);
	}

	public void Add(int score)
	{
		int num = <num>k__BackingField;
		int num2 = <score>k__BackingField;
		int num3 = num2 + score;
		int num4 = num + 1;
		<num>k__BackingField = num4;
		<score>k__BackingField = num3;
	}

	public void AddArray(ScoreBonusData bonusData)
	{
		int num = <bonus_num>k__BackingField;
		IEnumerable<ScoreBonusData> source = <bonus_array>k__BackingField;
		int num2 = num + 1;
		<bonus_num>k__BackingField = num2;
		List<ScoreBonusData> list = Enumerable.ToList(source);
		list.Add(bonusData);
		ScoreBonusData[] array = list.ToArray();
		<bonus_array>k__BackingField = array;
	}

	public int ApplyBonus(int rawScore)
	{
		int num = SumAllBonus();
		return num + rawScore;
	}

	private int SumAllBonus()
	{
		IEnumerable<ScoreBonusData> source = <bonus_array>k__BackingField;
		Func<, > func = <>c.static_8;
		if (func == null)
		{
			object CS$<>8__locals0 = <>c.<>9;
			func = (Func<, >)(object)(<>c.static_8 = (ScoreBonusData b) => b.<bonus_score>k__BackingField);
		}
		return Enumerable.Sum<ScoreBonusData>(source, func);
	}
}

