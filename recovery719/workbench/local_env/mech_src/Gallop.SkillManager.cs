public abstract class SkillManager
{
	protected readonly IHorseRaceInfo _ownerInfo;

	private List<SkillBase> _skills;

	private SkillBase[] _skillArray;

	private readonly List<int> _usedSkillIdList = new List<int>(10);

	protected ISkillView _skillView;

	public SkillManager(IHorseRaceInfo owner)
	{
		_ownerInfo = owner;
		_skills = new List<SkillBase>();
		_skillView = CreateSkillView();
		InitSkillSE();
	}

	protected abstract ISkillView CreateSkillView();

	public void AddSkill(ref SkillBuildInfo buildInfo)
	{
		global::SkillData masterSkill = buildInfo.masterSkill;
		int id = masterSkill.Id;
		SkillBase skill = GetSkill(id);
		if (skill == null)
		{
			SkillBase skillBase = new SkillBase();
			global::SkillData masterSkill2 = buildInfo.masterSkill;
			skillBase.<SkillMaster>k__BackingField = masterSkill2;
			int level = buildInfo.Level;
			skillBase.<Level>k__BackingField = level;
			skillBase.SetupDetail();
			List<SkillBase> skills = _skills;
			int version = skills._version;
			SkillBase[] items = skills._items;
			int version2 = version + 1;
			skills._version = version2;
			int size = skills._size;
			int num = items.Length;
			if (size < num)
			{
				int size2 = size + 1;
				skills._size = size2;
				items[size] = skillBase;
			}
			else
			{
				skills.AddWithResize(skillBase);
			}
		}
	}

	public SkillBase GetSkill(int skillID)
	{
		SkillBase[] skillArray = _skillArray;
		SkillBase skillBase;
		if (skillArray != null)
		{
			int num = skillArray.Length;
			if (num >= 1)
			{
				int num2 = 0;
				while (true)
				{
					skillBase = skillArray[num2];
					global::SkillData skillData = skillBase.<SkillMaster>k__BackingField;
					int id = skillData.Id;
					if (id == skillID)
					{
						break;
					}
					num2++;
					if (num2 >= num)
					{
						goto IL_00d8;
					}
				}
				goto IL_00e2;
			}
		}
		goto IL_00d8;
		IL_00d8:
		skillBase = null;
		goto IL_00e2;
		IL_00e2:
		return skillBase;
	}

	public SkillBase[] GetSkills()
	{
		return _skillArray;
	}

	public void CreateSkillArray()
	{
		List<SkillBase> skills = _skills;
		SkillBase[] skillArray = skills.ToArray();
		_skillArray = skillArray;
	}

	public void ClearSkills()
	{
		List<SkillBase> skills = _skills;
		int size = skills._size;
		int version = skills._version;
		int version2 = version + 1;
		skills._size = 0;
		skills._version = version2;
		if (size >= 1)
		{
			Array items = skills._items;
			Array.Clear(items, 0, size);
		}
	}

	public void AddUsedSkillId(int skillId)
	{
		List<int> usedSkillIdList = _usedSkillIdList;
		if (!usedSkillIdList.Contains(skillId))
		{
			List<int> usedSkillIdList2 = _usedSkillIdList;
			int version = usedSkillIdList2._version;
			int[] items = usedSkillIdList2._items;
			int version2 = version + 1;
			usedSkillIdList2._version = version2;
			int size = usedSkillIdList2._size;
			int num = items.Length;
			if (size < num)
			{
				int size2 = size + 1;
				usedSkillIdList2._size = size2;
				items[size] = skillId;
			}
			else
			{
				usedSkillIdList2.AddWithResize(skillId);
			}
		}
	}

	public List<int> GetUsedSkillIdList()
	{
		return _usedSkillIdList;
	}

	public abstract void UpdateFirstGroup(float deltaTime);

	public abstract void UpdateSecondGroup(float deltaTime);

	public void InitSkillEffect(ISkillEffectPool effectPool)
	{
		ISkillView skillView = _skillView;
		skillView.InitSkillEffect(effectPool);
	}

	private void InitSkillSE()
	{
		ISkillView skillView = _skillView;
		skillView.InitSkillSE();
	}

	public void PlaySkillEffect(string activateEffectName, string effectName, int targetFlags)
	{
		ISkillView skillView = _skillView;
		skillView.PlaySkillEffect(activateEffectName, effectName, targetFlags);
	}

	public void PlaySkillEffect(string effectName, float delayTime, RaceModelController model, float lifeTime)
	{
		ISkillView skillView = _skillView;
		skillView.PlaySkillEffect(effectName, delayTime, model, lifeTime);
	}

	public void ClearDelayPlayEffect()
	{
		ISkillView skillView = _skillView;
		skillView.ClearDelayPlayEffect();
	}

	public void StopEffect()
	{
		ISkillView skillView = _skillView;
		skillView.StopEffect();
	}

	public void PauseEffect()
	{
		ISkillView skillView = _skillView;
		skillView.PauseEffect();
	}

	public void ResumeEffect()
	{
		ISkillView skillView = _skillView;
		skillView.ResumeEffect();
	}

	public void SetEffectSpeed(float speed)
	{
		ISkillView skillView = _skillView;
		skillView.SetEffectSpeed(speed);
	}

	public void UpdateEffectVisible(bool isVisible)
	{
		ISkillView skillView = _skillView;
		skillView.UpdateEffectVisible(isVisible);
	}

	public void SetEffectInterlockOwnerUpdateInvisible(bool isInterlockOwnerUpdateInvisible)
	{
		ISkillView skillView = _skillView;
		skillView.SetEffectInterlockOwnerUpdateInvisible(isInterlockOwnerUpdateInvisible);
	}

	public void PlaySkillSE(string activateCueName, string mainCueName)
	{
		ISkillView skillView = _skillView;
		skillView.PlaySkillSE(activateCueName, mainCueName);
	}

	public void StopSE()
	{
		ISkillView skillView = _skillView;
		skillView.StopSE();
	}
}

