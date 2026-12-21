
// ===== chunk: 27 types from umamusume.dll =====
using System;
using System.Collections;
using Cpp2ILInjected;
using UnityEngine;

namespace Gallop;

public class ReceViewLegendReplay : global::RaceViewReplay
{
	private const float SECOND_CUTIN_ZOOMOUT_TIME_OFFSET = 0.8f;

	private const float SECOND_CUTIN_ZOOMOUT_TIME = 0.4f;

	protected virtual float GetWarmingUpMotionStartTime()
	{
		//IL_0010: Expected Obj, but got I
		//IL_0025: Expected F4, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+D0]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v2 @ X8_v1+184]");
		return 0f;
	}

	protected virtual void OnEndSecondCutIn()
	{
		//IL_0021: Expected Obj, but got I
		//IL_003c: Expected Obj, but got I
		((RaceViewReplay)(object)this).CullingIntro();
		((RaceViewReplay)(object)this).FinalizeGateInCutIn();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+D0]");
		object obj = 0;
		_ = 9;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v9 @ X8_v1+184]");
		object obj2 = 0;
		float num = (float)obj2 + 0.1f;
	}

	protected virtual void SetupSecondCutInSecondCameraViewport()
	{
		//IL_002c: Expected Obj, but got I
		//IL_0041: Expected VT, but got I
		GateCamera gateCamera = ((RaceViewBase)(object)this).get_GateCamera();
		Rect secondCameraViewport = gateCamera.GetSecondCameraViewport();
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+D0]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v29 @ X8_v2+16C]");
		Rect secondCameraViewport2 = (Rect)0;
		GateCamera gateCamera2 = ((RaceViewBase)(object)this).get_GateCamera();
		gateCamera2.SetSecondCameraViewport(secondCameraViewport2);
	}

	protected virtual void ShowSecondCutInHorseUI()
	{
		//IL_01d9: Expected Obj, but got I
		//IL_0201: Expected Obj, but got I
		//IL_013a: Expected Obj, but got I
		//IL_0269: Expected Obj, but got I
		//IL_00ac: Expected I, but got Obj
		//IL_02a4: Expected Obj, but got I
		//IL_00ee: Expected Obj, but got I
		//IL_02cc: Expected Obj, but got I
		//IL_0241: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+28]");
		RaceMainViewController raceMainViewController = (RaceMainViewController)0;
		IRaceIntroHorseUI raceIntroHorseUI = raceMainViewController.get_RaceIntroHorseUI();
		raceIntroHorseUI.ShowHorseUI(FocusType.Focus1, InstanceIndex.Instance1);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+28]");
		RaceMainViewController raceMainViewController2 = (RaceMainViewController)0;
		IRaceIntroHorseUI raceIntroHorseUI2 = raceMainViewController2.get_RaceIntroHorseUI();
		raceIntroHorseUI2.ShowHorseUI(FocusType.Focus2, InstanceIndex.Instance2);
		TempData instance = Singleton<TempData>._instance;
		RaceTempData raceData = instance.RaceData;
		if (raceData.<IsRaceLandscape>k__BackingField)
		{
			UnityEngine.Canvas gameCanvas = UIManager.get_GameCanvas();
			Transform transform = gameCanvas.get_transform();
			nint num = (nint)transform;
			if (num != (nint)typeof(RectTransform))
			{
				throw new NullReferenceException();
			}
			Rect rect = ((RectTransform)transform).get_rect();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+28]");
			RaceMainViewController raceMainViewController3 = (RaceMainViewController)0;
			IRaceIntroHorseUI raceIntroHorseUI3 = raceMainViewController3.get_RaceIntroHorseUI();
			object obj = default;
			float num2 = (float)obj / 1980f;
			float x = num2 * -497f;
			raceIntroHorseUI3.SetHorseUIAnchorX(InstanceIndex.Instance1, x);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+28]");
			RaceMainViewController raceMainViewController4 = (RaceMainViewController)0;
			IRaceIntroHorseUI raceIntroHorseUI4 = raceMainViewController4.get_RaceIntroHorseUI();
			float x2 = num2 * 497f;
			raceIntroHorseUI4.SetHorseUIAnchorX(InstanceIndex.Instance2, x2);
		}
		else
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+28]");
			RaceMainViewController raceMainViewController5 = (RaceMainViewController)0;
			IRaceIntroHorseUI raceIntroHorseUI5 = raceMainViewController5.get_RaceIntroHorseUI();
			raceIntroHorseUI5.SetHorseUIAnchorX(InstanceIndex.Instance1, -270f);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+28]");
			RaceMainViewController raceMainViewController6 = (RaceMainViewController)0;
			IRaceIntroHorseUI raceIntroHorseUI6 = raceMainViewController6.get_RaceIntroHorseUI();
			raceIntroHorseUI6.SetHorseUIAnchorX(InstanceIndex.Instance2, 270f);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+28]");
			RaceMainViewController raceMainViewController7 = (RaceMainViewController)0;
			IRaceIntroHorseUI raceIntroHorseUI7 = raceMainViewController7.get_RaceIntroHorseUI();
			raceIntroHorseUI7.SetHorseUIBgWidth(InstanceIndex.Instance1, 516f);
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.ReceViewLegendReplay)+28]");
			RaceMainViewController raceMainViewController8 = (RaceMainViewController)0;
			IRaceIntroHorseUI raceIntroHorseUI8 = raceMainViewController8.get_RaceIntroHorseUI();
			raceIntroHorseUI8.SetHorseUIBgWidth(InstanceIndex.Instance2, 516f);
		}
	}

	protected virtual IEnumerator SecondCutinRoutine()
	{
		<SecondCutinRoutine>d__6 obj = new <SecondCutinRoutine>d__6();
		obj.<>1__state = 0;
		obj.<>4__this = this;
		return obj;
	}

	public ReceViewLegendReplay()
	{
		((RaceViewReplay)(object)this)..ctor();
	}
}

namespace Gallop;

public struct SkillBuildInfo
{
	public readonly global::SkillData masterSkill;

	public readonly int Level;

	public SkillBuildInfo(global::SkillData masterSkill, int level)
	{
		SkillBuildInfo skillBuildInfo = default;
		skillBuildInfo.masterSkill = masterSkill;
		skillBuildInfo.Level = level;
	}
}

internal sealed class <>c
{
	public static readonly <>c <>9;

	public static ProcessAbility <>9__16_0;

	public static ProcessAbility <>9__16_1;

	public static ProcessAbility <>9__16_2;

	static <>c()
	{
		<>c obj = new <>c();
		<>9 = (<>c)(object)obj;
	}

	internal void <SetupDetail>b__16_0(SkillAbilityType abilityType, SkillAbilityValueUsage abilityValueUsage, SkillAbilityValueLevelUsage abilityValueLevelUsage, SkillAbilityAdditionalActivateType additionalActivateType, float abilityValue, SkillTargetType targetType, int targetValue)
	{
	}

	internal void <SetupDetail>b__16_1(SkillAbilityType abilityType, SkillAbilityValueUsage abilityValueUsage, SkillAbilityValueLevelUsage abilityValueLevelUsage, SkillAbilityAdditionalActivateType additionalActivateType, float abilityValue, SkillTargetType targetType, int targetValue)
	{
	}

	internal void <SetupDetail>b__16_2(SkillAbilityType abilityType, SkillAbilityValueUsage abilityValueUsage, SkillAbilityValueLevelUsage abilityValueLevelUsage, SkillAbilityAdditionalActivateType additionalActivateType, float abilityValue, SkillTargetType targetType, int targetValue)
	{
	}
}

using System.Collections.Generic;
using System.Runtime.CompilerServices;
using StandaloneSimulator;

namespace Gallop;

public class SkillBase
{
	private List<ISkillDetail> <Details>k__BackingField;

	private global::SkillData <SkillMaster>k__BackingField;

	private int <Level>k__BackingField;

	[SpecialName]
	public List<ISkillDetail> get_Details()
	{
		return <Details>k__BackingField;
	}

	[SpecialName]
	private void set_Details(List<ISkillDetail> value)
	{
		<Details>k__BackingField = value;
	}

	[SpecialName]
	public global::SkillData get_SkillMaster()
	{
		return <SkillMaster>k__BackingField;
	}

	[SpecialName]
	private void set_SkillMaster(global::SkillData value)
	{
		<SkillMaster>k__BackingField = value;
	}

	[SpecialName]
	public int get_SkillMasterId()
	{
		global::SkillData skillData = <SkillMaster>k__BackingField;
		return skillData.Id;
	}

	[SpecialName]
	public int get_Level()
	{
		return <Level>k__BackingField;
	}

	[SpecialName]
	private void set_Level(int value)
	{
		<Level>k__BackingField = value;
	}

	public SkillBase(ref SkillBuildInfo buildInfo)
	{
		global::SkillData masterSkill = buildInfo.masterSkill;
		<SkillMaster>k__BackingField = masterSkill;
		int level = buildInfo.Level;
		<Level>k__BackingField = level;
		SetupDetail();
	}

	private ISkillDetail CreateSkillDetail()
	{
		global::SkillData masterSkill = <SkillMaster>k__BackingField;
		int skillLevel = <Level>k__BackingField;
		return new SkillDetail(masterSkill, skillLevel);
	}

	private void SetupDetail()
	{
		List<ISkillDetail> list = new List<ISkillDetail>(3);
		<Details>k__BackingField = list;
		ISkillDetail skillDetail = CreateSkillDetail();
		List<ISkillDetail> list2 = <Details>k__BackingField;
		list2.Add(skillDetail);
		global::SkillData skillData = <SkillMaster>k__BackingField;
		SkillAbilityType abilityType = (SkillAbilityType)skillData.AbilityType11;
		int floatAbilityValue = skillData.FloatAbilityValue11;
		float abilityValue = Math.MasterInt2Float(floatAbilityValue);
		bool isDebuff = StandaloneSimulator.RaceUtil.IsDebuff(abilityType, abilityValue);
		skillDetail.set_IsDebuff(isDebuff);
		global::SkillData skillData2 = <SkillMaster>k__BackingField;
		SkillAbilityType abilityType2 = (SkillAbilityType)skillData2.AbilityType11;
		SkillCategory skillCategory = StandaloneSimulator.RaceUtil.GetSkillCategory(abilityType2);
		skillDetail.set_Category(skillCategory);
		global::SkillData skillData3 = <SkillMaster>k__BackingField;
		SkillAbilityType abilityType3 = (SkillAbilityType)skillData3.AbilityType11;
		SkillIconCategory skillIconCategory = StandaloneSimulator.RaceUtil.GetSkillIconCategory(abilityType3);
		skillDetail.set_IconCategory(skillIconCategory);
		bool isDebuff2 = skillDetail.get_IsDebuff();
		SkillCategory category = skillDetail.get_Category();
		string skillEffectName = ResourcePath.GetSkillEffectName(isDebuff2, category);
		skillDetail.set_SkillEffectName(skillEffectName);
		bool isDebuff3 = skillDetail.get_IsDebuff();
		SkillCategory category2 = skillDetail.get_Category();
		string skillActivateEffectName = ResourcePath.GetSkillActivateEffectName(isDebuff3, category2);
		skillDetail.set_ActivateEffectName(skillActivateEffectName);
		bool isDebuff4 = skillDetail.get_IsDebuff();
		SkillCategory category3 = skillDetail.get_Category();
		string skillMainAudioId = ResourcePath.GetSkillMainAudioId(isDebuff4, category3);
		skillDetail.set_MainCueName(skillMainAudioId);
		bool isDebuff5 = skillDetail.get_IsDebuff();
		string skillActivateAudioId = ResourcePath.GetSkillActivateAudioId(isDebuff5);
		skillDetail.set_ActivateCueName(skillActivateAudioId);
		global::SkillData skillData4 = <SkillMaster>k__BackingField;
		ProcessAbility processAbility = <>c.<>9__16_0;
		if (processAbility == null)
		{
			object CS$<>8__locals0 = <>c.<>9;
			processAbility = (<>c.<>9__16_0 = (SkillAbilityType skillAbilityType, SkillAbilityValueUsage abilityValueUsage, SkillAbilityValueLevelUsage abilityValueLevelUsage, SkillAbilityAdditionalActivateType additionalActivateType, float num, SkillTargetType targetType, int targetValue) =>
			{
			});
		}
		skillData4.ProcessDetail1(processAbility);
		ISkillDetail skillDetail2 = CreateSkillDetail();
		List<ISkillDetail> list3 = <Details>k__BackingField;
		list3.Add(skillDetail2);
		global::SkillData skillData5 = <SkillMaster>k__BackingField;
		SkillAbilityType abilityType4 = (SkillAbilityType)skillData5.AbilityType21;
		int floatAbilityValue2 = skillData5.FloatAbilityValue21;
		float abilityValue2 = Math.MasterInt2Float(floatAbilityValue2);
		bool isDebuff6 = StandaloneSimulator.RaceUtil.IsDebuff(abilityType4, abilityValue2);
		skillDetail2.set_IsDebuff(isDebuff6);
		global::SkillData skillData6 = <SkillMaster>k__BackingField;
		SkillAbilityType abilityType5 = (SkillAbilityType)skillData6.AbilityType21;
		SkillCategory skillCategory2 = StandaloneSimulator.RaceUtil.GetSkillCategory(abilityType5);
		skillDetail2.set_Category(skillCategory2);
		global::SkillData skillData7 = <SkillMaster>k__BackingField;
		SkillAbilityType abilityType6 = (SkillAbilityType)skillData7.AbilityType21;
		SkillIconCategory skillIconCategory2 = StandaloneSimulator.RaceUtil.GetSkillIconCategory(abilityType6);
		skillDetail2.set_IconCategory(skillIconCategory2);
		bool isDebuff7 = skillDetail2.get_IsDebuff();
		SkillCategory category4 = skillDetail2.get_Category();
		string skillEffectName2 = ResourcePath.GetSkillEffectName(isDebuff7, category4);
		skillDetail2.set_SkillEffectName(skillEffectName2);
		bool isDebuff8 = skillDetail2.get_IsDebuff();
		SkillCategory category5 = skillDetail2.get_Category();
		string skillActivateEffectName2 = ResourcePath.GetSkillActivateEffectName(isDebuff8, category5);
		skillDetail2.set_ActivateEffectName(skillActivateEffectName2);
		bool isDebuff9 = skillDetail2.get_IsDebuff();
		SkillCategory category6 = skillDetail2.get_Category();
		string skillMainAudioId2 = ResourcePath.GetSkillMainAudioId(isDebuff9, category6);
		skillDetail2.set_MainCueName(skillMainAudioId2);
		bool isDebuff10 = skillDetail2.get_IsDebuff();
		string skillActivateAudioId2 = ResourcePath.GetSkillActivateAudioId(isDebuff10);
		skillDetail2.set_ActivateCueName(skillActivateAudioId2);
		global::SkillData skillData8 = <SkillMaster>k__BackingField;
		ProcessAbility processAbility2 = <>c.<>9__16_1;
		if (processAbility2 == null)
		{
			object CS$<>8__locals1 = <>c.<>9;
			processAbility2 = (<>c.<>9__16_1 = (SkillAbilityType skillAbilityType, SkillAbilityValueUsage abilityValueUsage, SkillAbilityValueLevelUsage abilityValueLevelUsage, SkillAbilityAdditionalActivateType additionalActivateType, float num, SkillTargetType targetType, int targetValue) =>
			{
			});
		}
		skillData8.ProcessDetail2(processAbility2);
		ISkillDetail skillDetail3 = CreateSkillDetail();
		List<ISkillDetail> list4 = <Details>k__BackingField;
		list4.Add(skillDetail3);
		global::SkillData skillData9 = <SkillMaster>k__BackingField;
		SkillAbilityType abilityType7 = (SkillAbilityType)skillData9.AbilityType31;
		int floatAbilityValue3 = skillData9.FloatAbilityValue31;
		float abilityValue3 = Math.MasterInt2Float(floatAbilityValue3);
		bool isDebuff11 = StandaloneSimulator.RaceUtil.IsDebuff(abilityType7, abilityValue3);
		skillDetail3.set_IsDebuff(isDebuff11);
		global::SkillData skillData10 = <SkillMaster>k__BackingField;
		SkillAbilityType abilityType8 = (SkillAbilityType)skillData10.AbilityType31;
		SkillCategory skillCategory3 = StandaloneSimulator.RaceUtil.GetSkillCategory(abilityType8);
		skillDetail3.set_Category(skillCategory3);
		global::SkillData skillData11 = <SkillMaster>k__BackingField;
		SkillAbilityType abilityType9 = (SkillAbilityType)skillData11.AbilityType31;
		SkillIconCategory skillIconCategory3 = StandaloneSimulator.RaceUtil.GetSkillIconCategory(abilityType9);
		skillDetail3.set_IconCategory(skillIconCategory3);
		bool isDebuff12 = skillDetail3.get_IsDebuff();
		SkillCategory category7 = skillDetail3.get_Category();
		string skillEffectName3 = ResourcePath.GetSkillEffectName(isDebuff12, category7);
		skillDetail3.set_SkillEffectName(skillEffectName3);
		bool isDebuff13 = skillDetail3.get_IsDebuff();
		SkillCategory category8 = skillDetail3.get_Category();
		string skillActivateEffectName3 = ResourcePath.GetSkillActivateEffectName(isDebuff13, category8);
		skillDetail3.set_ActivateEffectName(skillActivateEffectName3);
		bool isDebuff14 = skillDetail3.get_IsDebuff();
		SkillCategory category9 = skillDetail3.get_Category();
		string skillMainAudioId3 = ResourcePath.GetSkillMainAudioId(isDebuff14, category9);
		skillDetail3.set_MainCueName(skillMainAudioId3);
		bool isDebuff15 = skillDetail3.get_IsDebuff();
		string skillActivateAudioId3 = ResourcePath.GetSkillActivateAudioId(isDebuff15);
		skillDetail3.set_ActivateCueName(skillActivateAudioId3);
		global::SkillData skillData12 = <SkillMaster>k__BackingField;
		ProcessAbility processAbility3 = <>c.<>9__16_2;
		if (processAbility3 == null)
		{
			object CS$<>8__locals2 = <>c.<>9;
			processAbility3 = (<>c.<>9__16_2 = (SkillAbilityType skillAbilityType, SkillAbilityValueUsage abilityValueUsage, SkillAbilityValueLevelUsage abilityValueLevelUsage, SkillAbilityAdditionalActivateType additionalActivateType, float num, SkillTargetType targetType, int targetValue) =>
			{
			});
		}
		skillData12.ProcessDetail3(processAbility3);
	}
}

using System;
using System.Collections.Generic;

namespace Gallop;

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

namespace Gallop;

public class SkillManagerReplay : SkillManager
{
	public SkillManagerReplay(IHorseRaceInfo owner)
		: base(owner)
	{
	}

	protected override ISkillView CreateSkillView()
	{
		if (RaceQualitySettings.get_IsUseSkillView())
		{
			RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
			RaceType raceType = raceInfo.<RaceType>k__BackingField;
			if (raceType != (RaceType)3 && !RaceUtil.IsSkipToResult() && !RaceUtil.IsNeedGoalCapture() && !RaceUtil.IsCommercial())
			{
				IHorseRaceInfo ownerInfo = _ownerInfo;
				return new SkillView();
			}
		}
		return new SkillViewNull();
	}

	public override void UpdateFirstGroup(float deltaTime)
	{
	}

	public override void UpdateSecondGroup(float deltaTime)
	{
		ISkillView skillView = _skillView;
		skillView.Update(deltaTime);
	}
}

using UnityEngine.Rendering;

namespace Gallop;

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

namespace Gallop;

public interface ISkillView
{
	void Update(float deltaTime);

	void InitSkillEffect(ISkillEffectPool effectPool);

	void PlaySkillEffect(string activateEffectName, string effectName, int targetFlags);

	void PlaySkillEffect(string effectName, float delayTime, RaceModelController model, float lifeTime);

	void ClearDelayPlayEffect();

	void StopEffect();

	void PauseEffect();

	void ResumeEffect();

	void SetEffectSpeed(float speed);

	void UpdateEffectVisible(bool isVisible);

	void SetEffectInterlockOwnerUpdateInvisible(bool isInterlockOwnerUpdateInvisible);

	void InitSkillSE();

	void PlaySkillSE(string activateCueName, string mainCueName);

	void StopSE();
}

using System;
using UnityEngine;

internal sealed class <>c
{
	public static readonly <>c <>9;

	private Func<, > <>9__35_0;

	private Func<, > <>9__35_1;

	static <>c()
	{
		<>c obj = new <>c();
		<>9 = (<>c)(object)obj;
	}

	internal bool <Initialize>b__35_0(ParticleSystem ps)
	{
		return ps.get_main().get_loop();
	}

	internal MainModule <Initialize>b__35_1(ParticleSystem ps)
	{
		return ps.get_main();
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using UnityEngine;

namespace Gallop;

public class SkillEffect : MonoBehaviour
{
	private RaceModelController _owner;

	private EffectParam _effectParam;

	private EffectTransForm[] _effectTransForm;

	private ParticleSystem[] _particleSystems;

	private MainModule[] _loopParticleModules;

	private List<ParticleSystem> _pauseTargetParticleSystems;

	private TrailRenderer[] _trailRenderers;

	private UnityEngine.Renderer[] _renderer;

	private bool _isRenderer;

	private MaterialPropertyBlock _materialPropertyBlock;

	private float _lifeTime = float.MinValue;

	private bool <IsToEnd>k__BackingField;

	private bool <IsCompleteEnd>k__BackingField;

	private bool _isVisible = true;

	private bool _isVisibleOld;

	private bool _isInterlockOwnerUpdateInvisible;

	private bool _isFirstPlay = true;

	private int _lightProbeColorPropertyId;

	private UnityEngine.Renderer[] _lightProbeRenderers;

	private string <EffectName>k__BackingField;

	[SpecialName]
	public bool get_IsToEnd()
	{
		return <IsToEnd>k__BackingField;
	}

	[SpecialName]
	private void set_IsToEnd(bool value)
	{
		<IsToEnd>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsCompleteEnd()
	{
		return <IsCompleteEnd>k__BackingField;
	}

	[SpecialName]
	private void set_IsCompleteEnd(bool value)
	{
		<IsCompleteEnd>k__BackingField = value;
	}

	[SpecialName]
	public string get_EffectName()
	{
		return <EffectName>k__BackingField;
	}

	[SpecialName]
	private void set_EffectName(string value)
	{
		<EffectName>k__BackingField = value;
	}

	[SpecialName]
	public GameObject get_EffectObject()
	{
		return get_gameObject();
	}

	[SpecialName]
	public bool get_IsCharaScale()
	{
		object effectParam = _effectParam;
		if (null == effectParam)
		{
			return false;
		}
		EffectParam effectParam2 = _effectParam;
		bool isCharaScale = effectParam2._isCharaScale;
		bool flag = !isCharaScale;
		return !flag;
	}

	[SpecialName]
	public Transform get_AppearTransform()
	{
		EffectTransForm[] effectTransForm = _effectTransForm;
		Component component = effectTransForm[0];
		return component.get_transform();
	}

	public void Initialize(string effectName)
	{
		//IL_0361: Expected I, but got Obj
		int propertyId = ShaderManager.GetPropertyId(PropertyId._LightProbeColor);
		_lightProbeColorPropertyId = propertyId;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		_materialPropertyBlock = materialPropertyBlock;
		<EffectName>k__BackingField = effectName;
		if ((_effectParam = (EffectParam)GetComponent<EffectParam>()) == null)
		{
			GameObject gameObject = get_gameObject();
			object effectParam = gameObject.AddComponent<EffectParam>();
			_effectParam = (EffectParam)effectParam;
			TransFormParam[] array = new TransFormParam[1];
			EffectParam effectParam2 = _effectParam;
			TransFormParam[] transFormParam = effectParam2._transFormParam;
			TransFormParam transFormParam2 = new TransFormParam();
			if (transFormParam2 != null)
			{
			}
			transFormParam[0] = transFormParam2;
			EffectParam effectParam3 = _effectParam;
			TransFormParam[] transFormParam3 = effectParam3._transFormParam;
			TransFormParam transFormParam4 = transFormParam3[0];
			GameObject gameObject2 = get_gameObject();
			transFormParam4._obj = gameObject2;
		}
		GameObject gameObject3 = get_gameObject();
		object source = (_particleSystems = (ParticleSystem[])gameObject3.GetComponentsInChildren<ParticleSystem>());
		Func<, > func = <>c.static_8;
		if (func == null)
		{
			object CS$<>8__locals0 = <>c.<>9;
			func = (Func<, >)(object)(<>c.static_8 = (ParticleSystem ps) => ps.get_main().get_loop());
		}
		IEnumerable<ParticleSystem> source2 = Enumerable.Where((IEnumerable<ParticleSystem>)source, func);
		Func<ParticleSystem, MainModule> func2 = <>c.static_10;
		if (func2 == null)
		{
			object CS$<>8__locals1 = <>c.<>9;
			func2 = (<>c.static_10 = (ParticleSystem ps) => ps.get_main());
		}
		IEnumerable<ParticleSystem> source3 = Enumerable.Select(source2, func2);
		object loopParticleModules = Enumerable.ToArray((IEnumerable<MainModule>)source3);
		ParticleSystem[] particleSystems = _particleSystems;
		_loopParticleModules = (MainModule[])loopParticleModules;
		int capacity = default;
		List<ParticleSystem> pauseTargetParticleSystems = new List<ParticleSystem>(capacity);
		capacity = particleSystems.Length;
		_pauseTargetParticleSystems = pauseTargetParticleSystems;
		GameObject gameObject4 = get_gameObject();
		object componentsInChildren = gameObject4.GetComponentsInChildren<TrailRenderer>();
		_trailRenderers = (TrailRenderer[])componentsInChildren;
		GameObject gameObject5 = get_gameObject();
		object componentsInChildren2 = gameObject5.GetComponentsInChildren<UnityEngine.Renderer>(includeInactive: true);
		EffectParam effectParam4 = _effectParam;
		bool flag = componentsInChildren2 == null;
		bool isRenderer = !flag;
		_renderer = (UnityEngine.Renderer[])componentsInChildren2;
		_isRenderer = isRenderer;
		UnityEngine.Renderer[] lightProbeTargetRenderer = effectParam4._lightProbeTargetRenderer;
		_lightProbeRenderers = lightProbeTargetRenderer;
		TransFormParam[] transFormParam5 = effectParam4._transFormParam;
		int num = transFormParam5.Length;
		EffectTransForm[] effectTransForm = new EffectTransForm[num];
		_effectTransForm = effectTransForm;
		if (num >= 1)
		{
			int num2 = 0;
			bool flag2;
			do
			{
				EffectParam effectParam5 = _effectParam;
				TransFormParam[] transFormParam6 = effectParam5._transFormParam;
				TransFormParam transFormParam7 = transFormParam6[num2];
				GameObject obj = transFormParam7._obj;
				object obj2 = obj.AddComponent<EffectTransForm>();
				EffectTransForm[] effectTransForm2 = _effectTransForm;
				if (obj2 != null)
				{
					nint num3 = (nint)effectTransForm2;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v361 @ X8_v32 (Il2CppClass<Gallop.EffectTransForm[]>)+40]");
					bool includeInactive = false;
					object componentsInChildren3 = ((GameObject)obj2).GetComponentsInChildren<UnityEngine.Renderer>(includeInactive);
					if (componentsInChildren3 == null)
					{
						throw new ArrayTypeMismatchException();
					}
				}
				int num4 = num2 + 1;
				effectTransForm2[num2] = (EffectTransForm)obj2;
				flag2 = num != num4;
				num2 = num4;
			}
			while (flag2);
		}
		_isFirstPlay = true;
	}

	public unsafe void Play(RaceModelController owner, float lifeTime)
	{
		//IL_008d: Expected VT, but got F4
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Expected VT, but got Unknown
		//IL_0230: Expected Ref, but got VT
		_owner = owner;
		_lifeTime = lifeTime;
		if (get_IsCharaScale())
		{
			GameObject gameObject = get_gameObject();
			Transform transform = gameObject.get_transform();
			Transform transform2 = ((Component)(object)owner).get_transform();
			Vector3 localScale = transform2.get_localScale();
			transform.set_localScale((Vector3)lifeTime);
		}
		EffectTransForm[] effectTransForm = _effectTransForm;
		if (effectTransForm != null)
		{
			int num = effectTransForm.Length;
			if (num >= 1)
			{
				int num2 = 0;
				do
				{
					EffectParam effectParam = _effectParam;
					TransFormParam[] transFormParam = effectParam._transFormParam;
					EffectTransForm[] effectTransForm2 = _effectTransForm;
					EffectTransForm effectTransForm3 = effectTransForm2[num2];
					TransFormParam param = transFormParam[num2];
					ModelController owner2 = (ModelController)(object)_owner;
					effectTransForm3.Init(owner2, param);
					num2++;
				}
				while (num != num2);
			}
		}
		if (!_isFirstPlay)
		{
			MainModule[] loopParticleModules = _loopParticleModules;
			int num3 = 0;
			while (true)
			{
				int num4 = loopParticleModules.Length;
				if (num3 >= num4)
				{
					break;
				}
				MainModule mainModule = (MainModule)(loopParticleModules + 32);
				num3++;
				((MainModule*)mainModule)->set_loop(value: true);
				loopParticleModules = _loopParticleModules;
			}
			ParticleSystem[] particleSystems = _particleSystems;
			int num5 = particleSystems.Length;
			if (num5 >= 1)
			{
				int num6 = 0;
				while (true)
				{
					ParticleSystem particleSystem = particleSystems[num6];
					particleSystem.Play();
					num6++;
					if (num5 == num6)
					{
						break;
					}
					particleSystems = _particleSystems;
				}
			}
		}
		GameObject gameObject2 = get_gameObject();
		gameObject2.SetActive(value: true);
		_isFirstPlay = false;
		<IsToEnd>k__BackingField = false;
	}

	public void Update()
	{
		VisibleCheck();
		CheckEnd();
		if (CheckCompleteEnd())
		{
			StopSelf();
		}
		UpdateProbeColor();
	}

	private void CheckEnd()
	{
		//IL_014b: Invalid comparison between F4 and I4
		//IL_0043: Invalid comparison between F4 and I4
		float lifeTime = _lifeTime;
		if (lifeTime > 0f)
		{
			RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
			float elapsedTime = instance.get_ElapsedTime();
			if ((_lifeTime = lifeTime - elapsedTime) < 0f)
			{
				ToEnd();
				StopSelf();
			}
		}
		ParticleSystem[] particleSystems = _particleSystems;
		int num = particleSystems.Length;
		if (num < 1)
		{
			return;
		}
		int num2 = 0;
		while (true)
		{
			ParticleSystem particleSystem = particleSystems[num2];
			if (particleSystem.IsAlive())
			{
				break;
			}
			int num3 = particleSystems.Length;
			num2++;
			if (num2 >= num3)
			{
				return;
			}
		}
		ToEnd();
	}

	private void UpdateProbeColor()
	{
		//IL_00be: Expected VT, but got I
		object owner = _owner;
		if (owner == null || <IsToEnd>k__BackingField)
		{
			return;
		}
		UnityEngine.Renderer[] lightProbeRenderers = _lightProbeRenderers;
		if (lightProbeRenderers == null)
		{
			return;
		}
		RaceModelController owner2 = _owner;
		MaterialPropertyBlock materialPropertyBlock = _materialPropertyBlock;
		int lightProbeColorPropertyId = _lightProbeColorPropertyId;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v119 @ X8_v6 (Gallop.RaceModelController)+48C]");
		Color value = (Color)0;
		int num = lightProbeRenderers.Length;
		materialPropertyBlock.SetColor(lightProbeColorPropertyId, value);
		if (num >= 1)
		{
			int num2 = 0;
			do
			{
				UnityEngine.Renderer[] lightProbeRenderers2 = _lightProbeRenderers;
				MaterialPropertyBlock materialPropertyBlock2 = _materialPropertyBlock;
				UnityEngine.Renderer renderer = lightProbeRenderers2[num2];
				MaterialPropertyBlock propertyBlock = (MaterialPropertyBlock)(object)materialPropertyBlock2._propertyBlock;
				renderer.SetPropertyBlock(propertyBlock);
				num2++;
			}
			while (num != num2);
		}
	}

	public void StopImmediately()
	{
		ToEnd();
		StopSelf();
	}

	private void StopSelf()
	{
		List<ParticleSystem> pauseTargetParticleSystems = _pauseTargetParticleSystems;
		<IsCompleteEnd>k__BackingField = true;
		int size = pauseTargetParticleSystems._size;
		int version = pauseTargetParticleSystems._version;
		int version2 = version + 1;
		pauseTargetParticleSystems._size = 0;
		pauseTargetParticleSystems._version = version2;
		if (size >= 1)
		{
			Array items = pauseTargetParticleSystems._items;
			Array.Clear(items, 0, size);
		}
		GameObject gameObject = get_gameObject();
		gameObject.SetActive(value: false);
	}

	private void VisibleCheck()
	{
		object owner = _owner;
		if (!(owner == null))
		{
			int num;
			if (_isVisible)
			{
				RaceModelController owner2 = _owner;
				num = (((ModelController)(object)owner2).GetVisible() ? 1 : 0);
			}
			else
			{
				num = 0;
			}
			bool isVisibleOld = _isVisibleOld;
			bool flag = (byte)(num & 1) != 0;
			if (isVisibleOld != flag)
			{
				UpdateVisibleInternal(flag);
			}
		}
	}

	public unsafe void ToEnd()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected VT, but got Unknown
		//IL_0058: Expected Ref, but got VT
		MainModule[] loopParticleModules = _loopParticleModules;
		<IsToEnd>k__BackingField = true;
		int num = 0;
		while (true)
		{
			int num2 = loopParticleModules.Length;
			if (num < num2)
			{
				MainModule mainModule = (MainModule)(loopParticleModules + 32);
				num++;
				((MainModule*)mainModule)->set_loop(value: false);
				loopParticleModules = _loopParticleModules;
				continue;
			}
			break;
		}
	}

	private bool CheckCompleteEnd()
	{
		if (<IsToEnd>k__BackingField)
		{
			TrailRenderer[] trailRenderers = _trailRenderers;
			int num = 4;
			int num11 = default;
			int num13 = default;
			while (true)
			{
				int num2 = trailRenderers.Length;
				int num3 = num - 4;
				if (num3 < num2)
				{
					int num4 = num - 4;
					TrailRenderer trailRenderer = trailRenderers[num4];
					float time = trailRenderer.get_time();
					float num5 = 0f - time;
					float num6 = num5 * 0.2f;
					float time2 = time + num6;
					trailRenderer.set_time(time2);
					TrailRenderer[] trailRenderers2 = _trailRenderers;
					int num7 = num - 4;
					TrailRenderer trailRenderer2 = trailRenderers2[num7];
					float time3 = trailRenderer2.get_time();
					if (time3 > 0.1f)
					{
						break;
					}
					trailRenderers = _trailRenderers;
					num++;
					continue;
				}
				ParticleSystem[] particleSystems = _particleSystems;
				int num8 = 0;
				int num10;
				int num12;
				while (true)
				{
					int num9 = particleSystems.Length;
					bool flag = num8 >= num9;
					num10 = num11;
					num12 = num13;
					if (flag)
					{
						break;
					}
					ParticleSystem particleSystem = particleSystems[num8];
					bool flag2 = particleSystem.IsAlive();
					bool flag3 = !flag2;
					bool flag4 = !flag3;
					num10 = num8;
					num12 = num9;
					if (flag4)
					{
						break;
					}
					particleSystems = _particleSystems;
					num8++;
				}
				int num14 = num10 - num12;
				bool flag5 = num14 < 0;
				int num15 = num10 ^ num12;
				int num16 = num10 ^ num14;
				int num17 = num15 & num16;
				bool flag6 = num17 < 0;
				return flag5 == flag6;
			}
		}
		return false;
	}

	public unsafe void SetSpeed(float speed)
	{
		//IL_02a6: Invalid comparison between F4 and I4
		//IL_02b5: Invalid comparison between F4 and I4
		//IL_02c8: Expected Obj, but got F8
		//IL_02d5: Expected Obj, but got F4
		//IL_0317: Expected Obj, but got I4
		//IL_017c: Expected I4, but got VT
		//IL_01a8: Expected Obj, but got I4
		int num = default;
		((MainModule*)(&num))->m_ParticleSystem = null;
		float val = System.Math.Abs(speed);
		float num2 = System.Math.Max(val, 0f);
		float num3 = num2 * 1E-06f;
		float epsilon = Mathf.Epsilon;
		double num4 = (double)epsilon * 8.0;
		float num5 = num3 - (float)num4;
		bool flag = num5 < 0f;
		bool flag2 = num5 == 0f;
		object obj = (double)num3 ^ num4;
		object obj2 = num3 ^ num5;
		object obj3 = obj & obj2;
		bool flag3 = (nint)obj3 < 0;
		bool flag4 = flag == flag3;
		bool flag5 = !flag2;
		object obj4 = flag4 & flag5;
		object obj5 = ~obj4;
		double num6 = ((obj5 != null) ? num4 : ((double)num3));
		float num7 = System.Math.Abs(0f);
		if ((double)num7 < num6)
		{
			Pause();
			return;
		}
		ParticleSystem[] particleSystems = _particleSystems;
		if (particleSystems == null)
		{
			return;
		}
		List<ParticleSystem> pauseTargetParticleSystems = _pauseTargetParticleSystems;
		bool flag6 = pauseTargetParticleSystems == null;
		ParticleSystem[] array = particleSystems;
		if (!flag6)
		{
			int size = pauseTargetParticleSystems._size;
			bool flag7 = size < 1;
			array = particleSystems;
			if (!flag7)
			{
				Resume();
				ParticleSystem[] particleSystems2 = _particleSystems;
				array = particleSystems2;
			}
		}
		int num8 = array.Length;
		if (num8 < 1)
		{
			return;
		}
		((MainModule*)(&num))->m_ParticleSystem = ((MainModule*)(&num))->m_ParticleSystem;
		int num9 = 0;
		while (true)
		{
			ParticleSystem particleSystem = array[num9];
			bool isPlaying = particleSystem.get_isPlaying();
			bool flag8 = !isPlaying;
			((MainModule*)(&num))->m_ParticleSystem = ((MainModule*)(&num))->m_ParticleSystem;
			if (!flag8)
			{
				int value = (int)particleSystem.get_main();
				num.m_value = value;
				((MainModule*)(&num))->set_simulationSpeed(speed);
				((MainModule*)(&num))->m_ParticleSystem = (ParticleSystem)num.m_value;
			}
			num9++;
			if (num8 != num9)
			{
				ParticleSystem[] particleSystems3 = _particleSystems;
				((MainModule*)(&num))->m_ParticleSystem = ((MainModule*)(&num))->m_ParticleSystem;
				array = particleSystems3;
				continue;
			}
			break;
		}
	}

	public void Pause()
	{
		ParticleSystem[] particleSystems = _particleSystems;
		if (particleSystems == null)
		{
			return;
		}
		List<ParticleSystem> pauseTargetParticleSystems = _pauseTargetParticleSystems;
		if (pauseTargetParticleSystems == null)
		{
			return;
		}
		int num = particleSystems.Length;
		if (num < 1)
		{
			return;
		}
		int num2 = 0;
		while (true)
		{
			ParticleSystem particleSystem = particleSystems[num2];
			if (particleSystem.get_isPlaying())
			{
				particleSystem.Pause(withChildren: true);
				List<ParticleSystem> pauseTargetParticleSystems2 = _pauseTargetParticleSystems;
				pauseTargetParticleSystems2.Add(particleSystem);
			}
			num2++;
			if (num != num2)
			{
				particleSystems = _particleSystems;
				continue;
			}
			break;
		}
	}

	public void Resume()
	{
		List<ParticleSystem> pauseTargetParticleSystems = _pauseTargetParticleSystems;
		if (pauseTargetParticleSystems != null)
		{
			int size = pauseTargetParticleSystems._size;
			int num = ~size;
			int num2 = size & num;
			for (int i = 0; num2 != i; i++)
			{
				ParticleSystem particleSystem = pauseTargetParticleSystems.get_Item(i);
				particleSystem.Play(withChildren: true);
				pauseTargetParticleSystems = _pauseTargetParticleSystems;
			}
			List<ParticleSystem> list = default;
			int size2 = list._size;
			int version = list._version;
			int version2 = version + 1;
			list._size = 0;
			list._version = version2;
			if (size2 >= 1)
			{
				Array items = list._items;
				Array.Clear(items, 0, size2);
			}
		}
	}

	public void SetVisible(bool isVisible)
	{
		_isVisible = isVisible;
	}

	public void SetInterlockOwnerUpdateInvisible(bool isInterlockOwnerUpdateInvisible)
	{
		_isInterlockOwnerUpdateInvisible = isInterlockOwnerUpdateInvisible;
	}

	private void UpdateVisibleInternal(bool isVisible)
	{
		UpdateVisible(isVisible);
		if (_isInterlockOwnerUpdateInvisible)
		{
			RaceModelController owner = _owner;
			if (owner._isUpdateInvisible)
			{
				goto IL_009c;
			}
		}
		if (!isVisible)
		{
			Pause();
			return;
		}
		goto IL_009c;
		IL_009c:
		Resume();
	}

	public void UpdateVisible(bool isVisible)
	{
		if (!_isRenderer)
		{
			return;
		}
		UnityEngine.Renderer[] renderer = _renderer;
		int num = renderer.Length;
		if (num >= 1)
		{
			int num2 = 0;
			while (true)
			{
				UnityEngine.Renderer renderer2 = renderer[num2];
				renderer2.set_enabled(isVisible);
				num2++;
				if (num == num2)
				{
					break;
				}
				renderer = _renderer;
			}
		}
		_isVisibleOld = isVisible;
	}
}

using Gallop;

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

using System;
using System.Collections.Generic;
using StandaloneSimulator;
using UnityEngine;

namespace Gallop;

public class SkillEffectPlayer
{
	private const int DELAY_BUFF_SIZE = 16;

	public const float DELAY_ACTIVATE_SEC = 0.5f;

	public const float EFFECT_PLAY_INTERVAL_SEC = 1f;

	public const float LIFE_TIME_NULL = -1f;

	private readonly ISkillEffectPool _effectPool;

	private List<DelayPlayInfo> _delayPlayList = new List<DelayPlayInfo>(16);

	private SkillEffect _playingEffect;

	private float _nextPlayInterval;

	private bool _isInterlockOwnerUpdateInvisible;

	public SkillEffectPlayer(ISkillEffectPool effectPool)
	{
		_effectPool = effectPool;
	}

	public unsafe void PlaySkillEffect(string skillEffectName, RaceModelController owner, float delayTime, float lifeTime)
	{
		//IL_0128: Invalid comparison between F4 and I4
		//IL_0119: Expected VT, but got Ref
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected I4, but got Unknown
		if (delayTime > 0f)
		{
			List<DelayPlayInfo> delayPlayList = _delayPlayList;
			int version = delayPlayList._version;
			DelayPlayInfo[] items = delayPlayList._items;
			int version2 = version + 1;
			delayPlayList._version = version2;
			int size = delayPlayList._size;
			int num = items.Length;
			if (size < num)
			{
				int size2 = size + 1;
				int num2 = size << 5;
				int num3 = items + num2;
				delayPlayList._size = size2;
				_ = 0;
				_ = 1;
				_ = 0;
				_ = 0;
			}
			else
			{
				object obj = default;
				delayPlayList.AddWithResize((DelayPlayInfo)(&obj));
			}
		}
		else
		{
			PlayInternal(skillEffectName, owner, lifeTime);
		}
	}

	private void PlayInternal(string skillEffectName, RaceModelController owner, float lifeTime)
	{
		//IL_00ee: Invalid comparison between F4 and I4
		//IL_0108: Invalid comparison between F4 and I4
		//IL_0126: Expected Obj, but got I4
		float nextPlayInterval = _nextPlayInterval;
		bool flag = nextPlayInterval < 0f;
		bool flag2 = !flag;
		bool flag3 = nextPlayInterval == 0f;
		bool flag4 = !flag3;
		object obj = flag2 & flag4;
		if (obj != null)
		{
			return;
		}
		Stop();
		ISkillEffectPool effectPool = _effectPool;
		SkillEffect skillEffect = effectPool.Borrow(skillEffectName);
		if (!(skillEffect == null))
		{
			_playingEffect = skillEffect;
			if (skillEffect != null)
			{
				SkillEffect playingEffect = _playingEffect;
				bool isInterlockOwnerUpdateInvisible = _isInterlockOwnerUpdateInvisible;
				playingEffect._isInterlockOwnerUpdateInvisible = isInterlockOwnerUpdateInvisible;
				playingEffect.Play(owner, lifeTime);
			}
			_nextPlayInterval = 1f;
		}
	}

	private bool CheckPlayable()
	{
		//IL_0013: Invalid comparison between F4 and I4
		//IL_002d: Invalid comparison between F4 and I4
		float nextPlayInterval = _nextPlayInterval;
		bool flag = nextPlayInterval < 0f;
		bool flag2 = !flag;
		bool flag3 = nextPlayInterval == 0f;
		bool flag4 = !flag2;
		return flag4 | flag3;
	}

	public Transform GetAppearTrnsform()
	{
		object playingEffect = _playingEffect;
		if (playingEffect == null)
		{
			return null;
		}
		SkillEffect playingEffect2 = _playingEffect;
		return playingEffect2.get_AppearTransform();
	}

	public void ClearDelayPlay()
	{
		List<DelayPlayInfo> delayPlayList = _delayPlayList;
		int size = delayPlayList._size;
		int version = delayPlayList._version;
		int version2 = version + 1;
		delayPlayList._size = 0;
		delayPlayList._version = version2;
		if (size >= 1)
		{
			Array items = delayPlayList._items;
			Array.Clear(items, 0, size);
		}
	}

	public void Stop()
	{
		object playingEffect = _playingEffect;
		if (!(playingEffect == null))
		{
			SkillEffect playingEffect2 = _playingEffect;
			playingEffect2.ToEnd();
			playingEffect2.StopSelf();
			ISkillEffectPool effectPool = _effectPool;
			SkillEffect playingEffect3 = _playingEffect;
			effectPool.Return(playingEffect3);
			_playingEffect = null;
			_nextPlayInterval = 0f;
		}
	}

	public void Pause()
	{
		object playingEffect = _playingEffect;
		if (playingEffect != null)
		{
			SkillEffect playingEffect2 = _playingEffect;
			playingEffect2.Pause();
		}
	}

	public void Resume()
	{
		object playingEffect = _playingEffect;
		if (playingEffect != null)
		{
			SkillEffect playingEffect2 = _playingEffect;
			playingEffect2.Resume();
		}
	}

	public void SetSpeed(float speed)
	{
		object playingEffect = _playingEffect;
		if (playingEffect != null)
		{
			SkillEffect playingEffect2 = _playingEffect;
			playingEffect2.SetSpeed(speed);
		}
	}

	public void UpdateVisible(bool isVisible)
	{
		object playingEffect = _playingEffect;
		if (playingEffect != null)
		{
			SkillEffect playingEffect2 = _playingEffect;
			playingEffect2.UpdateVisible(isVisible);
		}
	}

	public void SetInterlockOwnerUpdateInvisible(bool isInterlockOwnerUpdateInvisible)
	{
		_isInterlockOwnerUpdateInvisible = isInterlockOwnerUpdateInvisible;
		object playingEffect = _playingEffect;
		if (playingEffect != null)
		{
			SkillEffect playingEffect2 = _playingEffect;
			playingEffect2._isInterlockOwnerUpdateInvisible = isInterlockOwnerUpdateInvisible;
		}
	}

	public void Update(float deltaTime)
	{
		UpdateDelayPlay(deltaTime);
		UpdatePlaying();
		UpdateElapsedTime(deltaTime);
	}

	private unsafe void UpdateDelayPlay(float deltaTime)
	{
		//IL_0093: Expected I4, but got VT
		//IL_011c: Expected VT, but got Ref
		//IL_0136: Expected F4, but got I4
		//IL_0184: Expected F4, but got I4
		int timeRemain = default;
		((float*)(&timeRemain))->m_value = 0f;
		List<int> list = new List<int>();
		List<DelayPlayInfo> delayPlayList = _delayPlayList;
		int size = delayPlayList._size;
		int num = ~size;
		int num2 = size & num;
		DelayPlayInfo delayPlayInfo = default;
		RaceModelController owner = delayPlayInfo.Owner;
		int value = default;
		((float*)(&value))->m_value = ((float*)(&value))->m_value;
		((float*)(&timeRemain))->m_value = ((float*)(&timeRemain))->m_value;
		List<DelayPlayInfo> list2 = delayPlayList;
		int num3 = 0;
		string skillEffectName = default;
		float lifeTime = default;
		while (num2 != num3)
		{
			delayPlayInfo = list2.get_Item(num3);
			timeRemain.m_value = (int)delayPlayInfo;
			if (StandaloneSimulator.RaceUtil.UpdateTimer(ref *(float*)(&timeRemain), deltaTime))
			{
				PlayInternal(skillEffectName, owner, lifeTime);
				list.Add(num3);
			}
			else
			{
				List<DelayPlayInfo> delayPlayList2 = _delayPlayList;
				value = timeRemain.m_value;
				delayPlayList2.set_Item(num3, (DelayPlayInfo)(&delayPlayInfo));
				delayPlayInfo.Owner = owner;
				((float*)(&value))->m_value = value;
			}
			List<DelayPlayInfo> delayPlayList3 = _delayPlayList;
			num3++;
			owner = delayPlayInfo.Owner;
			((float*)(&value))->m_value = ((float*)(&value))->m_value;
			((float*)(&timeRemain))->m_value = timeRemain.m_value;
			list2 = delayPlayList3;
		}
		int size2 = list2._size;
		int num4 = size2 - 1;
		if (size2 < 1)
		{
			return;
		}
		do
		{
			if (list.Contains(num4))
			{
				List<DelayPlayInfo> delayPlayList4 = _delayPlayList;
				delayPlayList4.RemoveAt(num4);
			}
			num4--;
		}
		while (num4 >= 1);
	}

	private void UpdatePlaying()
	{
		object playingEffect = _playingEffect;
		if (!(playingEffect == null))
		{
			SkillEffect playingEffect2 = _playingEffect;
			if (playingEffect2.<IsCompleteEnd>k__BackingField)
			{
				Stop();
			}
		}
	}

	private void UpdateElapsedTime(float deltaTime)
	{
		object playingEffect = _playingEffect;
		if (!(playingEffect == null))
		{
			float nextPlayInterval = _nextPlayInterval;
			float nextPlayInterval2 = nextPlayInterval - deltaTime;
			_nextPlayInterval = nextPlayInterval2;
		}
	}
}

using Gallop;

public class EffectInfo
{
	public bool IsUsing;

	public SkillEffect SkillEffect;
}

public class EffectCache
{
	public EffectInfo[] InstanceArray;

	public string EffectName;
}

using UnityEngine;

internal class EffectCacheMakeWork
{
	public string EffectName;

	public int Num;

	public GameObject EffectPrefab;
}

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2ILInjected;
using StandaloneSimulator;
using UnityEngine;
using UnityEngine.Rendering;

namespace Gallop;

public class SkillEffectPool : ISkillEffectPool
{
	private EffectCache[] _cacheEffects;

	private readonly int _layer;

	private readonly Transform _parent;

	private List<SetParamMaterial> _drawInMaskMaterialList;

	public SkillEffectPool(int layer, Transform parent)
	{
		_layer = layer;
		_parent = parent;
	}

	public void CreatePool(IRaceHorseAccessor horseAccessor)
	{
		//IL_000e: Expected I, but got Obj
		//IL_001e: Expected Obj, but got I
		//IL_004b: Expected Obj, but got I
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_03e0: Expected Obj, but got I
		//IL_04de: Expected I, but got Obj
		//IL_04ee: Expected Obj, but got I
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_00c9: Expected Obj, but got I
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		//IL_043c: Expected Obj, but got I
		//IL_0139: Expected I, but got Obj
		//IL_0149: Expected Obj, but got I
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected Obj, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected Obj, but got Unknown
		//IL_0331: Expected I, but got Obj
		//IL_0176: Expected Obj, but got I
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected Obj, but got Unknown
		//IL_049d: Expected Obj, but got I
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected Obj, but got Unknown
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Expected Obj, but got Unknown
		List<EffectCacheMakeWork> list = new List<EffectCacheMakeWork>();
		nint num = (nint)horseAccessor;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ X8_v5 (Il2CppClass<Gallop.IRaceHorseAccessor>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_009a;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v71 @ X8_v5 (Il2CppClass<Gallop.IRaceHorseAccessor>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v294 @ X10_v24-8]");
			object obj4 = 0;
			if (obj4 == typeof(IRaceHorseAccessor))
			{
				break;
			}
			obj--;
			obj3 += 16;
			if ((nint)obj != 1)
			{
				continue;
			}
			goto IL_009a;
		}
		goto IL_0402;
		IL_0402:
		int horseNumber = horseAccessor.GetHorseNumber();
		if (horseNumber >= 1)
		{
			int num2 = 0;
			do
			{
				nint num3 = (nint)horseAccessor;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v445 @ X8_v20 (Il2CppClass<Gallop.IRaceHorseAccessor>)+12E]");
				object obj5 = 0;
				if (obj5 == null)
				{
					goto IL_0118;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v445 @ X8_v20 (Il2CppClass<Gallop.IRaceHorseAccessor>)+B0]");
				object obj6 = 0;
				object obj7 = obj6 + 8;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v490 @ X10_v19-8]");
					object obj8 = 0;
					if (obj8 != typeof(IRaceHorseAccessor))
					{
						obj5--;
						obj7 += 16;
						if ((nint)obj5 != 1)
						{
							continue;
						}
						goto IL_0118;
					}
					break;
				}
				goto IL_045e;
				IL_04bf:
				IHorseRaceInfo horseInfo;
				SkillManager skillManager = horseInfo.get_SkillManager();
				SkillBase[] skillArray = skillManager._skillArray;
				int num4 = skillArray.Length;
				if (num4 >= 1)
				{
					int num5 = 0;
					int num6;
					do
					{
						SkillBase skill = skillArray[num5];
						MakeEffectCacheWorkSkill(list, skill, horseAccessor);
						num6 = skillArray.Length;
						num5++;
					}
					while (num5 < num6);
				}
				goto IL_0276;
				IL_0276:
				num2++;
				continue;
				IL_0118:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
				goto IL_045e;
				IL_045e:
				horseInfo = horseAccessor.GetHorseInfo(num2);
				if (horseInfo == null)
				{
					goto IL_0276;
				}
				nint num7 = (nint)horseInfo;
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v543 @ X8_v24 (Il2CppClass<Gallop.IHorseRaceInfo>)+12E]");
				object obj9 = 0;
				if (obj9 == null)
				{
					goto IL_01c5;
				}
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v543 @ X8_v24 (Il2CppClass<Gallop.IHorseRaceInfo>)+B0]");
				object obj10 = 0;
				object obj11 = obj10 + 8;
				while (true)
				{
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v628 @ X10_v14-8]");
					object obj12 = 0;
					if (obj12 == typeof(IHorseRaceInfo))
					{
						break;
					}
					obj9--;
					obj11 += 16;
					if ((nint)obj9 != 1)
					{
						continue;
					}
					goto IL_01c5;
				}
				goto IL_04bf;
				IL_01c5:
				Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
				goto IL_04bf;
			}
			while (num2 != horseNumber);
		}
		int size = list._size;
		EffectCache[] array = (_cacheEffects = new EffectCache[size]);
		int num8 = 0;
		while (true)
		{
			int num9 = array.Length;
			if (num8 < num9)
			{
				EffectCacheMakeWork work = list.get_Item(num8);
				EffectCache effectCache = CreateEffectCache(work);
				if (effectCache != null)
				{
					nint num10 = (nint)array;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v649 @ X8_v18 (Il2CppClass<EffectCache[]>)+40]");
					int index = 0;
					EffectCacheMakeWork effectCacheMakeWork = ((List<EffectCacheMakeWork>)(object)effectCache).get_Item(index);
					if (effectCacheMakeWork == null)
					{
						break;
					}
				}
				array[num8] = effectCache;
				array = _cacheEffects;
				num8++;
				continue;
			}
			CreateDrawInMaskMaterials(list);
			return;
		}
		throw new ArrayTypeMismatchException();
		IL_009a:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_0402;
	}

	private EffectCache CreateEffectCache(EffectCacheMakeWork work)
	{
		int num = work.Num;
		EffectCache effectCache = new EffectCache();
		string effectName = work.EffectName;
		effectCache.EffectName = effectName;
		EffectInfo[] array = (effectCache.InstanceArray = new EffectInfo[num]);
		if (num >= 1)
		{
			int num2 = 0;
			do
			{
				EffectInfo effectInfo = new EffectInfo();
				effectInfo.IsUsing = false;
				object effectPrefab = work.EffectPrefab;
				if (effectPrefab != null)
				{
					object effectPrefab2 = work.EffectPrefab;
					object obj = UnityEngine.Object.Instantiate<GameObject>(effectPrefab2);
					InitializeEffectObject((GameObject)obj);
					object obj2 = (effectInfo.SkillEffect = (SkillEffect)((GameObject)obj).AddComponent<SkillEffect>());
					string effectName2 = work.EffectName;
					((SkillEffect)obj2).Initialize(effectName2);
				}
				array[num2] = effectInfo;
				num2++;
			}
			while (num != num2);
		}
		return effectCache;
	}

	private void CreateDrawInMaskMaterials(List<EffectCacheMakeWork> effectWorkList)
	{
		//IL_0048: Expected I, but got Obj
		//IL_0082: Expected Obj, but got I
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected I4, but got Unknown
		//IL_00d8: Expected Obj, but got I
		//IL_00e7: Expected I, but got Obj
		//IL_0121: Expected Obj, but got I
		//IL_0131: Expected Obj, but got I
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected Obj, but got Unknown
		//IL_015f: Expected Obj, but got I
		//IL_016f: Expected Obj, but got I
		//IL_01db: Expected Obj, but got I
		//IL_01f0: Expected Obj, but got I
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Expected I, but got Unknown
		//IL_01b2: Expected I4, but got Obj
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected I4, but got Unknown
		List<SetParamMaterial> drawInMaskMaterialList = new List<SetParamMaterial>();
		_drawInMaskMaterialList = drawInMaskMaterialList;
		int size = effectWorkList._size;
		if (size < 1)
		{
			return;
		}
		int num = 0;
		nint num2 = (nint)typeof(List<SetParamMaterial>);
		do
		{
			EffectCacheMakeWork effectCacheMakeWork = effectWorkList.get_Item(num);
			GameObject effectPrefab = effectCacheMakeWork.EffectPrefab;
			object componentsInChildren = effectPrefab.GetComponentsInChildren<UnityEngine.Renderer>();
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ X0_v13 (System.Object)+18]");
			object obj = 0;
			if ((nint)obj >= 1)
			{
				int num3 = 0;
				bool flag;
				do
				{
					int num4 = num3 << 3;
					int num5 = componentsInChildren + num4;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v183 @ X8_v14 (System.Int32)+20]");
					UnityEngine.Renderer renderer = (UnityEngine.Renderer)0;
					num2 = (nint)_drawInMaskMaterialList;
					Material sharedMaterial = renderer.get_sharedMaterial();
					SetParamMaterial item = new SetParamMaterial(sharedMaterial, needReleaseMaterial: false);
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ X23_v8 (Il2CppClass<System.Collections.Generic.List`1<Gallop.SetParamMaterial>>)+1C]");
					object obj2 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ X23_v8 (Il2CppClass<System.Collections.Generic.List`1<Gallop.SetParamMaterial>>)+10]");
					object obj3 = 0;
					nint num6 = 0;
					object obj4 = obj2 + 1;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v251 @ X23_v8 (Il2CppClass<System.Collections.Generic.List`1<Gallop.SetParamMaterial>>)+18]");
					object obj5 = 0;
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v185 @ X8_v16+18]");
					object obj6 = 0;
					if (System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj5) < System.Runtime.CompilerServices.Unsafe.As<object, UIntPtr>(ref obj6))
					{
						num6 = (nint)(obj5 + 1);
						num4 = obj5 << 3;
						int num7 = obj3 + num4;
					}
					else
					{
						((List<SetParamMaterial>)num2).AddWithResize(item);
					}
					Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v170 @ X0_v13 (System.Object)+18]");
					object obj7 = 0;
					int num8 = num3 + 1;
					flag = num8 < (nint)obj7;
					num3 = num8;
				}
				while (flag);
			}
			num++;
		}
		while (num != size);
	}

	private void InitializeEffectObject(GameObject target)
	{
		int layer = _layer;
		GallopGameObjectExtensions.SetLayerRecursively(target, layer);
		Transform transform = target.get_transform();
		Transform parent = _parent;
		transform.SetParent(parent);
		target.SetActive(value: false);
	}

	private void MakeEffectCacheWorkSkill(List<EffectCacheMakeWork> effectWork, SkillBase skill, IRaceHorseAccessor horseAccessor)
	{
		if (skill == null)
		{
			return;
		}
		List<ISkillDetail> list = skill.<Details>k__BackingField;
		int size = list._size;
		if (size >= 1)
		{
			int num = 0;
			do
			{
				ISkillDetail skillDetail = list.get_Item(num);
				MakeEffectCacheWorkSkillDetail(effectWork, skillDetail, horseAccessor);
				num++;
			}
			while (size != num);
		}
	}

	private void MakeEffectCacheWorkSkillDetail(List<EffectCacheMakeWork> effectWork, ISkillDetail skillDetail, IRaceHorseAccessor horseAccessor)
	{
		if (skillDetail != null)
		{
			string activateEffectName = skillDetail.get_ActivateEffectName();
			if (!string.IsNullOrEmpty(activateEffectName))
			{
				string activateEffectName2 = skillDetail.get_ActivateEffectName();
				EffectCacheMakeWork effectCacheMakeWork = ((SkillEffectPool)(object)activateEffectName2).FindOrAddEffectCacheMakeWork(effectWork, activateEffectName2);
				int num = effectCacheMakeWork.Num;
				int horseNumber = horseAccessor.GetHorseNumber();
				int num2 = num + 1;
				int num3 = ((num2 < horseNumber) ? (num + 1) : horseNumber);
				effectCacheMakeWork.Num = num3;
			}
			string skillEffectName = skillDetail.get_SkillEffectName();
			if (!string.IsNullOrEmpty(skillEffectName))
			{
				string skillEffectName2 = skillDetail.get_SkillEffectName();
				EffectCacheMakeWork effectCacheMakeWork2 = ((SkillEffectPool)(object)skillEffectName2).FindOrAddEffectCacheMakeWork(effectWork, skillEffectName2);
				int horseNumber2 = horseAccessor.GetHorseNumber();
				effectCacheMakeWork2.Num = horseNumber2;
			}
		}
	}

	private unsafe EffectCacheMakeWork FindOrAddEffectCacheMakeWork(List<EffectCacheMakeWork> effectWork, string effectName)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Ref, but got Unknown
		EffectCacheMakeWork effectCacheMakeWork = FindEffectCacheMakeWork(effectWork, effectName);
		bool flag = effectCacheMakeWork == null;
		bool flag2 = !flag;
		EffectCacheMakeWork result = effectCacheMakeWork;
		if (!flag2)
		{
			EffectCacheMakeWork effectCacheMakeWork2 = new EffectCacheMakeWork();
			effectCacheMakeWork2.EffectName = effectName;
			effectCacheMakeWork2.Num = 0;
			RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
			RaceLoaderManager raceLoaderManager = instance.<RaceLoader>k__BackingField;
			Dictionary<string, GameObject> skillEffectPrefabDic = raceLoaderManager.get_SkillEffectPrefabDic();
			bool flag3 = skillEffectPrefabDic.TryGetValue(effectName, out *(GameObject*)(effectCacheMakeWork2 + 32));
			effectWork.Add(effectCacheMakeWork2);
		}
		return result;
	}

	private static EffectCacheMakeWork FindEffectCacheMakeWork(List<EffectCacheMakeWork> effectWork, string effectName)
	{
		//IL_00d1: Expected Obj, but got I4
		//IL_007e: Expected I4, but got Obj
		int size = effectWork._size;
		if (size < 1)
		{
			goto IL_00b9;
		}
		int num = 0;
		int num2;
		while (true)
		{
			EffectCacheMakeWork effectCacheMakeWork = effectWork.get_Item(num);
			string effectName2 = effectCacheMakeWork.EffectName;
			bool flag = effectName2 == effectName;
			bool flag2 = !flag;
			bool flag3 = !flag2;
			num2 = (int)effectCacheMakeWork;
			if (flag3)
			{
				break;
			}
			num++;
			if (size != num)
			{
				continue;
			}
			goto IL_00b9;
		}
		goto IL_00cc;
		IL_00cc:
		return (EffectCacheMakeWork)num2;
		IL_00b9:
		num2 = 0;
		goto IL_00cc;
	}

	private EffectInfo FindInfo(SkillEffect skillEffect)
	{
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected I4, but got Unknown
		//IL_013c: Expected Obj, but got I
		//IL_0201: Expected Obj, but got I4
		EffectCache[] cacheEffects = _cacheEffects;
		int num = cacheEffects.Length;
		if (num >= 1)
		{
			int num2 = 0;
			int num9 = default;
			while (true)
			{
				EffectCache effectCache = cacheEffects[num2];
				string effectName = effectCache.EffectName;
				string b = skillEffect.<EffectName>k__BackingField;
				if (!(effectName != b))
				{
					EffectInfo[] instanceArray = effectCache.InstanceArray;
					int num3 = instanceArray.Length;
					if (num3 >= 1)
					{
						int num4 = 0;
						bool flag;
						do
						{
							int num5 = num4 << 3;
							int num6 = instanceArray + num5;
							int value = (num6 + 32).m_value;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v160 @ X8_v16 (System.Int32)+18]");
							object x = 0;
							if (!(x == skillEffect))
							{
								int num7 = instanceArray.Length;
								int num8 = num4 + 1;
								flag = num8 < num7;
								num4 = num8;
								continue;
							}
							return (EffectInfo)num9.m_value;
						}
						while (flag);
					}
				}
				num2++;
				if (num2 == num)
				{
					break;
				}
				cacheEffects = _cacheEffects;
			}
		}
		return null;
	}

	private EffectInfo FindEmptyInfo(string effectName)
	{
		EffectCache[] cacheEffects = _cacheEffects;
		int num = 0;
		EffectInfo effectInfo;
		while (true)
		{
			int num2 = cacheEffects.Length;
			if (num < num2)
			{
				EffectCache effectCache = cacheEffects[num];
				string effectName2 = effectCache.EffectName;
				if (!(effectName2 != effectName))
				{
					EffectInfo[] instanceArray = effectCache.InstanceArray;
					int num3 = instanceArray.Length;
					if (num3 >= 1)
					{
						int num4 = 0;
						while (true)
						{
							effectInfo = instanceArray[num4];
							if (!effectInfo.IsUsing)
							{
								break;
							}
							int num5 = num4 + 1;
							bool flag = num3 != num5;
							num4 = num5;
							if (!flag)
							{
								goto IL_013a;
							}
						}
						break;
					}
				}
				goto IL_013a;
			}
			effectInfo = null;
			break;
			IL_013a:
			cacheEffects = _cacheEffects;
			num++;
		}
		return effectInfo;
	}

	public void ReleasePool()
	{
		SetParamMaterial drawInMaskMaterialList = (SetParamMaterial)(object)_drawInMaskMaterialList;
		if (drawInMaskMaterialList != null)
		{
			string cacheMaterialName = drawInMaskMaterialList._cacheMaterialName;
			if ((nint)cacheMaterialName >= 1)
			{
				List<SetParamMaterial> list = (List<SetParamMaterial>)(object)drawInMaskMaterialList;
				int num = 0;
				while (true)
				{
					SetParamMaterial setParamMaterial = list.get_Item(num);
					setParamMaterial.Release();
					num++;
					if ((nint)cacheMaterialName == num)
					{
						break;
					}
					list = _drawInMaskMaterialList;
				}
			}
			_drawInMaskMaterialList = null;
		}
		EffectCache[] cacheEffects = _cacheEffects;
		if (cacheEffects == null)
		{
			return;
		}
		int num2 = cacheEffects.Length;
		if (num2 >= 1)
		{
			int num3 = 0;
			int num7;
			do
			{
				EffectCache effectCache = cacheEffects[num3];
				EffectInfo[] instanceArray = effectCache.InstanceArray;
				int num4 = 0;
				while (true)
				{
					int num5 = instanceArray.Length;
					if (num4 >= num5)
					{
						break;
					}
					EffectInfo effectInfo = instanceArray[num4];
					Component skillEffect = effectInfo.SkillEffect;
					GameObject gameObject = skillEffect.get_gameObject();
					UnityEngine.Object.Destroy(gameObject);
					instanceArray = effectCache.InstanceArray;
					EffectInfo effectInfo2 = instanceArray[num4];
					int num6 = num4 + 1;
					effectInfo2.SkillEffect = null;
					num4 = num6;
				}
				num7 = cacheEffects.Length;
				num3++;
			}
			while (num3 < num7);
		}
		_cacheEffects = null;
	}

	public SkillEffect Borrow(string effectName)
	{
		EffectInfo effectInfo = FindEmptyInfo(effectName);
		bool flag = effectInfo == null;
		SkillEffect result = (SkillEffect)(object)effectInfo;
		if (!flag)
		{
			result = effectInfo.SkillEffect;
			effectInfo.IsUsing = true;
		}
		return result;
	}

	public void Return(SkillEffect target)
	{
		EffectInfo effectInfo = FindInfo(target);
		if (effectInfo != null)
		{
			SkillEffect skillEffect = effectInfo.SkillEffect;
			effectInfo.IsUsing = false;
			GameObject gameObject = skillEffect.get_gameObject();
			gameObject.SetActive(value: false);
		}
	}

	public void StartWarmUp()
	{
		//IL_00a5: Expected I4, but got Obj
		//IL_00b4: Expected Obj, but got I4
		//IL_00f5: Expected Obj, but got I4
		//IL_00fe: Expected Obj, but got I4
		EffectCache[] cacheEffects = _cacheEffects;
		if (cacheEffects == null)
		{
			return;
		}
		int num = 0;
		int num2 = 243650560;
		while (true)
		{
			int num3 = cacheEffects.Length;
			if (num >= num3)
			{
				break;
			}
			EffectCache effectCache = cacheEffects[num];
			EffectInfo[] instanceArray = effectCache.InstanceArray;
			int num4 = instanceArray.Length;
			if (num4 >= 1)
			{
				int num5 = 0;
				bool flag;
				do
				{
					EffectInfo effectInfo = instanceArray[num5];
					num2 = (int)effectInfo.SkillEffect;
					if (!(num2 == null))
					{
						((Behaviour)num2).set_enabled(value: false);
						GameObject gameObject = ((Component)num2).get_gameObject();
						gameObject.SetActive(value: true);
					}
					int num6 = instanceArray.Length;
					int num7 = num5 + 1;
					flag = num7 < num6;
					num5 = num7;
				}
				while (flag);
			}
			cacheEffects = _cacheEffects;
			num++;
		}
	}

	public void EndWarmUp()
	{
		//IL_00a5: Expected I4, but got Obj
		//IL_00b4: Expected Obj, but got I4
		//IL_00f5: Expected Obj, but got I4
		//IL_00fe: Expected Obj, but got I4
		EffectCache[] cacheEffects = _cacheEffects;
		if (cacheEffects == null)
		{
			return;
		}
		int num = 0;
		int num2 = 243650560;
		while (true)
		{
			int num3 = cacheEffects.Length;
			if (num >= num3)
			{
				break;
			}
			EffectCache effectCache = cacheEffects[num];
			EffectInfo[] instanceArray = effectCache.InstanceArray;
			int num4 = instanceArray.Length;
			if (num4 >= 1)
			{
				int num5 = 0;
				bool flag;
				do
				{
					EffectInfo effectInfo = instanceArray[num5];
					num2 = (int)effectInfo.SkillEffect;
					if (!(num2 == null))
					{
						((Behaviour)num2).set_enabled(value: true);
						GameObject gameObject = ((Component)num2).get_gameObject();
						gameObject.SetActive(value: false);
					}
					int num6 = instanceArray.Length;
					int num7 = num5 + 1;
					flag = num7 < num6;
					num5 = num7;
				}
				while (flag);
			}
			cacheEffects = _cacheEffects;
			num++;
		}
	}

	public void SetStencilMask(int? stencilId, CompareFunction? stencilComp, StencilOp? stencilOp)
	{
		List<SetParamMaterial> drawInMaskMaterialList = _drawInMaskMaterialList;
		if (drawInMaskMaterialList == null)
		{
			return;
		}
		int size = drawInMaskMaterialList._size;
		if (size < 1)
		{
			return;
		}
		int num = 0;
		while (true)
		{
			SetParamMaterial setParamMaterial = drawInMaskMaterialList.get_Item(num);
			setParamMaterial.SetMaterialParams(stencilId, stencilComp, stencilOp);
			num++;
			if (size != num)
			{
				drawInMaskMaterialList = _drawInMaskMaterialList;
				continue;
			}
			break;
		}
	}

	public void ResetStencilMask()
	{
		List<SetParamMaterial> drawInMaskMaterialList = _drawInMaskMaterialList;
		if (drawInMaskMaterialList == null)
		{
			return;
		}
		int size = drawInMaskMaterialList._size;
		if (size < 1)
		{
			return;
		}
		int num = 0;
		while (true)
		{
			SetParamMaterial setParamMaterial = drawInMaskMaterialList.get_Item(num);
			setParamMaterial.ResetMaterialParams();
			num++;
			if (size != num)
			{
				drawInMaskMaterialList = _drawInMaskMaterialList;
				continue;
			}
			break;
		}
	}
}

using UnityEngine.Rendering;

namespace Gallop;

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

using System;
using System.Collections.Generic;
using StandaloneSimulator;

namespace Gallop;

public class SkillModifierReceiver
{
	private Dictionary<SkillModifierParam, List<ISkillParamModifier>> _modifier;

	private Dictionary<SkillModifierParam, List<ISkillParamModifier>> _oneTimeSkillModifier;

	public float ApplyModifier(SkillModifierParam type, float value)
	{
		global::Enumerator<ISkillParamModifier> enumerator = default;
		enumerator._current = null;
		enumerator = default;
		Dictionary<SkillModifierParam, List<ISkillParamModifier>> modifier = _modifier;
		if (modifier.TryGetValue(type, out var value2))
		{
			enumerator = value2.GetEnumerator();
			while (enumerator.MoveNext())
			{
				ISkillParamModifier current = enumerator._current;
				float num = current.Apply(value);
			}
			enumerator.Dispose();
			return value;
		}
		return value;
	}

	public bool ApplyModifier(SkillModifierParam type, bool value)
	{
		global::Enumerator<ISkillParamModifier> enumerator = new global::Enumerator<ISkillParamModifier>
		{
			_current = null
		};
		Dictionary<SkillModifierParam, List<ISkillParamModifier>> modifier = _modifier;
		if (modifier.TryGetValue(type, out var value2))
		{
			enumerator = value2.GetEnumerator();
			bool flag = value;
			while (enumerator.MoveNext())
			{
				ISkillParamModifier current = enumerator._current;
				bool flag2 = current.Apply(flag);
				flag = flag2;
			}
			enumerator.Dispose();
			return flag;
		}
		return value;
	}

	public float ApplyOneTimeSkillModifier(SkillModifierParam type, float value)
	{
		Dictionary<SkillModifierParam, List<ISkillParamModifier>> oneTimeSkillModifier = _oneTimeSkillModifier;
		float result;
		if (oneTimeSkillModifier.TryGetValue(type, out var value2))
		{
			int size = value2._size;
			if (size >= 1)
			{
				global::Enumerator<ISkillParamModifier> enumerator = value2.GetEnumerator();
				ISkillParamModifier current = enumerator._current;
				enumerator._current = current;
				while (enumerator.MoveNext())
				{
					ISkillParamModifier current2 = enumerator._current;
					float num = current2.Apply(value);
				}
				enumerator.Dispose();
				result = value;
				int size2 = value2._size;
				int version = value2._version;
				int version2 = version + 1;
				value2._size = 0;
				value2._version = version2;
				if (size2 >= 1)
				{
					ISkillParamModifier[] items = value2._items;
					Array.Clear(items, 0, size2);
				}
				goto IL_0159;
			}
		}
		result = value;
		goto IL_0159;
		IL_0159:
		return result;
	}

	public SkillModifierReceiver()
	{
		Dictionary<SkillModifierParam, List<ISkillParamModifier>> modifier = new Dictionary<SkillModifierParam, List<ISkillParamModifier>>();
		_modifier = modifier;
		Dictionary<SkillModifierParam, List<ISkillParamModifier>> dictionary = new Dictionary<SkillModifierParam, List<ISkillParamModifier>>();
		dictionary..ctor();
		_oneTimeSkillModifier = dictionary;
		base..ctor();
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

using System;
using Cpp2ILInjected;
using Cute.Cri;
using StandaloneSimulator;
using UnityEngine;

namespace Gallop;

public class SkillSEPlayer
{
	private const string SKILL_SE_CUE_SHEET_NAME = "snd_sfx_race_000";

	public const SEPriority ACTIVATE_PRIORITY = default(SEPriority);

	public const SEPriority MAIN_PRIORITY = default(SEPriority);

	private DelayPlayInfo _delayPlayInfo;

	private AudioPlayback _playingSE;

	private float _nextPlayInterval;

	private SEPriority _priority;

	private SkillEffectPlayer _effectPlayer;

	private float _minDistance;

	private float _maxDistance;

	private IHorseRaceInfo _ownerInfo;

	public SkillSEPlayer(IHorseRaceInfo owner)
	{
		_ownerInfo = owner;
	}

	public void Play(string cueName, float delayTime, SkillEffectPlayer effectPlayer, SEPriority priority)
	{
		//IL_0018: Invalid comparison between F4 and I4
		//IL_0032: Invalid comparison between F4 and I4
		//IL_0050: Expected Obj, but got I4
		//IL_01d6: Invalid comparison between F4 and I4
		//IL_0143: Expected VT, but got F4
		if (string.IsNullOrEmpty(cueName))
		{
			return;
		}
		float nextPlayInterval = _nextPlayInterval;
		bool flag = nextPlayInterval < 0f;
		bool flag2 = !flag;
		bool flag3 = nextPlayInterval == 0f;
		bool flag4 = !flag3;
		object obj = flag2 & flag4;
		if (obj != null)
		{
			return;
		}
		_priority = priority;
		SkillEffectPlayer effectPlayer2 = default;
		_effectPlayer = effectPlayer2;
		if (MonoSingleton<RaceManager>.HasInstance())
		{
			RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
			RaceLoaderManager raceLoaderManager = instance.<RaceLoader>k__BackingField;
			RaceSoundParamData raceSoundParamData = raceLoaderManager.get_RaceSoundParamData();
			bool flag5 = raceSoundParamData != null;
			bool flag6 = !flag5;
			effectPlayer2 = null;
			if (!flag6)
			{
				float nearMinDistance = raceSoundParamData.NearMinDistance;
				float nearMaxDistance = raceSoundParamData.NearMaxDistance;
				_minDistance = nearMinDistance;
				_maxDistance = nearMaxDistance;
				effectPlayer2 = null;
			}
		}
		if (delayTime > 0f)
		{
			_delayPlayInfo = (DelayPlayInfo)delayTime;
			_ = 0;
			_ = 0;
			_ = 1;
			_ = 0;
		}
		else
		{
			PlayInternal(cueName);
		}
		float nextPlayInterval2 = delayTime + 1f;
		_nextPlayInterval = nextPlayInterval2;
	}

	private unsafe void PlayInternal(string cueName)
	{
		OnStop();
		SkillEffectPlayer effectPlayer = _effectPlayer;
		Transform trans3d;
		if (effectPlayer != null)
		{
			Transform appearTrnsform = effectPlayer.GetAppearTrnsform();
			bool flag = appearTrnsform == null;
			bool flag2 = !flag;
			trans3d = appearTrnsform;
			if (!flag2)
			{
				bool flag3 = MonoSingleton<RaceManager>.HasInstance();
				bool flag4 = !flag3;
				trans3d = appearTrnsform;
				if (!flag4)
				{
					RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
					IHorseRaceInfo ownerInfo = _ownerInfo;
					IRaceView raceView = instance.<RaceView>k__BackingField;
					int horseIndex = ownerInfo.get_HorseIndex();
					Transform modelTransform = raceView.GetModelTransform(horseIndex);
					trans3d = modelTransform;
				}
			}
		}
		else
		{
			trans3d = null;
		}
		AudioManager instance2 = MonoSingleton<AudioManager>.get_Instance();
		float minDistance = _minDistance;
		float maxDistance = _maxDistance;
		SEPriority priority = _priority;
		int selectorInfo = 0;
		AudioPlayback playingSE = instance2.PlaySe("snd_sfx_race_000", cueName, loop: false, 0f, trans3d, 0f, minDistance, maxDistance, 0f, 0f, 1f, 0f, 0f, 0f, useLowLatencyVoicePool: false, 1f, (int)priority, AutoStopType.None, out *(SelectorInfo*)(&selectorInfo));
		int num = playingSE.<AtomSourceListIndex>k__BackingField;
		string text = playingSE.<CueName>k__BackingField;
		_playingSE = playingSE;
	}

	private bool CheckPlayable()
	{
		//IL_0013: Invalid comparison between F4 and I4
		//IL_002d: Invalid comparison between F4 and I4
		float nextPlayInterval = _nextPlayInterval;
		bool flag = nextPlayInterval < 0f;
		bool flag2 = !flag;
		bool flag3 = nextPlayInterval == 0f;
		bool flag4 = !flag2;
		return flag4 | flag3;
	}

	private unsafe void OnStop()
	{
		//IL_0023: Expected VT, but got Ref
		AudioManager instance = MonoSingleton<AudioManager>.get_Instance();
		object obj = default;
		instance.StopSe((AudioPlayback)(&obj), 0f, (System.Action)null, true, Cute.Cri.FadeCurve.Linear);
		_nextPlayInterval = 0f;
	}

	public void Stop()
	{
		OnStop();
		_effectPlayer = null;
	}

	public void Update(float deltaTime)
	{
		UpdateDelayPlay(deltaTime);
		float nextPlayInterval = _nextPlayInterval;
		float val = nextPlayInterval - deltaTime;
		float nextPlayInterval2 = System.Math.Max(val, 0f);
		_nextPlayInterval = nextPlayInterval2;
	}

	private unsafe void UpdateDelayPlay(float deltaTime)
	{
		//IL_0010: Expected Obj, but got I
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Ref, but got Unknown
		//IL_0076: Expected Obj, but got I
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.SkillSEPlayer)+20]");
		object obj = 0;
		if (obj != null && StandaloneSimulator.RaceUtil.UpdateTimer(ref *(float*)(this + 16), deltaTime))
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.SkillSEPlayer)+18]");
			string cueName = (string)0;
			PlayInternal(cueName);
			_ = 0;
		}
	}

	private void UpdateElapsedTime(float deltaTime)
	{
		float nextPlayInterval = _nextPlayInterval;
		float val = nextPlayInterval - deltaTime;
		float nextPlayInterval2 = System.Math.Max(val, 0f);
		_nextPlayInterval = nextPlayInterval2;
	}
}

using System;

namespace Gallop;

public class SkillView : ISkillView
{
	private const float SKILL_EFFECT_LIFETIME = 2f;

	private readonly IHorseRaceInfo _ownerInfo;

	private SkillEffectPlayer _effectPlayerActivate;

	private SkillEffectPlayer _effectPlayerSkill;

	private SkillSEPlayer _sePlayerActivate;

	private SkillSEPlayer _sePlayerMain;

	public SkillView(IHorseRaceInfo owner)
	{
		_ownerInfo = owner;
	}

	public void Update(float deltaTime)
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.Update(deltaTime);
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.Update(deltaTime);
		SkillSEPlayer sePlayerActivate = _sePlayerActivate;
		sePlayerActivate.UpdateDelayPlay(deltaTime);
		float nextPlayInterval = sePlayerActivate._nextPlayInterval;
		float val = nextPlayInterval - deltaTime;
		float nextPlayInterval2 = System.Math.Max(val, 0f);
		sePlayerActivate._nextPlayInterval = nextPlayInterval2;
		SkillSEPlayer sePlayerMain = _sePlayerMain;
		sePlayerMain.UpdateDelayPlay(deltaTime);
		float nextPlayInterval3 = sePlayerMain._nextPlayInterval;
		float val2 = nextPlayInterval3 - deltaTime;
		float nextPlayInterval4 = System.Math.Max(val2, 0f);
		sePlayerMain._nextPlayInterval = nextPlayInterval4;
	}

	public void InitSkillEffect(ISkillEffectPool effectPool)
	{
		SkillEffectPlayer effectPlayerActivate = new SkillEffectPlayer(effectPool);
		_effectPlayerActivate = effectPlayerActivate;
		SkillEffectPlayer skillEffectPlayer = new SkillEffectPlayer(effectPool);
		skillEffectPlayer..ctor(effectPool);
		_effectPlayerSkill = skillEffectPlayer;
	}

	public void InitSkillSE()
	{
		IHorseRaceInfo ownerInfo = _ownerInfo;
		SkillSEPlayer skillSEPlayer = new SkillSEPlayer();
		skillSEPlayer._ownerInfo = ownerInfo;
		_sePlayerActivate = skillSEPlayer;
		IHorseRaceInfo ownerInfo2 = _ownerInfo;
		SkillSEPlayer skillSEPlayer2 = new SkillSEPlayer();
		skillSEPlayer2..ctor();
		skillSEPlayer2._ownerInfo = ownerInfo2;
		_sePlayerMain = skillSEPlayer2;
	}

	public void PlaySkillEffect(string activateEffectName, string effectName, int targetFlags)
	{
		RaceManager instance = MonoSingleton<RaceManager>.get_Instance();
		IHorseRaceInfo ownerInfo = _ownerInfo;
		IRaceView raceView = instance.<RaceView>k__BackingField;
		int horseIndex = ownerInfo.get_HorseIndex();
		RaceModelController modelController = raceView.GetModelController(horseIndex);
		if (!string.IsNullOrEmpty(activateEffectName))
		{
			SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
			effectPlayerActivate.PlaySkillEffect(activateEffectName, modelController, 0f, -1f);
		}
		if (string.IsNullOrEmpty(effectName))
		{
			return;
		}
		RaceManager instance2 = MonoSingleton<RaceManager>.get_Instance();
		int horseNumber = instance2.GetHorseNumber();
		if (horseNumber < 1)
		{
			return;
		}
		int num = 0;
		do
		{
			int num2 = targetFlags >> num;
			if ((num2 & 1) != 0)
			{
				RaceManager instance3 = MonoSingleton<RaceManager>.get_Instance();
				IHorseRaceInfo horseInfo = instance3.GetHorseInfo(num);
				RaceModelController modelController2 = raceView.GetModelController(num);
				SkillManager skillManager = horseInfo.get_SkillManager();
				skillManager.PlaySkillEffect(effectName, 0.5f, modelController2, 2f);
			}
			num++;
		}
		while (num != horseNumber);
	}

	public void PlaySkillEffect(string effectName, float delayTime, RaceModelController model, float lifeTime)
	{
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.PlaySkillEffect(effectName, model, delayTime, lifeTime);
	}

	public void ClearDelayPlayEffect()
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.ClearDelayPlay();
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.ClearDelayPlay();
	}

	public void StopEffect()
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.Stop();
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.Stop();
	}

	public void PauseEffect()
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.Pause();
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.Pause();
	}

	public void ResumeEffect()
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.Resume();
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.Resume();
	}

	public void SetEffectSpeed(float speed)
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.SetSpeed(speed);
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.SetSpeed(speed);
	}

	public void UpdateEffectVisible(bool isVisible)
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.UpdateVisible(isVisible);
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.UpdateVisible(isVisible);
	}

	public void SetEffectInterlockOwnerUpdateInvisible(bool isInterlockOwnerUpdateInvisible)
	{
		SkillEffectPlayer effectPlayerActivate = _effectPlayerActivate;
		effectPlayerActivate.SetInterlockOwnerUpdateInvisible(isInterlockOwnerUpdateInvisible);
		SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
		effectPlayerSkill.SetInterlockOwnerUpdateInvisible(isInterlockOwnerUpdateInvisible);
	}

	public void PlaySkillSE(string activateCueName, string mainCueName)
	{
		if (!string.IsNullOrEmpty(activateCueName))
		{
			SkillSEPlayer sePlayerActivate = _sePlayerActivate;
			sePlayerActivate.Play(activateCueName, 0f, null, SEPriority.MessagePlate);
		}
		if (!string.IsNullOrEmpty(mainCueName))
		{
			SkillSEPlayer sePlayerMain = _sePlayerMain;
			SkillEffectPlayer effectPlayerSkill = _effectPlayerSkill;
			sePlayerMain.Play(mainCueName, 0.5f, effectPlayerSkill, SEPriority.Skill);
		}
	}

	public void StopSE()
	{
		SkillSEPlayer sePlayerActivate = _sePlayerActivate;
		sePlayerActivate.OnStop();
		sePlayerActivate._effectPlayer = null;
		SkillSEPlayer sePlayerMain = _sePlayerMain;
		sePlayerMain.OnStop();
		sePlayerMain._effectPlayer = null;
	}
}

namespace Gallop;

public class SkillViewNull : ISkillView
{
	public void Update(float deltaTime)
	{
	}

	public void InitSkillEffect(ISkillEffectPool effectPool)
	{
	}

	public void InitSkillSE()
	{
	}

	public void PlaySkillEffect(string activateEffectName, string effectName, int targetFlags)
	{
	}

	public void PlaySkillEffect(string effectName, float delayTime, RaceModelController model, float lifeTime)
	{
	}

	public void ClearDelayPlayEffect()
	{
	}

	public void StopEffect()
	{
	}

	public void PauseEffect()
	{
	}

	public void ResumeEffect()
	{
	}

	public void SetEffectSpeed(float speed)
	{
	}

	public void UpdateEffectVisible(bool isVisible)
	{
	}

	public void SetEffectInterlockOwnerUpdateInvisible(bool isInterlockOwnerUpdateInvisible)
	{
	}

	public void PlaySkillSE(string activateCueName, string mainCueName)
	{
	}

	public void StopSE()
	{
	}
}

namespace Gallop;

public class AroundHorse
{
	public IHorseRaceInfo info;

	public float distanceGap;

	public float distanceGapAbs;

	public float laneGap;

	public float laneGapAbs;

	public bool isBack;

	public float speedGap;

	public float speedGapAbs;

	public float CompeteFightCandidateContinueTime;
}

using System;
using System.IO;
using System.IO.Compression;
using Cpp2ILInjected;

namespace Gallop;

public abstract class CompressUtil
{
	public static byte[] Compress(byte[] unCompressed)
	{
		//IL_05a3: Expected I, but got Obj
		//IL_05b3: Expected Obj, but got I
		//IL_04f5: Expected Obj, but got I
		//IL_008c: Expected Obj, but got I
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		//IL_04c3: Expected Obj, but got I
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected Obj, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected Obj, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected Obj, but got Unknown
		//IL_013e: Expected I, but got Obj
		//IL_014e: Expected Obj, but got I
		//IL_056d: Expected Obj, but got I
		//IL_017b: Expected Obj, but got I
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected Obj, but got Unknown
		//IL_053b: Expected Obj, but got I
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Expected Obj, but got Unknown
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected Obj, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected Obj, but got Unknown
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Expected Obj, but got Unknown
		MemoryStream memoryStream = new MemoryStream();
		GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress);
		gZipStream..ctor(memoryStream, CompressionMode.Compress);
		int count = unCompressed.Length;
		gZipStream.Write(unCompressed, 0, count);
		gZipStream.Close();
		byte[] array = memoryStream.ToArray();
		int num = 0;
		GZipStream gZipStream2 = gZipStream;
		byte[] array2 = array;
		nint num2 = (nint)gZipStream2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v255 @ X8_v11 (Il2CppClass<System.IO.Compression.GZipStream>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_00db;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v255 @ X8_v11 (Il2CppClass<System.IO.Compression.GZipStream>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v340 @ X10_v15-8]");
			object obj4 = 0;
			if (obj4 == typeof(IDisposable))
			{
				break;
			}
			obj--;
			obj3 += 16;
			if ((nint)obj != 1)
			{
				continue;
			}
			goto IL_00db;
		}
		object obj5 = obj3;
		object obj6 = obj5 << 4;
		object obj7 = num2 + obj6;
		object obj8 = obj7 + 312;
		goto IL_04e5;
		IL_04e5:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v371 @ X0_v19+8]");
		Stream stream = (Stream)0;
		((IDisposable)gZipStream2).Dispose();
		int num3;
		byte[] result;
		if (num == 0)
		{
			num3 = 0;
			result = array2;
			if (memoryStream == null)
			{
				goto IL_0503;
			}
			nint num4 = (nint)memoryStream;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v536 @ X8_v5 (Il2CppClass<System.IO.MemoryStream>)+12E]");
			object obj9 = 0;
			if (obj9 == null)
			{
				goto IL_01ca;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v536 @ X8_v5 (Il2CppClass<System.IO.MemoryStream>)+B0]");
			object obj10 = 0;
			object obj11 = obj10 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v621 @ X10_v7-8]");
				object obj12 = 0;
				if (obj12 == typeof(IDisposable))
				{
					break;
				}
				obj9--;
				obj11 += 16;
				if ((nint)obj9 != 1)
				{
					continue;
				}
				goto IL_01ca;
			}
			object obj13 = obj11;
			object obj14 = obj13 << 4;
			object obj15 = num4 + obj14;
			object obj16 = obj15 + 312;
			goto IL_055d;
		}
		throw new OutOfMemoryException();
		IL_01ca:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_055d;
		IL_055d:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v707 @ X0_v11+8]");
		stream = (Stream)0;
		((IDisposable)memoryStream).Dispose();
		goto IL_0503;
		IL_0503:
		if (num3 == 0)
		{
			return result;
		}
		throw new OutOfMemoryException();
		IL_00db:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_04e5;
	}

	public static byte[] UnCompress(byte[] compressed)
	{
		//IL_0a4d: Expected I, but got Obj
		//IL_0a5d: Expected Obj, but got I
		//IL_0907: Expected Obj, but got I
		//IL_00ef: Expected Obj, but got I
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected Obj, but got Unknown
		//IL_08d5: Expected Obj, but got I
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected Obj, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected Obj, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected Obj, but got Unknown
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected Obj, but got Unknown
		//IL_0b2e: Expected I4, but got Obj
		//IL_0937: Expected Obj, but got I4
		//IL_0387: Expected Obj, but got I4
		//IL_0199: Expected I, but got Obj
		//IL_01a9: Expected Obj, but got I
		//IL_01d6: Expected Obj, but got I
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Expected Obj, but got Unknown
		//IL_09bf: Expected I4, but got Obj
		//IL_0955: Expected Obj, but got I
		//IL_0288: Expected I, but got Obj
		//IL_0298: Expected Obj, but got I
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Expected Obj, but got Unknown
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Expected Obj, but got Unknown
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Expected Obj, but got Unknown
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Expected Obj, but got Unknown
		//IL_02c5: Expected Obj, but got I
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Expected Obj, but got Unknown
		//IL_09e5: Expected Obj, but got I
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Expected Obj, but got Unknown
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Expected Obj, but got Unknown
		//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Expected Obj, but got Unknown
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Expected Obj, but got Unknown
		MemoryStream memoryStream = new MemoryStream(compressed);
		GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Decompress);
		gZipStream..ctor(memoryStream, CompressionMode.Decompress);
		MemoryStream memoryStream2 = new MemoryStream();
		byte[] array = new byte[1024];
		while (true)
		{
			int count = array.Length;
			int num = gZipStream.Read(array, 0, count);
			if (num > 0)
			{
				memoryStream2.Write(array, 0, num);
				continue;
			}
			break;
		}
		byte[] array2 = memoryStream2.ToArray();
		int num2 = 0;
		MemoryStream memoryStream3 = memoryStream2;
		GZipStream gZipStream2 = gZipStream;
		byte[] array3 = array2;
		nint num3 = (nint)memoryStream3;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v435 @ X8_v19 (Il2CppClass<System.IO.MemoryStream>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_013e;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v435 @ X8_v19 (Il2CppClass<System.IO.MemoryStream>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v470 @ X10_v23-8]");
			object obj4 = 0;
			if (obj4 == typeof(IDisposable))
			{
				break;
			}
			obj--;
			obj3 += 16;
			if ((nint)obj != 1)
			{
				continue;
			}
			goto IL_013e;
		}
		object obj5 = obj3;
		object obj6 = obj5 << 4;
		object obj7 = num3 + obj6;
		object obj8 = obj7 + 312;
		goto IL_08f7;
		IL_0314:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_0a07;
		IL_0995:
		int num4;
		bool flag = num4 == 0;
		bool flag2 = !flag;
		memoryStream3 = memoryStream2;
		int num5 = (int)array;
		gZipStream2 = gZipStream;
		byte[] result;
		if (!flag2)
		{
			return result;
		}
		throw new OutOfMemoryException();
		IL_0225:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_0977;
		IL_0977:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1044 @ X0_v21+8]");
		num5 = 0;
		((IDisposable)gZipStream2).Dispose();
		goto IL_0915;
		IL_0915:
		int num6;
		bool flag3 = num6 == 0;
		bool flag4 = !flag3;
		memoryStream3 = (MemoryStream)num6;
		if (!flag4)
		{
			num4 = 0;
			result = array3;
			if (memoryStream == null)
			{
				goto IL_0995;
			}
			nint num7 = (nint)memoryStream;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1047 @ X8_v7 (Il2CppClass<System.IO.MemoryStream>)+12E]");
			object obj9 = 0;
			if (obj9 == null)
			{
				goto IL_0314;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1047 @ X8_v7 (Il2CppClass<System.IO.MemoryStream>)+B0]");
			object obj10 = 0;
			object obj11 = obj10 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1126 @ X10_v7-8]");
				object obj12 = 0;
				if (obj12 == typeof(IDisposable))
				{
					break;
				}
				obj9--;
				obj11 += 16;
				if ((nint)obj9 != 1)
				{
					continue;
				}
				goto IL_0314;
			}
			object obj13 = obj11;
			object obj14 = obj13 << 4;
			object obj15 = num7 + obj14;
			object obj16 = obj15 + 312;
			goto IL_0a07;
		}
		byte[] array4 = (byte[])num5;
		throw new OutOfMemoryException();
		IL_0a07:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v1151 @ X0_v13+8]");
		num5 = 0;
		((IDisposable)memoryStream).Dispose();
		goto IL_0995;
		IL_013e:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_08f7;
		IL_08f7:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v514 @ X0_v29+8]");
		array4 = (byte[])0;
		((IDisposable)memoryStream3).Dispose();
		if (num2 == 0)
		{
			num6 = 0;
			bool flag5 = gZipStream2 == null;
			num5 = (int)array4;
			if (flag5)
			{
				goto IL_0915;
			}
			nint num8 = (nint)gZipStream2;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v753 @ X8_v13 (Il2CppClass<System.IO.Compression.GZipStream>)+12E]");
			object obj17 = 0;
			if (obj17 == null)
			{
				goto IL_0225;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v753 @ X8_v13 (Il2CppClass<System.IO.Compression.GZipStream>)+B0]");
			object obj18 = 0;
			object obj19 = obj18 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v952 @ X10_v15-8]");
				object obj20 = 0;
				if (obj20 == typeof(IDisposable))
				{
					break;
				}
				obj17--;
				obj19 += 16;
				if ((nint)obj17 != 1)
				{
					continue;
				}
				goto IL_0225;
			}
			object obj21 = obj19;
			object obj22 = obj21 << 4;
			object obj23 = num8 + obj22;
			object obj24 = obj23 + 312;
			goto IL_0977;
		}
		throw new OutOfMemoryException();
	}
}

using System.Numerics;
using System.Runtime.CompilerServices;
using UnityEngine;

public struct Key
{
	public float[] valueX;

	public float[] valueY;

	public float[] valueZ;

	public UnityEngine.Quaternion[] rotation;

	private UnityEngine.Quaternion[] _rotationTmp;

	[SpecialName]
	public UnityEngine.Quaternion[] get_Rotation()
	{
		//IL_0116: Expected VT, but got I4
		Key key = default;
		UnityEngine.Quaternion[] rotationTmp = key._rotationTmp;
		bool flag = rotationTmp == null;
		UnityEngine.Quaternion[] result = rotationTmp;
		if (flag)
		{
			UnityEngine.Quaternion[] array = key.rotation;
			int num = array.Length;
			UnityEngine.Quaternion[] rotationTmp2 = (UnityEngine.Quaternion[])(object)new System.Numerics.Quaternion[num];
			UnityEngine.Quaternion[] array2 = key.rotation;
			key._rotationTmp = rotationTmp2;
			System.Numerics.Quaternion quaternion = default;
			quaternion.X = quaternion.X;
			int num2 = 0;
			UnityEngine.Quaternion[] array3 = array2;
			while (true)
			{
				int num3 = array3.Length;
				UnityEngine.Quaternion[] rotationTmp3 = key._rotationTmp;
				bool flag2 = num2 >= num3;
				result = rotationTmp3;
				if (flag2)
				{
					break;
				}
				UnityEngine.Quaternion quaternion2 = array3[num2];
				float x = quaternion2.x;
				float y = quaternion2.y;
				float z = quaternion2.z;
				float w = quaternion2.w;
				quaternion = default;
				quaternion = new System.Numerics.Quaternion(x, y, z, w);
				num2++;
				rotationTmp3[num2] = (UnityEngine.Quaternion)0;
				UnityEngine.Quaternion[] array4 = key.rotation;
				quaternion.X = 0f;
				array3 = array4;
			}
		}
		return result;
	}

	[SpecialName]
	public int get_RotationLength()
	{
		Key key = default;
		UnityEngine.Quaternion[] array = key.rotation;
		return array.Length;
	}

	public unsafe UnityEngine.Quaternion GetRotation(int index)
	{
		//IL_0012: Expected I4, but got I8
		//IL_00b3: Expected VT, but got Ref
		//IL_0125: Expected VT, but got Ref
		//IL_00a9: Expected VT, but got Ref
		if ((int)(index & 0x80000000L) == 0)
		{
			Key key = default;
			UnityEngine.Quaternion[] array = key.rotation;
			int num = array.Length;
			if (num > index)
			{
				UnityEngine.Quaternion[] rotationTmp = key._rotationTmp;
				if (rotationTmp != null)
				{
					return (UnityEngine.Quaternion)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
				}
				UnityEngine.Quaternion quaternion = array[index];
				float x = quaternion.x;
				float y = quaternion.y;
				float z = quaternion.z;
				float w = quaternion.w;
				System.Numerics.Quaternion quaternion2 = new System.Numerics.Quaternion(x, y, z, w);
				return (UnityEngine.Quaternion)(&quaternion2);
			}
		}
		return (UnityEngine.Quaternion)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this);
	}
}

using System.Numerics;
using Cpp2ILInjected;
using StandaloneSimulator;
using UnityEngine;

namespace Gallop;

public class CourseLaneAnim : ScriptableObject
{
	public const float LANE_FRAME_NUM = 1000f;

	public float length;

	public int Distance;

	public Key key;

	private unsafe static System.Numerics.Quaternion GetRotation(Key key, float frame)
	{
		//IL_0016: Invalid comparison between F4 and I4
		//IL_003a: Expected F4, but got I8
		//IL_006c: Invalid comparison between I4 and F4
		//IL_00ee: Expected Ref, but got VT
		//IL_009f: Expected I4, but got F4
		//IL_009f: Expected Ref, but got VT
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected I4, but got Unknown
		//IL_00be: Expected Ref, but got VT
		//IL_00d8: Expected VT, but got F4
		//IL_00d8: Expected VT, but got F4
		UnityEngine.Quaternion[] rotation = key.rotation;
		float num = ((frame != 2.139095E+09f) ? frame : 2.1474836E+09f);
		int num2 = rotation.Length;
		int num3 = num2 - 1;
		if ((float)num3 > num)
		{
			float amount = frame - num;
			UnityEngine.Quaternion rotation2 = ((Key*)key)->GetRotation((int)num);
			int index = (int)(num + 1);
			UnityEngine.Quaternion rotation3 = ((Key*)key)->GetRotation(index);
			return (System.Numerics.Quaternion)System.Numerics.Quaternion.Lerp((UnityEngine.Quaternion)frame, (UnityEngine.Quaternion)frame, amount);
		}
		return (System.Numerics.Quaternion)((Key*)key)->GetRotation(num3);
	}

	private unsafe static System.Numerics.Vector3 GetPosition(Key key, float frame)
	{
		//IL_0404: Invalid comparison between F4 and I4
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_042d: Expected Obj, but got Unknown
		//IL_0012: Expected F4, but got I8
		//IL_0468: Expected I, but got Obj
		//IL_0489: Expected VT, but got I
		//IL_0048: Invalid comparison between F4 and I4
		//IL_0083: Invalid comparison between F4 and I4
		//IL_0103: Invalid comparison between I4 and F4
		//IL_00d6: Invalid comparison between F4 and I4
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected I4, but got Unknown
		//IL_01a1: Expected F4, but got I
		//IL_0326: Expected F4, but got I4
		//IL_01fc: Expected F4, but got I4
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Expected I4, but got Unknown
		//IL_0356: Expected F4, but got I
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Expected I4, but got Unknown
		//IL_01ee: Expected F4, but got I
		//IL_027a: Expected Obj, but got F4
		//IL_02be: Expected F4, but got I
		//IL_0381: Expected F4, but got I4
		//IL_02fb: Expected Obj, but got F4
		//IL_0318: Expected F4, but got I
		//IL_0399: Expected Obj, but got F4
		//IL_03b6: Expected F4, but got I
		float num = ((frame != 2.139095E+09f) ? frame : 2.1474836E+09f);
		object obj = num & 0x80000000L;
		nint num14 = default;
		if (obj == null)
		{
			float[] valueX = key.valueX;
			int num2 = valueX.Length;
			if (num < (float)num2)
			{
				float[] valueZ = key.valueZ;
				int num3 = valueZ.Length;
				if (num < (float)num3)
				{
					float[] valueY = key.valueY;
					if (valueY != null)
					{
						int num4 = valueY.Length;
						if (!(num < (float)num4))
						{
							goto IL_045a;
						}
					}
					int num5 = num2 - 1;
					if ((float)num5 > num)
					{
						float x = valueX[num];
						float y = ((valueY == null) ? 0f : valueY[num]);
						float z = valueZ[num];
						System.Numerics.Vector3 vector = default;
						vector.Z = 0f;
						vector.X = 0f;
						vector = new System.Numerics.Vector3(x, y, z);
						float[] valueX2 = key.valueX;
						float num6 = num + 1f;
						object obj2 = num6 << 2;
						object obj3 = (object)valueX2 + obj2;
						float[] valueY2 = key.valueY;
						float x2 = vector.X;
						float y2 = vector.Y;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v483 @ X10_v13+20]");
						float x3 = 0f;
						float z2 = vector.Z;
						float y3;
						if (valueY2 != null)
						{
							object obj4 = num6 << 2;
							object obj5 = (object)valueY2 + obj4;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v488 @ X9_v12+20]");
							y3 = 0f;
						}
						else
						{
							y3 = 0f;
						}
						float[] valueZ2 = key.valueZ;
						object obj6 = num6 << 2;
						object obj7 = (object)valueZ2 + obj6;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v380 @ X8_v17+20]");
						float z3 = 0f;
						float num7 = frame - num;
						float y4 = new System.Numerics.Vector3(x3, y3, z3).Y;
						Cpp2ILHelpers.NoteDecompilerIssue("Method not found @8E0AB4C");
					}
					else
					{
						int num8 = num5 << 2;
						int num9 = valueX + num8;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v452 @ X10_v6 (System.Int32)+20]");
						float x4 = 0f;
						float y5;
						if (valueY != null)
						{
							int num10 = num5 << 2;
							int num11 = valueY + num10;
							Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v470 @ X10_v9 (System.Int32)+20]");
							y5 = 0f;
						}
						else
						{
							y5 = 0f;
						}
						int num12 = num5 << 2;
						int num13 = valueZ + num12;
						Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v379 @ X8_v13 (System.Int32)+20]");
						float z4 = 0f;
						System.Numerics.Vector3 vector2 = new System.Numerics.Vector3(x4, y5, z4);
						num14 = (nint)(&vector2);
					}
					goto IL_0484;
				}
			}
		}
		goto IL_045a;
		IL_0484:
		return (System.Numerics.Vector3)num14;
		IL_045a:
		num14 = (nint)typeof(RaceUtilMath);
		goto IL_0484;
	}

	public unsafe void Sample(out UnityEngine.Vector3 position, out UnityEngine.Quaternion rotation, float time)
	{
		//IL_0017: Expected VT, but got Ref
		//IL_002b: Expected F4, but got I
		//IL_0038: Expected VT, but got Ref
		//IL_005b: Expected F4, but got VT
		Key key = this.key;
		object obj = default;
		System.Numerics.Vector3 position2 = GetPosition((Key)(&obj), time);
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.CourseLaneAnim)+30]");
		float y = 0f;
		object obj2 = default;
		System.Numerics.Quaternion rotation2 = GetRotation((Key)(&obj2), time);
		position.x = time;
		position.y = (float)key;
		float z = default;
		position.z = z;
		rotation.x = time;
		rotation.y = y;
		rotation.z = z;
		float w = default;
		rotation.w = w;
	}

	public unsafe void Sample(out System.Numerics.Vector3 position, out System.Numerics.Quaternion rotation, float time)
	{
		//IL_0017: Expected VT, but got Ref
		//IL_0035: Expected F4, but got VT
		//IL_0052: Expected F4, but got I
		//IL_005f: Expected VT, but got Ref
		Key key = this.key;
		object obj = default;
		System.Numerics.Vector3 position2 = GetPosition((Key)(&obj), time);
		position.X = time;
		position.Y = (float)key;
		float z = default;
		position.Z = z;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [this @ X0 (Gallop.CourseLaneAnim)+30]");
		float y = 0f;
		object obj2 = default;
		System.Numerics.Quaternion rotation2 = GetRotation((Key)(&obj2), time);
		rotation.X = time;
		rotation.Y = y;
		rotation.Z = z;
		float w = default;
		rotation.W = w;
	}

	public float Distance2Time(float distance)
	{
		int distance2 = Distance;
		float num = distance / (float)distance2;
		return num * 1.1488461E+09f;
	}
}

namespace Gallop;

public class CourseSetInfoShared
{
	public int race_id;

	public int course_set;
}

