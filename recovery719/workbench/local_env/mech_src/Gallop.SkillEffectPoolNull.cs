public class SkillEffectPoolNull : ISkillEffectPool
{
	public void CreatePool(IRaceHorseAccessor horseAccessor)
	{
	}

	public void ReleasePool()
	{
	}

	public SkillEffect Borrow(string effectName)
	{
		return null;
	}

	public void Return(SkillEffect target)
	{
	}

	public void StartWarmUp()
	{
	}

	public void EndWarmUp()
	{
	}

	public void SetStencilMask(int? stencilId, CompareFunction? stencilComp, StencilOp? stencilOp)
	{
	}

	public void ResetStencilMask()
	{
	}
}

