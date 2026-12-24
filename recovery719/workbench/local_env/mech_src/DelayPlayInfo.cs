internal struct DelayPlayInfo
{
	public float DelayTime;

	public readonly string SkillEffectName;

	public readonly Gallop.RaceModelController Owner;

	public readonly float LifeTime;

	public bool IsEnable;

	public DelayPlayInfo(float delayTime, string skillEffectName, RaceModelController model, float lifeTime)
	{
		DelayPlayInfo delayPlayInfo = default;
		delayPlayInfo.DelayTime = delayTime;
		delayPlayInfo.SkillEffectName = skillEffectName;
		delayPlayInfo.Owner = (Gallop.RaceModelController)(object)model;
		delayPlayInfo.IsEnable = true;
		delayPlayInfo.LifeTime = lifeTime;
	}

	public void Dispose()
	{
		DelayPlayInfo delayPlayInfo = default;
		delayPlayInfo.IsEnable = false;
	}
}

internal struct DelayPlayInfo
{
	public float DelayTime;

	public readonly string CueName;

	public bool IsEnable;

	public DelayPlayInfo(float delayTime, string cueName)
	{
		DelayPlayInfo delayPlayInfo = default;
		delayPlayInfo.DelayTime = delayTime;
		delayPlayInfo.IsEnable = true;
		delayPlayInfo.CueName = cueName;
	}

	public void Dispose()
	{
		DelayPlayInfo delayPlayInfo = default;
		delayPlayInfo.IsEnable = false;
	}
}

