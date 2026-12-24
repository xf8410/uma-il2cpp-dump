public class ChallengeMatchPointData
{
	private int <raw_point_id>k__BackingField;

	private int <num>k__BackingField;

	private int <point>k__BackingField;

	private int <point_bonus>k__BackingField;

	[SpecialName]
	public int get_raw_point_id()
	{
		return <raw_point_id>k__BackingField;
	}

	[SpecialName]
	public void set_raw_point_id(int value)
	{
		<raw_point_id>k__BackingField = value;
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
	public int get_point()
	{
		return <point>k__BackingField;
	}

	[SpecialName]
	public void set_point(int value)
	{
		<point>k__BackingField = value;
	}

	[SpecialName]
	public int get_point_bonus()
	{
		return <point_bonus>k__BackingField;
	}

	[SpecialName]
	public void set_point_bonus(int value)
	{
		<point_bonus>k__BackingField = value;
	}

	[SpecialName]
	public int get_RawPoint()
	{
		int num = <point>k__BackingField;
		int num2 = <point_bonus>k__BackingField;
		return num - num2;
	}

	[SpecialName]
	public bool get_HasBonus()
	{
		int num = <point_bonus>k__BackingField;
		bool flag = num < 0;
		bool flag2 = num == 0;
		int num2 = num ^ num;
		int num3 = num & num2;
		bool flag3 = num3 < 0;
		bool flag4 = flag == flag3;
		bool flag5 = !flag2;
		return flag4 & flag5;
	}

	public ChallengeMatchPointData(int raw_point_id)
	{
		<raw_point_id>k__BackingField = raw_point_id;
		<num>k__BackingField = 0;
		<point>k__BackingField = 0;
	}

	public ChallengeMatchPointData(int raw_point_id, int num, int point, int bonus)
	{
		<raw_point_id>k__BackingField = raw_point_id;
		<num>k__BackingField = num;
		<point>k__BackingField = point;
		<point_bonus>k__BackingField = bonus;
	}

	public void Add(int point)
	{
		int num = <num>k__BackingField;
		int num2 = <point>k__BackingField;
		int num3 = num2 + point;
		int num4 = num + 1;
		<num>k__BackingField = num4;
		<point>k__BackingField = num3;
	}
}

