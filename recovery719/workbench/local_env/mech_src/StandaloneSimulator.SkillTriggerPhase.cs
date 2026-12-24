public class SkillTriggerPhase : SkillTriggerParamBase
{
	private static readonly Dictionary<HorsePhase, SkillTriggerTag> PHASE_2_TAG_DIC;

	public static extern SkillTriggerTag GetTag(int valueRh);

	public static extern List<SkillTriggerTag> GetTagList(SkillTriggerOperator op, int valueRh);

	public extern SkillTriggerPhase();

	static extern SkillTriggerPhase();
}

