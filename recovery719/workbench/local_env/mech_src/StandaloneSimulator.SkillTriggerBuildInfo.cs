public class SkillTriggerBuildInfo
{
	public readonly SkillTriggerOperator op;

	public readonly int valueRh;

	public SkillTriggerBuildInfo(TriggerContext context)
	{
		op = context.Op;
		valueRh = context.ValueRh;
	}
}

