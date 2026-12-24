public class NoActivateSkill
{
	private readonly int <SkillId>k__BackingField;

	private readonly byte <ReasonByte>k__BackingField;

	[SpecialName]
	public int get_SkillId()
	{
		return <SkillId>k__BackingField;
	}

	[SpecialName]
	public void set_SkillId(int value)
	{
		<SkillId>k__BackingField = value;
	}

	[SpecialName]
	public NoActivateReason get_Reason()
	{
		return (NoActivateReason)<ReasonByte>k__BackingField;
	}

	[SpecialName]
	public byte get_ReasonByte()
	{
		return <ReasonByte>k__BackingField;
	}

	[SpecialName]
	public void set_ReasonByte(byte value)
	{
		<ReasonByte>k__BackingField = value;
	}

	public NoActivateSkill(int skillId, NoActivateReason reason)
	{
		<SkillId>k__BackingField = skillId;
		<ReasonByte>k__BackingField = (byte)reason;
	}
}

