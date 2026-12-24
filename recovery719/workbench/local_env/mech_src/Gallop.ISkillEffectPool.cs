public interface ISkillEffectPool
{
	void CreatePool(IRaceHorseAccessor horseAccessor);

	void ReleasePool();

	SkillEffect Borrow(string effectName);

	void Return(SkillEffect target);

	void StartWarmUp();

	void EndWarmUp();

	void SetStencilMask(int? stencilId, CompareFunction? stencilComp, StencilOp? stencilOp);

	void ResetStencilMask();
}

