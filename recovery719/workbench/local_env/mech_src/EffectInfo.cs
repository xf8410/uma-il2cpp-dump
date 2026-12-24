public class EffectInfo
{
	private bool <IsPlayed>k__BackingField;

	private readonly int <Id>k__BackingField;

	private readonly float <StartSec>k__BackingField;

	private readonly string <Path>k__BackingField;

	[SpecialName]
	public extern bool get_IsPlayed();

	[SpecialName]
	public extern void set_IsPlayed(bool value);

	[SpecialName]
	public extern int get_Id();

	[SpecialName]
	public extern float get_StartSec();

	[SpecialName]
	public extern string get_Path();

	public extern EffectInfo(int id, float start);
}

public class EffectInfo
{
	public bool IsUsing;

	public SkillEffect SkillEffect;
}

