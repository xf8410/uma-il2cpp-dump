
// ===== chunk: 27 types from umamusume.dll =====
using System;
using System.Collections;
using UnityEngine;

namespace Gallop;

public class ReceViewLegendReplay : RaceViewReplay
{
	private const float SECOND_CUTIN_ZOOMOUT_TIME_OFFSET = 0.8f;

	private const float SECOND_CUTIN_ZOOMOUT_TIME = 0.4f;

	protected override float GetWarmingUpMotionStartTime()
	{
		RaceIntroCameraData raceIntroCameraData = cameraData;
		float playerHorseCameraTime = raceIntroCameraData.PlayerHorseCameraTime;
		return 0f;
	}

	protected override void OnEndSecondCutIn()
	{
		CullingIntro();
		FinalizeGateInCutIn();
		RaceIntroCameraData raceIntroCameraData = cameraData;
		_curPhase = Phase.EventCamera_Player;
		float playerHorseCameraTime = raceIntroCameraData.PlayerHorseCameraTime;
		float phaseTime = playerHorseCameraTime + 0.1f;
		_phaseTime = phaseTime;
	}

	protected override void SetupSecondCutInSecondCameraViewport()
	{
		GateCamera gateCamera = get_GateCamera();
		Rect secondCameraViewport = gateCamera.GetSecondCameraViewport();
		float yMin = secondCameraViewport.m_YMin;
		float height = secondCameraViewport.m_Height;
		RaceIntroCameraData raceIntroCameraData = cameraData;
		float secondCameraViewportXLegend = raceIntroCameraData.SecondCameraViewportXLegend;
		float secondCameraViewportWLegend = raceIntroCameraData.SecondCameraViewportWLegend;
		GateCamera gateCamera2 = get_GateCamera();
		Rect secondCameraViewport2 = default;
		secondCameraViewport2.m_XMin = secondCameraViewportXLegend;
		secondCameraViewport2.m_YMin = yMin;
		secondCameraViewport2.m_Width = secondCameraViewportWLegend;
		secondCameraViewport2.m_Height = height;
		gateCamera2.SetSecondCameraViewport(secondCameraViewport2);
	}

	protected override void ShowSecondCutInHorseUI()
	{
		//IL_00ac: Expected I, but got Obj
		RaceMainViewController raceMainView = _raceMainView;
		IRaceIntroHorseUI raceIntroHorseUI = raceMainView.get_RaceIntroHorseUI();
		raceIntroHorseUI.ShowHorseUI(FocusType.Focus1, InstanceIndex.Instance1);
		RaceMainViewController raceMainView2 = _raceMainView;
		IRaceIntroHorseUI raceIntroHorseUI2 = raceMainView2.get_RaceIntroHorseUI();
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
			float width = ((RectTransform)transform).get_rect().m_Width;
			RaceMainViewController raceMainView3 = _raceMainView;
			IRaceIntroHorseUI raceIntroHorseUI3 = raceMainView3.get_RaceIntroHorseUI();
			float num2 = width / 1980f;
			float x = num2 * -497f;
			raceIntroHorseUI3.SetHorseUIAnchorX(InstanceIndex.Instance1, x);
			RaceMainViewController raceMainView4 = _raceMainView;
			IRaceIntroHorseUI raceIntroHorseUI4 = raceMainView4.get_RaceIntroHorseUI();
			float x2 = num2 * 497f;
			raceIntroHorseUI4.SetHorseUIAnchorX(InstanceIndex.Instance2, x2);
		}
		else
		{
			RaceMainViewController raceMainView5 = _raceMainView;
			IRaceIntroHorseUI raceIntroHorseUI5 = raceMainView5.get_RaceIntroHorseUI();
			raceIntroHorseUI5.SetHorseUIAnchorX(InstanceIndex.Instance1, -270f);
			RaceMainViewController raceMainView6 = _raceMainView;
			IRaceIntroHorseUI raceIntroHorseUI6 = raceMainView6.get_RaceIntroHorseUI();
			raceIntroHorseUI6.SetHorseUIAnchorX(InstanceIndex.Instance2, 270f);
			RaceMainViewController raceMainView7 = _raceMainView;
			IRaceIntroHorseUI raceIntroHorseUI7 = raceMainView7.get_RaceIntroHorseUI();
			raceIntroHorseUI7.SetHorseUIBgWidth(InstanceIndex.Instance1, 516f);
			RaceMainViewController raceMainView8 = _raceMainView;
			IRaceIntroHorseUI raceIntroHorseUI8 = raceMainView8.get_RaceIntroHorseUI();
			raceIntroHorseUI8.SetHorseUIBgWidth(InstanceIndex.Instance2, 516f);
		}
	}

	protected override IEnumerator SecondCutinRoutine()
	{
		<SecondCutinRoutine>d__6 obj = new <SecondCutinRoutine>d__6();
		obj.<>1__state = 0;
		obj.<>4__this = this;
		return obj;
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
		int abilityType = skillData.AbilityType11;
		int floatAbilityValue = skillData.FloatAbilityValue11;
		float abilityValue = Math.MasterInt2Float(floatAbilityValue);
		bool isDebuff = StandaloneSimulator.RaceUtil.IsDebuff((SkillAbilityType)abilityType, abilityValue);
		skillDetail.set_IsDebuff(isDebuff);
		global::SkillData skillData2 = <SkillMaster>k__BackingField;
		int abilityType2 = skillData2.AbilityType11;
		SkillCategory skillCategory = StandaloneSimulator.RaceUtil.GetSkillCategory((SkillAbilityType)abilityType2);
		skillDetail.set_Category(skillCategory);
		global::SkillData skillData3 = <SkillMaster>k__BackingField;
		int abilityType3 = skillData3.AbilityType11;
		SkillIconCategory skillIconCategory = StandaloneSimulator.RaceUtil.GetSkillIconCategory((SkillAbilityType)abilityType3);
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
			<>c CS$<>8__locals0 = <>c.<>9;
			processAbility = (<>c.<>9__16_0 = (SkillAbilityType skillAbilityType, SkillAbilityValueUsage abilityValueUsage, SkillAbilityValueLevelUsage abilityValueLevelUsage, SkillAbilityAdditionalActivateType additionalActivateType, float num, SkillTargetType targetType, int targetValue) =>
			{
			});
		}
		skillData4.ProcessDetail1(processAbility);
		ISkillDetail skillDetail2 = CreateSkillDetail();
		List<ISkillDetail> list3 = <Details>k__BackingField;
		list3.Add(skillDetail2);
		global::SkillData skillData5 = <SkillMaster>k__BackingField;
		int abilityType4 = skillData5.AbilityType21;
		int floatAbilityValue2 = skillData5.FloatAbilityValue21;
		float abilityValue2 = Math.MasterInt2Float(floatAbilityValue2);
		bool isDebuff6 = StandaloneSimulator.RaceUtil.IsDebuff((SkillAbilityType)abilityType4, abilityValue2);
		skillDetail2.set_IsDebuff(isDebuff6);
		global::SkillData skillData6 = <SkillMaster>k__BackingField;
		int abilityType5 = skillData6.AbilityType21;
		SkillCategory skillCategory2 = StandaloneSimulator.RaceUtil.GetSkillCategory((SkillAbilityType)abilityType5);
		skillDetail2.set_Category(skillCategory2);
		global::SkillData skillData7 = <SkillMaster>k__BackingField;
		int abilityType6 = skillData7.AbilityType21;
		SkillIconCategory skillIconCategory2 = StandaloneSimulator.RaceUtil.GetSkillIconCategory((SkillAbilityType)abilityType6);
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
			<>c CS$<>8__locals1 = <>c.<>9;
			processAbility2 = (<>c.<>9__16_1 = (SkillAbilityType skillAbilityType, SkillAbilityValueUsage abilityValueUsage, SkillAbilityValueLevelUsage abilityValueLevelUsage, SkillAbilityAdditionalActivateType additionalActivateType, float num, SkillTargetType targetType, int targetValue) =>
			{
			});
		}
		skillData8.ProcessDetail2(processAbility2);
		ISkillDetail skillDetail3 = CreateSkillDetail();
		List<ISkillDetail> list4 = <Details>k__BackingField;
		list4.Add(skillDetail3);
		global::SkillData skillData9 = <SkillMaster>k__BackingField;
		int abilityType7 = skillData9.AbilityType31;
		int floatAbilityValue3 = skillData9.FloatAbilityValue31;
		float abilityValue3 = Math.MasterInt2Float(floatAbilityValue3);
		bool isDebuff11 = StandaloneSimulator.RaceUtil.IsDebuff((SkillAbilityType)abilityType7, abilityValue3);
		skillDetail3.set_IsDebuff(isDebuff11);
		global::SkillData skillData10 = <SkillMaster>k__BackingField;
		int abilityType8 = skillData10.AbilityType31;
		SkillCategory skillCategory3 = StandaloneSimulator.RaceUtil.GetSkillCategory((SkillAbilityType)abilityType8);
		skillDetail3.set_Category(skillCategory3);
		global::SkillData skillData11 = <SkillMaster>k__BackingField;
		int abilityType9 = skillData11.AbilityType31;
		SkillIconCategory skillIconCategory3 = StandaloneSimulator.RaceUtil.GetSkillIconCategory((SkillAbilityType)abilityType9);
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
			<>c CS$<>8__locals2 = <>c.<>9;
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
			SkillBase[] items = skills._items;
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
using System.Runtime.CompilerServices;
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

	internal unsafe bool <Initialize>b__35_0(ParticleSystem ps)
	{
		//IL_0012: Expected Obj, but got VT
		//IL_002c: Expected native int or pointer, but got Obj
		ParticleSystem particleSystem = (ParticleSystem)ps.get_main();
		bool loop = ((MainModule*)(&particleSystem))->get_loop();
		System.Runtime.CompilerServices.Unsafe.Write(&((MainModule*)(nint)particleSystem)->m_ParticleSystem, particleSystem);
		return loop;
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
		EffectParam effectParam = _effectParam;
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

	public unsafe void Initialize(string effectName)
	{
		int propertyId = ShaderManager.GetPropertyId(PropertyId._LightProbeColor);
		_lightProbeColorPropertyId = propertyId;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		_materialPropertyBlock = materialPropertyBlock;
		<EffectName>k__BackingField = effectName;
		if ((_effectParam = GetComponent<EffectParam>()) == null)
		{
			GameObject gameObject = get_gameObject();
			EffectParam effectParam = (_effectParam = gameObject.AddComponent<EffectParam>());
			TransFormParam[] transFormParam = new TransFormParam[1];
			effectParam._transFormParam = transFormParam;
			EffectParam effectParam2 = _effectParam;
			TransFormParam[] transFormParam2 = effectParam2._transFormParam;
			TransFormParam transFormParam3 = new TransFormParam();
			if (transFormParam3 != null)
			{
			}
			transFormParam2[0] = transFormParam3;
			EffectParam effectParam3 = _effectParam;
			TransFormParam[] transFormParam4 = effectParam3._transFormParam;
			TransFormParam transFormParam5 = transFormParam4[0];
			GameObject gameObject2 = get_gameObject();
			transFormParam5._obj = gameObject2;
		}
		GameObject gameObject3 = get_gameObject();
		ParticleSystem[] source = (_particleSystems = gameObject3.GetComponentsInChildren<ParticleSystem>());
		Func<, > func = <>c.static_8;
		if (func == null)
		{
			<>c CS$<>8__locals0 = <>c.<>9;
			func = (Func<, >)(object)(<>c.static_8 = (ParticleSystem ps) =>
			{
				//IL_0012: Expected Obj, but got VT
				//IL_002c: Expected native int or pointer, but got Obj
				ParticleSystem particleSystem = (ParticleSystem)ps.get_main();
				bool loop = ((MainModule*)(&particleSystem))->get_loop();
				System.Runtime.CompilerServices.Unsafe.Write(&((MainModule*)(nint)particleSystem)->m_ParticleSystem, particleSystem);
				return loop;
			});
		}
		IEnumerable<ParticleSystem> source2 = Enumerable.Where(source, func);
		Func<ParticleSystem, MainModule> func2 = <>c.static_10;
		if (func2 == null)
		{
			<>c CS$<>8__locals1 = <>c.<>9;
			func2 = (<>c.static_10 = (ParticleSystem ps) => ps.get_main());
		}
		IEnumerable<ParticleSystem> source3 = Enumerable.Select(source2, func2);
		MainModule[] loopParticleModules = Enumerable.ToArray((IEnumerable<MainModule>)source3);
		ParticleSystem[] particleSystems = _particleSystems;
		_loopParticleModules = loopParticleModules;
		int capacity = default;
		List<ParticleSystem> pauseTargetParticleSystems = new List<ParticleSystem>(capacity);
		capacity = particleSystems.Length;
		_pauseTargetParticleSystems = pauseTargetParticleSystems;
		GameObject gameObject4 = get_gameObject();
		TrailRenderer[] componentsInChildren = gameObject4.GetComponentsInChildren<TrailRenderer>();
		_trailRenderers = componentsInChildren;
		GameObject gameObject5 = get_gameObject();
		UnityEngine.Renderer[] componentsInChildren2 = gameObject5.GetComponentsInChildren<UnityEngine.Renderer>(includeInactive: true);
		EffectParam effectParam4 = _effectParam;
		bool flag = componentsInChildren2 == null;
		bool isRenderer = !flag;
		_renderer = componentsInChildren2;
		_isRenderer = isRenderer;
		UnityEngine.Renderer[] lightProbeTargetRenderer = effectParam4._lightProbeTargetRenderer;
		_lightProbeRenderers = lightProbeTargetRenderer;
		TransFormParam[] transFormParam6 = effectParam4._transFormParam;
		int num = transFormParam6.Length;
		EffectTransForm[] effectTransForm = new EffectTransForm[num];
		_effectTransForm = effectTransForm;
		if (num >= 1)
		{
			int num2 = 0;
			bool flag2;
			do
			{
				EffectParam effectParam5 = _effectParam;
				TransFormParam[] transFormParam7 = effectParam5._transFormParam;
				TransFormParam transFormParam8 = transFormParam7[num2];
				GameObject obj = transFormParam8._obj;
				EffectTransForm effectTransForm2 = obj.AddComponent<EffectTransForm>();
				EffectTransForm[] effectTransForm3 = _effectTransForm;
				if (effectTransForm2 != null)
				{
				}
				int num3 = num2 + 1;
				effectTransForm3[num2] = effectTransForm2;
				flag2 = num != num3;
				num2 = num3;
			}
			while (flag2);
		}
		_isFirstPlay = true;
	}

	public void Play(RaceModelController owner, float lifeTime)
	{
		//IL_009a: Expected VT, but got F4
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Expected VT, but got Unknown
		_owner = owner;
		_lifeTime = lifeTime;
		if (get_IsCharaScale())
		{
			GameObject gameObject = get_gameObject();
			Transform transform = gameObject.get_transform();
			Transform transform2 = owner.get_transform();
			float x = transform2.get_localScale().x;
			transform.set_localScale((Vector3)x);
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
					RaceModelController owner2 = _owner;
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
				mainModule.set_loop(value: true);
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
		//IL_00f1: Expected F4, but got VT
		RaceModelController owner = _owner;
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
		float a = ((ModelController)owner2)._lightProbeColor.a;
		float b = ((ModelController)owner2)._lightProbeColor.b;
		float g = ((ModelController)owner2)._lightProbeColor.g;
		float r = (float)((ModelController)owner2)._lightProbeColor;
		int num = lightProbeRenderers.Length;
		Color value = default;
		value.r = r;
		value.g = g;
		value.b = b;
		value.a = a;
		materialPropertyBlock.SetColor(lightProbeColorPropertyId, value);
		if (num >= 1)
		{
			int num2 = 0;
			do
			{
				UnityEngine.Renderer[] lightProbeRenderers2 = _lightProbeRenderers;
				MaterialPropertyBlock materialPropertyBlock2 = _materialPropertyBlock;
				UnityEngine.Renderer renderer = lightProbeRenderers2[num2];
				UnityEngine.MaterialPropertyBlock propertyBlock = materialPropertyBlock2._propertyBlock;
				renderer.SetPropertyBlock((MaterialPropertyBlock)(object)propertyBlock);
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
			ParticleSystem[] items = pauseTargetParticleSystems._items;
			Array.Clear(items, 0, size);
		}
		GameObject gameObject = get_gameObject();
		gameObject.SetActive(value: false);
	}

	private void VisibleCheck()
	{
		RaceModelController owner = _owner;
		if (!(owner == null))
		{
			int num;
			if (_isVisible)
			{
				RaceModelController owner2 = _owner;
				num = (owner2.GetVisible() ? 1 : 0);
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

	public void ToEnd()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected VT, but got Unknown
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
				mainModule.set_loop(value: false);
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
				int num9;
				while (true)
				{
					num9 = particleSystems.Length;
					if (num8 >= num9)
					{
						break;
					}
					ParticleSystem particleSystem = particleSystems[num8];
					if (particleSystem.IsAlive())
					{
						break;
					}
					particleSystems = _particleSystems;
					num8++;
				}
				int num10 = num8 - num9;
				bool flag = num10 < 0;
				int num11 = num8 ^ num9;
				int num12 = num8 ^ num10;
				int num13 = num11 & num12;
				bool flag2 = num13 < 0;
				return flag == flag2;
			}
		}
		return false;
	}

	public unsafe void SetSpeed(float speed)
	{
		//IL_0256: Expected native int or pointer, but got Obj
		//IL_02f6: Invalid comparison between F4 and I4
		//IL_0305: Invalid comparison between F4 and I4
		//IL_0318: Expected Obj, but got F8
		//IL_0325: Expected Obj, but got F4
		//IL_0367: Expected Obj, but got I4
		//IL_005d: Expected native int or pointer, but got Obj
		//IL_0062: Expected native int or pointer, but got Obj
		//IL_0246: Expected native int or pointer, but got Obj
		//IL_024b: Expected native int or pointer, but got Obj
		//IL_002d: Expected native int or pointer, but got Obj
		//IL_0032: Expected native int or pointer, but got Obj
		//IL_0114: Expected native int or pointer, but got Obj
		//IL_0119: Expected native int or pointer, but got Obj
		//IL_0139: Expected native int or pointer, but got Obj
		//IL_013e: Expected native int or pointer, but got Obj
		//IL_018d: Expected native int or pointer, but got Obj
		//IL_0192: Expected native int or pointer, but got Obj
		//IL_01fd: Expected native int or pointer, but got Obj
		//IL_0202: Expected native int or pointer, but got Obj
		//IL_01b2: Expected I4, but got VT
		//IL_01ba: Expected Obj, but got I4
		//IL_01cf: Expected native int or pointer, but got Obj
		//IL_0227: Expected native int or pointer, but got Obj
		//IL_022c: Expected native int or pointer, but got Obj
		ParticleSystem particleSystem = default;
		System.Runtime.CompilerServices.Unsafe.Write(&((MainModule*)(nint)particleSystem)->m_ParticleSystem, null);
		float val = System.Math.Abs(speed);
		float num = System.Math.Max(val, 0f);
		float num2 = num * 1E-06f;
		float epsilon = Mathf.Epsilon;
		double num3 = (double)epsilon * 8.0;
		float num4 = num2 - (float)num3;
		bool flag = num4 < 0f;
		bool flag2 = num4 == 0f;
		object obj = (double)num2 ^ num3;
		object obj2 = num2 ^ num4;
		object obj3 = obj & obj2;
		bool flag3 = (nint)obj3 < 0;
		bool flag4 = flag == flag3;
		bool flag5 = !flag2;
		object obj4 = flag4 & flag5;
		object obj5 = ~obj4;
		double num5 = ((obj5 != null) ? num3 : ((double)num2));
		float num6 = System.Math.Abs(0f);
		if ((double)num6 < num5)
		{
			Pause();
			System.Runtime.CompilerServices.Unsafe.Write(&((MainModule*)(nint)particleSystem)->m_ParticleSystem, ((MainModule*)(nint)particleSystem)->m_ParticleSystem);
		}
		else
		{
			ParticleSystem[] particleSystems = _particleSystems;
			bool flag6 = particleSystems == null;
			System.Runtime.CompilerServices.Unsafe.Write(&((MainModule*)(nint)particleSystem)->m_ParticleSystem, ((MainModule*)(nint)particleSystem)->m_ParticleSystem);
			if (!flag6)
			{
				List<ParticleSystem> pauseTargetParticleSystems = _pauseTargetParticleSystems;
				bool flag7 = pauseTargetParticleSystems == null;
				ParticleSystem[] array = particleSystems;
				if (!flag7)
				{
					int size = pauseTargetParticleSystems._size;
					bool flag8 = size < 1;
					array = particleSystems;
					if (!flag8)
					{
						Resume();
						ParticleSystem[] particleSystems2 = _particleSystems;
						array = particleSystems2;
					}
				}
				int num7 = array.Length;
				bool flag9 = num7 < 1;
				System.Runtime.CompilerServices.Unsafe.Write(&((MainModule*)(nint)particleSystem)->m_ParticleSystem, ((MainModule*)(nint)particleSystem)->m_ParticleSystem);
				if (!flag9)
				{
					System.Runtime.CompilerServices.Unsafe.Write(&((MainModule*)(nint)particleSystem)->m_ParticleSystem, ((MainModule*)(nint)particleSystem)->m_ParticleSystem);
					int num8 = 0;
					while (true)
					{
						ParticleSystem particleSystem2 = array[num8];
						bool isPlaying = particleSystem2.get_isPlaying();
						bool flag10 = !isPlaying;
						System.Runtime.CompilerServices.Unsafe.Write(&((MainModule*)(nint)particleSystem)->m_ParticleSystem, ((MainModule*)(nint)particleSystem)->m_ParticleSystem);
						if (!flag10)
						{
							int num9 = (int)particleSystem2.get_main();
							particleSystem = (ParticleSystem)num9;
							((MainModule*)(&particleSystem))->set_simulationSpeed(speed);
							System.Runtime.CompilerServices.Unsafe.Write(&((MainModule*)(nint)particleSystem)->m_ParticleSystem, particleSystem);
						}
						num8++;
						bool flag11 = num7 == num8;
						System.Runtime.CompilerServices.Unsafe.Write(&((MainModule*)(nint)particleSystem)->m_ParticleSystem, ((MainModule*)(nint)particleSystem)->m_ParticleSystem);
						if (flag11)
						{
							break;
						}
						ParticleSystem[] particleSystems3 = _particleSystems;
						System.Runtime.CompilerServices.Unsafe.Write(&((MainModule*)(nint)particleSystem)->m_ParticleSystem, ((MainModule*)(nint)particleSystem)->m_ParticleSystem);
						array = particleSystems3;
					}
				}
			}
		}
		System.Runtime.CompilerServices.Unsafe.Write(&((MainModule*)(nint)particleSystem)->m_ParticleSystem, ((MainModule*)(nint)particleSystem)->m_ParticleSystem);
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
			int size2 = pauseTargetParticleSystems._size;
			int version = pauseTargetParticleSystems._version;
			int version2 = version + 1;
			pauseTargetParticleSystems._size = 0;
			pauseTargetParticleSystems._version = version2;
			if (size2 >= 1)
			{
				ParticleSystem[] items = pauseTargetParticleSystems._items;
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
		bool flag = num < 1;
		bool isVisibleOld = isVisible;
		if (!flag)
		{
			int num2 = 0;
			while (true)
			{
				UnityEngine.Renderer renderer2 = renderer[num2];
				renderer2.set_enabled(isVisible);
				num2++;
				bool flag2 = num == num2;
				isVisibleOld = isVisible;
				if (flag2)
				{
					break;
				}
				renderer = _renderer;
			}
		}
		_isVisibleOld = isVisibleOld;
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

	public void PlaySkillEffect(string skillEffectName, RaceModelController owner, float delayTime, float lifeTime)
	{
		//IL_0335: Invalid comparison between F4 and I4
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected Obj, but got Unknown
		DelayPlayInfo item = default;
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
				object obj = items + num2;
				delayPlayList._size = size2;
				_ = 0;
				_ = 1;
				_ = 0;
				_ = 0;
				item.IsEnable = item.IsEnable;
				item.LifeTime = item.LifeTime;
				item.Owner = item.Owner;
				item.SkillEffectName = item.SkillEffectName;
				item.DelayTime = item.DelayTime;
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
			}
			else
			{
				item.DelayTime = delayTime;
				int num7 = 0;
				item.SkillEffectName = skillEffectName;
				item.Owner = owner;
				item.LifeTime = lifeTime;
				item.IsEnable = true;
				delayPlayList.AddWithResize(item);
				int num8 = 0;
				int num9 = 0;
				item.IsEnable = item.IsEnable;
				item.LifeTime = item.LifeTime;
				item.Owner = item.Owner;
				item.SkillEffectName = item.SkillEffectName;
				item.DelayTime = item.DelayTime;
				int num3 = 0;
				int num4 = 0;
				int num5 = 0;
				int num6 = 0;
			}
		}
		else
		{
			PlayInternal(skillEffectName, owner, lifeTime);
			item.IsEnable = item.IsEnable;
			item.LifeTime = item.LifeTime;
			item.Owner = item.Owner;
			item.SkillEffectName = item.SkillEffectName;
			item.DelayTime = item.DelayTime;
		}
		item.IsEnable = item.IsEnable;
		item.LifeTime = item.LifeTime;
		item.Owner = item.Owner;
		item.SkillEffectName = item.SkillEffectName;
		item.DelayTime = item.DelayTime;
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
		SkillEffect playingEffect = _playingEffect;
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
			DelayPlayInfo[] items = delayPlayList._items;
			Array.Clear(items, 0, size);
		}
	}

	public void Stop()
	{
		SkillEffect playingEffect = _playingEffect;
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
		SkillEffect playingEffect = _playingEffect;
		if (playingEffect != null)
		{
			SkillEffect playingEffect2 = _playingEffect;
			playingEffect2.Pause();
		}
	}

	public void Resume()
	{
		SkillEffect playingEffect = _playingEffect;
		if (playingEffect != null)
		{
			SkillEffect playingEffect2 = _playingEffect;
			playingEffect2.Resume();
		}
	}

	public void SetSpeed(float speed)
	{
		SkillEffect playingEffect = _playingEffect;
		if (playingEffect != null)
		{
			SkillEffect playingEffect2 = _playingEffect;
			playingEffect2.SetSpeed(speed);
		}
	}

	public void UpdateVisible(bool isVisible)
	{
		SkillEffect playingEffect = _playingEffect;
		if (playingEffect != null)
		{
			SkillEffect playingEffect2 = _playingEffect;
			playingEffect2.UpdateVisible(isVisible);
		}
	}

	public void SetInterlockOwnerUpdateInvisible(bool isInterlockOwnerUpdateInvisible)
	{
		_isInterlockOwnerUpdateInvisible = isInterlockOwnerUpdateInvisible;
		SkillEffect playingEffect = _playingEffect;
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
		//IL_0094: Expected F4, but got VT
		float timeRemain = default;
		timeRemain.m_value = 0f;
		List<int> list = new List<int>();
		List<DelayPlayInfo> delayPlayList = _delayPlayList;
		int size = delayPlayList._size;
		int num = ~size;
		int num2 = size & num;
		DelayPlayInfo value = default;
		value.Owner = value.Owner;
		int num3 = 0;
		timeRemain.m_value = timeRemain.m_value;
		((float*)(&value))->m_value = ((float*)(&value))->m_value;
		List<DelayPlayInfo> list2 = delayPlayList;
		int num4 = 0;
		string skillEffectName = default;
		float lifeTime = default;
		while (num2 != num4)
		{
			float value2 = (float)list2.get_Item(num4);
			((float*)(&value))->m_value = value2;
			float value3 = ((float*)(&value))->m_value;
			RaceModelController owner = value.Owner;
			timeRemain = value3;
			if (StandaloneSimulator.RaceUtil.UpdateTimer(ref timeRemain, deltaTime))
			{
				PlayInternal(skillEffectName, owner, lifeTime);
				list.Add(num4);
			}
			else
			{
				List<DelayPlayInfo> delayPlayList2 = _delayPlayList;
				value.DelayTime = timeRemain;
				value.Owner = owner;
				delayPlayList2.set_Item(num4, value);
				value.Owner = value.Owner;
				((float*)(&value))->m_value = value.DelayTime;
			}
			List<DelayPlayInfo> delayPlayList3 = _delayPlayList;
			num4++;
			value.Owner = value.Owner;
			timeRemain.m_value = timeRemain;
			((float*)(&value))->m_value = ((float*)(&value))->m_value;
			list2 = delayPlayList3;
		}
		int size2 = list2._size;
		int num5 = size2 - 1;
		if (size2 >= 1)
		{
			do
			{
				if (list.Contains(num5))
				{
					List<DelayPlayInfo> delayPlayList4 = _delayPlayList;
					delayPlayList4.RemoveAt(num5);
				}
				num5--;
			}
			while (num5 >= 1);
		}
		value.Owner = value.Owner;
		timeRemain.m_value = timeRemain.m_value;
		((float*)(&value))->m_value = ((float*)(&value))->m_value;
	}

	private void UpdatePlaying()
	{
		SkillEffect playingEffect = _playingEffect;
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
		SkillEffect playingEffect = _playingEffect;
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

using System.Collections.Generic;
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
		List<EffectCacheMakeWork> list = new List<EffectCacheMakeWork>();
		int horseNumber = horseAccessor.GetHorseNumber();
		if (horseNumber >= 1)
		{
			int num = 0;
			do
			{
				IHorseRaceInfo horseInfo = horseAccessor.GetHorseInfo(num);
				if (horseInfo != null)
				{
					SkillManager skillManager = horseInfo.get_SkillManager();
					SkillBase[] skillArray = skillManager._skillArray;
					int num2 = skillArray.Length;
					if (num2 >= 1)
					{
						int num3 = 0;
						int num4;
						do
						{
							SkillBase skill = skillArray[num3];
							MakeEffectCacheWorkSkill(list, skill, horseAccessor);
							num4 = skillArray.Length;
							num3++;
						}
						while (num3 < num4);
					}
				}
				num++;
			}
			while (num != horseNumber);
		}
		int size = list._size;
		EffectCache[] array = (_cacheEffects = new EffectCache[size]);
		int num5 = 0;
		while (true)
		{
			int num6 = array.Length;
			if (num5 >= num6)
			{
				break;
			}
			EffectCacheMakeWork work = list.get_Item(num5);
			EffectCache effectCache = CreateEffectCache(work);
			if (effectCache != null)
			{
			}
			array[num5] = effectCache;
			array = _cacheEffects;
			num5++;
		}
		CreateDrawInMaskMaterials(list);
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
				GameObject effectPrefab = work.EffectPrefab;
				if (effectPrefab != null)
				{
					GameObject effectPrefab2 = work.EffectPrefab;
					GameObject gameObject = UnityEngine.Object.Instantiate(effectPrefab2);
					InitializeEffectObject(gameObject);
					SkillEffect skillEffect = (effectInfo.SkillEffect = gameObject.AddComponent<SkillEffect>());
					string effectName2 = work.EffectName;
					skillEffect.Initialize(effectName2);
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
		List<SetParamMaterial> drawInMaskMaterialList = new List<SetParamMaterial>();
		_drawInMaskMaterialList = drawInMaskMaterialList;
		int size = effectWorkList._size;
		if (size < 1)
		{
			return;
		}
		int num = 0;
		do
		{
			EffectCacheMakeWork effectCacheMakeWork = effectWorkList.get_Item(num);
			GameObject effectPrefab = effectCacheMakeWork.EffectPrefab;
			UnityEngine.Renderer[] componentsInChildren = effectPrefab.GetComponentsInChildren<UnityEngine.Renderer>();
			int num2 = componentsInChildren.Length;
			if (num2 >= 1)
			{
				int num3 = 0;
				bool flag;
				do
				{
					UnityEngine.Renderer renderer = componentsInChildren[num3];
					List<SetParamMaterial> drawInMaskMaterialList2 = _drawInMaskMaterialList;
					Material sharedMaterial = renderer.get_sharedMaterial();
					SetParamMaterial item = new SetParamMaterial(sharedMaterial, needReleaseMaterial: false);
					drawInMaskMaterialList2.Add(item);
					int num4 = componentsInChildren.Length;
					int num5 = num3 + 1;
					flag = num5 < num4;
					num3 = num5;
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
		EffectCache[] cacheEffects = _cacheEffects;
		int num = cacheEffects.Length;
		if (num >= 1)
		{
			int num2 = 0;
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
							EffectInfo effectInfo = instanceArray[num4];
							SkillEffect skillEffect2 = effectInfo.SkillEffect;
							if (!(skillEffect2 == skillEffect))
							{
								int num5 = instanceArray.Length;
								int num6 = num4 + 1;
								flag = num6 < num5;
								num4 = num6;
								continue;
							}
							return instanceArray[num4];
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
		List<SetParamMaterial> drawInMaskMaterialList = _drawInMaskMaterialList;
		bool flag = drawInMaskMaterialList == null;
		SetParamMaterial setParamMaterial = (SetParamMaterial)(object)drawInMaskMaterialList;
		int num = 243650560;
		if (!flag)
		{
			string cacheMaterialName = ((SetParamMaterial)(object)drawInMaskMaterialList)._cacheMaterialName;
			bool flag2 = (nint)cacheMaterialName < 1;
			setParamMaterial = (SetParamMaterial)(object)drawInMaskMaterialList;
			num = 243650560;
			if (!flag2)
			{
				List<SetParamMaterial> list = drawInMaskMaterialList;
				num = 0;
				while (true)
				{
					setParamMaterial = list.get_Item(num);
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
					SkillEffect skillEffect = effectInfo.SkillEffect;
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
		//IL_0017: Expected Obj, but got I4
		EffectCache[] cacheEffects = _cacheEffects;
		if (cacheEffects == null)
		{
			return;
		}
		int num = 0;
		SkillEffect skillEffect = (SkillEffect)243650560;
		while (true)
		{
			int num2 = cacheEffects.Length;
			if (num >= num2)
			{
				break;
			}
			EffectCache effectCache = cacheEffects[num];
			EffectInfo[] instanceArray = effectCache.InstanceArray;
			int num3 = instanceArray.Length;
			if (num3 >= 1)
			{
				int num4 = 0;
				bool flag;
				do
				{
					EffectInfo effectInfo = instanceArray[num4];
					skillEffect = effectInfo.SkillEffect;
					if (!(skillEffect == null))
					{
						skillEffect.set_enabled(value: false);
						GameObject gameObject = skillEffect.get_gameObject();
						gameObject.SetActive(value: true);
					}
					int num5 = instanceArray.Length;
					int num6 = num4 + 1;
					flag = num6 < num5;
					num4 = num6;
				}
				while (flag);
			}
			cacheEffects = _cacheEffects;
			num++;
		}
	}

	public void EndWarmUp()
	{
		//IL_0017: Expected Obj, but got I4
		EffectCache[] cacheEffects = _cacheEffects;
		if (cacheEffects == null)
		{
			return;
		}
		int num = 0;
		SkillEffect skillEffect = (SkillEffect)243650560;
		while (true)
		{
			int num2 = cacheEffects.Length;
			if (num >= num2)
			{
				break;
			}
			EffectCache effectCache = cacheEffects[num];
			EffectInfo[] instanceArray = effectCache.InstanceArray;
			int num3 = instanceArray.Length;
			if (num3 >= 1)
			{
				int num4 = 0;
				bool flag;
				do
				{
					EffectInfo effectInfo = instanceArray[num4];
					skillEffect = effectInfo.SkillEffect;
					if (!(skillEffect == null))
					{
						skillEffect.set_enabled(value: true);
						GameObject gameObject = skillEffect.get_gameObject();
						gameObject.SetActive(value: false);
					}
					int num5 = instanceArray.Length;
					int num6 = num4 + 1;
					flag = num6 < num5;
					num4 = num6;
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
		enumerator = new global::Enumerator<ISkillParamModifier>
		{
			_index = 0
		};
		Dictionary<SkillModifierParam, List<ISkillParamModifier>> modifier = _modifier;
		if (modifier.TryGetValue(type, out var _))
		{
			enumerator = ((List<ISkillParamModifier>)null).GetEnumerator();
			while (enumerator.MoveNext())
			{
				ISkillParamModifier current = enumerator._current;
				float num = current.Apply(value);
			}
			enumerator.Dispose();
			float num2 = value;
		}
		else
		{
			float num2 = value;
		}
		return 0f;
	}

	public bool ApplyModifier(SkillModifierParam type, bool value)
	{
		global::Enumerator<ISkillParamModifier> enumerator = new global::Enumerator<ISkillParamModifier>
		{
			_index = 0,
			_current = null
		};
		Dictionary<SkillModifierParam, List<ISkillParamModifier>> modifier = _modifier;
		if (modifier.TryGetValue(type, out var _))
		{
			enumerator = ((List<ISkillParamModifier>)null).GetEnumerator();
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

	public unsafe float ApplyOneTimeSkillModifier(SkillModifierParam type, float value)
	{
		//IL_0046: Expected Obj, but got Ref
		//IL_0071: Expected Obj, but got I4
		//IL_0075: Expected I4, but got VT
		//IL_00eb: Expected Obj, but got Ref
		//IL_00f8: Expected Obj, but got Ref
		//IL_0118: Expected Obj, but got Ref
		//IL_0125: Expected Obj, but got Ref
		//IL_014b: Expected Obj, but got Ref
		int num = 0;
		global::Enumerator<ISkillParamModifier> enumerator = default;
		enumerator._list = null;
		Dictionary<SkillModifierParam, List<ISkillParamModifier>> oneTimeSkillModifier = _oneTimeSkillModifier;
		float num3;
		if (oneTimeSkillModifier.TryGetValue(type, out var _))
		{
			int size = ((List<ISkillParamModifier>)(&num))._size;
			if (size >= 1)
			{
				int value3 = (int)((List<ISkillParamModifier>)num).GetEnumerator();
				ISkillParamModifier current = ((global::Enumerator<ISkillParamModifier>*)(&value3))->_current;
				((int*)(&enumerator))->m_value = value3;
				enumerator._current = current;
				while (enumerator.MoveNext())
				{
					ISkillParamModifier current2 = enumerator._current;
					float num2 = current2.Apply(value);
				}
				enumerator.Dispose();
				num3 = value;
				int size2 = ((List<ISkillParamModifier>)(&num))._size;
				int version = ((List<ISkillParamModifier>)(&num))._version;
				int version2 = version + 1;
				((List<ISkillParamModifier>)(&num))._size = 0;
				((List<ISkillParamModifier>)(&num))._version = version2;
				if (size2 >= 1)
				{
					ISkillParamModifier[] items = ((List<ISkillParamModifier>)(&num))._items;
					Array.Clear(items, 0, size2);
				}
				goto IL_0166;
			}
		}
		num3 = value;
		goto IL_0166;
		IL_0166:
		return 0f;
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
using CriWare;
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
		//IL_01ea: Invalid comparison between F4 and I4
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
			_delayPlayInfo.CueName = cueName;
			_ = 0;
			_delayPlayInfo.IsEnable = true;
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
		int num = 0;
		int num2 = 0;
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
		num = 0;
		int num3 = 0;
		AudioPlayback playingSE = instance2.PlaySe("snd_sfx_race_000", cueName, loop: false, 0f, trans3d, 0f, minDistance, maxDistance, 0f, 0f, 1f, 0f, 0f, 0f, useLowLatencyVoicePool: false, 1f, (int)priority, AutoStopType.None, out *(SelectorInfo*)(&num));
		int num4 = playingSE.<AtomSourceListIndex>k__BackingField;
		string text = playingSE.<CueName>k__BackingField;
		playingSE.<AtomSourceListIndex>k__BackingField = num4;
		playingSE.<CueName>k__BackingField = text;
		_playingSE.<CueName>k__BackingField = text;
		_playingSE.<AtomSourceListIndex>k__BackingField = num4;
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
		AudioManager instance = MonoSingleton<AudioManager>.get_Instance();
		string text = _playingSE.<CueName>k__BackingField;
		int num = _playingSE.<AtomSourceListIndex>k__BackingField;
		CriAtomExPlayback playingSE = (CriAtomExPlayback)_playingSE;
		((AudioPlayback*)(&playingSE))-><AtomSourceListIndex>k__BackingField = num;
		((AudioPlayback*)(&playingSE))-><CueName>k__BackingField = text;
		int num2 = ((AudioPlayback*)(&playingSE))-><AtomSourceListIndex>k__BackingField;
		string text2 = ((AudioPlayback*)(&playingSE))-><CueName>k__BackingField;
		((AudioPlayback*)(&playingSE))-><AtomSourceListIndex>k__BackingField = num2;
		((AudioPlayback*)(&playingSE))-><CueName>k__BackingField = text2;
		AudioPlayback playback = default;
		instance.StopSe(playback, 0f, (System.Action)null, true, Cute.Cri.FadeCurve.Linear);
		_nextPlayInterval = 0f;
		playback.<CueName>k__BackingField = ((AudioPlayback*)(&playingSE))-><CueName>k__BackingField;
		int num3 = ((AudioPlayback*)(&playingSE))-><AtomSourceListIndex>k__BackingField;
		((AudioPlayback*)(&playingSE))->criAtomExPlayback = playingSE;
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
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Ref, but got Unknown
		if (_delayPlayInfo.IsEnable && StandaloneSimulator.RaceUtil.UpdateTimer(ref *(float*)(this + 16), deltaTime))
		{
			string cueName = _delayPlayInfo.CueName;
			PlayInternal(cueName);
			_delayPlayInfo.IsEnable = false;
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

namespace Gallop;

public abstract class CompressUtil
{
	public static byte[] Compress(byte[] unCompressed)
	{
		//IL_0044: Expected Obj, but got I
		MemoryStream memoryStream = new MemoryStream();
		GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress);
		gZipStream..ctor(memoryStream, CompressionMode.Compress);
		int offset = unCompressed.Length;
		((GZipStream)(object)unCompressed).Write((byte[])null, offset, 0);
		((Stream)0).Close();
		byte[] result = memoryStream.ToArray();
		((IDisposable)gZipStream).Dispose();
		if (0 == 0)
		{
			((IDisposable)memoryStream)?.Dispose();
			if (0 == 0)
			{
				return result;
			}
			throw new OutOfMemoryException();
		}
		throw new OutOfMemoryException();
	}

	public static byte[] UnCompress(byte[] compressed)
	{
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
				((MemoryStream)(object)array).Write((byte[])null, num, 0);
				continue;
			}
			break;
		}
		byte[] result = memoryStream2.ToArray();
		((IDisposable)memoryStream2).Dispose();
		if (0 == 0)
		{
			((IDisposable)gZipStream)?.Dispose();
			if (0 == 0)
			{
				((IDisposable)memoryStream)?.Dispose();
				if (0 == 0)
				{
					return result;
				}
				throw new OutOfMemoryException();
			}
			throw new OutOfMemoryException();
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
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected I4, but got Unknown
		Key key = default;
		UnityEngine.Quaternion[] rotationTmp = key._rotationTmp;
		bool flag = rotationTmp == null;
		System.Numerics.Quaternion quaternion = default;
		quaternion.Z = quaternion.Z;
		quaternion.X = quaternion.X;
		UnityEngine.Quaternion[] result = rotationTmp;
		if (flag)
		{
			UnityEngine.Quaternion[] array = key.rotation;
			int num = array.Length;
			UnityEngine.Quaternion[] rotationTmp2 = (UnityEngine.Quaternion[])(object)new System.Numerics.Quaternion[num];
			UnityEngine.Quaternion[] array2 = key.rotation;
			key._rotationTmp = rotationTmp2;
			quaternion.Z = quaternion.Z;
			quaternion.X = quaternion.X;
			int num2 = 0;
			UnityEngine.Quaternion[] array3 = array2;
			while (true)
			{
				int num3 = array3.Length;
				UnityEngine.Quaternion[] rotationTmp3 = key._rotationTmp;
				bool flag2 = num2 >= num3;
				quaternion.Z = quaternion.Z;
				quaternion.X = quaternion.X;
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
				quaternion = new System.Numerics.Quaternion
				{
					Z = 0f
				};
				quaternion = new System.Numerics.Quaternion(x, y, z, w);
				int num4 = num2 << 4;
				int num5 = rotationTmp3 + num4;
				num2++;
				_ = 0;
				UnityEngine.Quaternion[] array4 = key.rotation;
				quaternion.Z = quaternion.Z;
				quaternion.X = 0f;
				array3 = array4;
			}
		}
		quaternion.Z = quaternion.Z;
		quaternion.X = quaternion.X;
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
		//IL_00f2: Expected F4, but got I4
		//IL_016c: Expected F4, but got I4
		//IL_00b7: Expected F4, but got VT
		int num2 = default;
		float z2 = default;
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
					float x = (float)rotationTmp[index];
					((System.Numerics.Quaternion*)(&num2))->X = x;
					((System.Numerics.Quaternion*)(&num2))->X = ((System.Numerics.Quaternion*)(&num2))->X;
				}
				else
				{
					UnityEngine.Quaternion quaternion = array[index];
					float x2 = quaternion.x;
					float y = quaternion.y;
					float z = quaternion.z;
					float w = quaternion.w;
					((System.Numerics.Quaternion*)(&num2))->X = 0f;
					z2 = 0f;
					*(System.Numerics.Quaternion*)(&num2) = new System.Numerics.Quaternion(x2, y, z, w);
					((System.Numerics.Quaternion*)(&num2))->X = ((System.Numerics.Quaternion*)(&num2))->X;
				}
				goto IL_019c;
			}
		}
		((System.Numerics.Quaternion*)(&num2))->X = 0f;
		z2 = 0f;
		((System.Numerics.Quaternion*)(&num2))->X = ((System.Numerics.Quaternion*)(&num2))->X;
		goto IL_019c;
		IL_019c:
		float x3 = ((System.Numerics.Quaternion*)(&num2))->X;
		float y2 = ((System.Numerics.Quaternion*)(&num2))->Y;
		float w2 = ((System.Numerics.Quaternion*)(&num2))->W;
		((System.Numerics.Quaternion*)(&num2))->X = ((System.Numerics.Quaternion*)(&num2))->X;
		return new UnityEngine.Quaternion(x3, y2, z2, w2);
	}
}

using System.Numerics;
using StandaloneSimulator;
using UnityEngine;

namespace Gallop;

public class CourseLaneAnim : ScriptableObject
{
	public const float LANE_FRAME_NUM = 1000f;

	public float length;

	public int Distance;

	public Key key;

	private static System.Numerics.Quaternion GetRotation(Key key, float frame)
	{
		//IL_001f: Invalid comparison between F4 and I4
		//IL_0043: Expected I4, but got I8
		UnityEngine.Quaternion[] rotation = key.rotation;
		int num = (int)frame;
		int num2 = (int)((frame != 2.139095E+09f) ? num : 2147483648L);
		int num3 = rotation.Length;
		int num4 = num3 - 1;
		if (num4 > num2)
		{
			float num5 = num2;
			float amount = frame - num5;
			UnityEngine.Quaternion rotation2 = key.GetRotation(num2);
			float x = rotation2.x;
			float y = rotation2.y;
			float z = rotation2.z;
			float w = rotation2.w;
			int index = num2 + 1;
			UnityEngine.Quaternion rotation3 = key.GetRotation(index);
			float x2 = rotation3.x;
			float y2 = rotation3.y;
			float z2 = rotation3.z;
			float w2 = rotation3.w;
			System.Numerics.Quaternion quaternion = default;
			quaternion.X = x;
			quaternion.Y = y;
			quaternion.Z = z;
			quaternion.W = w;
			System.Numerics.Quaternion quaternion2 = default;
			quaternion2.X = x2;
			quaternion2.Y = y2;
			quaternion2.Z = z2;
			quaternion2.W = w2;
			System.Numerics.Quaternion quaternion3 = System.Numerics.Quaternion.Lerp(quaternion, quaternion2, amount);
			float x3 = quaternion3.X;
			float y3 = quaternion3.Y;
			float z3 = quaternion3.Z;
			float w3 = quaternion3.W;
			return new System.Numerics.Quaternion(x3, y3, z3, w3);
		}
		UnityEngine.Quaternion rotation4 = key.GetRotation(num4);
		float x4 = rotation4.x;
		float y4 = rotation4.y;
		float z4 = rotation4.z;
		float w4 = rotation4.w;
		return new System.Numerics.Quaternion(x4, y4, z4, w4);
	}

	private unsafe static System.Numerics.Vector3 GetPosition(Key key, float frame)
	{
		//IL_0520: Invalid comparison between F4 and I4
		//IL_0557: Expected I4, but got I8
		//IL_0012: Expected I4, but got I8
		//IL_0596: Expected F4, but got VT
		//IL_02de: Expected F4, but got I4
		//IL_01e8: Expected F4, but got I4
		//IL_039d: Expected F4, but got I4
		int num = (int)frame;
		int num2 = (int)((frame != 2.139095E+09f) ? num : 2147483648L);
		int num3 = default;
		((System.Numerics.Vector3*)(&num3))->X = 0f;
		System.Numerics.Vector3 vector = default;
		float num12 = default;
		float num16 = default;
		if ((int)(num2 & 0x80000000L) == 0)
		{
			float[] valueX = key.valueX;
			int num4 = valueX.Length;
			if (num2 < num4)
			{
				float[] valueZ = key.valueZ;
				int num5 = valueZ.Length;
				if (num2 < num5)
				{
					float[] valueY = key.valueY;
					if (valueY != null)
					{
						int num6 = valueY.Length;
						if (num2 >= num6)
						{
							goto IL_0584;
						}
					}
					int num7 = num4 - 1;
					if (num7 > num2)
					{
						float x = valueX[num2];
						float y = ((valueY == null) ? 0f : valueY[num2]);
						float z = valueZ[num2];
						vector.Z = 0f;
						vector = default;
						vector = new System.Numerics.Vector3(x, y, z);
						float[] valueX2 = key.valueX;
						float[] valueY2 = key.valueY;
						float y2 = vector.Y;
						int num8 = num2 + 1;
						float x2 = valueX2[num8];
						float z2 = vector.Z;
						float y3;
						if (valueY2 != null)
						{
							int num9 = num2 + 1;
							y3 = valueY2[num9];
						}
						else
						{
							y3 = 0f;
						}
						float[] valueZ2 = key.valueZ;
						int num10 = num2 + 1;
						float z3 = valueZ2[num10];
						float num11 = num2;
						float amount = frame - num11;
						*(System.Numerics.Vector3*)(&num3) = new System.Numerics.Vector3(x2, y3, z3);
						float x3 = ((System.Numerics.Vector3*)(&num3))->X;
						float y4 = ((System.Numerics.Vector3*)(&num3))->Y;
						System.Numerics.Vector3 value = default;
						value.X = 0f;
						value.Y = y2;
						value.Z = z2;
						System.Numerics.Vector3 value2 = default;
						value2.X = x3;
						value2.Y = y4;
						value2.Z = 0f;
						System.Numerics.Vector3 vector2 = System.Numerics.Vector3.Lerp(value, value2, amount);
						((System.Numerics.Vector3*)(&num12))->X = 0f;
						((System.Numerics.Vector3*)(&num12))->Y = y2;
						((System.Numerics.Vector3*)(&num12))->Z = z2;
						((System.Numerics.Vector3*)(&num12))->Y = ((System.Numerics.Vector3*)(&num12))->Y;
						((System.Numerics.Vector3*)(&num3))->X = ((System.Numerics.Vector3*)(&num3))->X;
						((System.Numerics.Vector3*)(&num12))->X = ((System.Numerics.Vector3*)(&num12))->X;
						((System.Numerics.Vector3*)(&num12))->Z = ((System.Numerics.Vector3*)(&num12))->Z;
						vector.X = 0f;
						vector.Z = vector.Z;
					}
					else
					{
						int num13 = num4 - 1;
						float x4 = valueX[num13];
						float y5;
						if (valueY != null)
						{
							int num14 = num4 - 1;
							y5 = valueY[num14];
						}
						else
						{
							y5 = 0f;
						}
						int num15 = num4 - 1;
						float z4 = valueZ[num15];
						((System.Numerics.Vector3*)(&num12))->Z = 0f;
						((System.Numerics.Vector3*)(&num12))->X = 0f;
						*(System.Numerics.Vector3*)(&num12) = new System.Numerics.Vector3(x4, y5, z4);
						((System.Numerics.Vector3*)(&num12))->Y = num16.m_value;
						((System.Numerics.Vector3*)(&num3))->X = ((System.Numerics.Vector3*)(&num3))->X;
						((System.Numerics.Vector3*)(&num12))->X = ((System.Numerics.Vector3*)(&num12))->X;
						((System.Numerics.Vector3*)(&num12))->Z = ((System.Numerics.Vector3*)(&num12))->Z;
						vector.X = vector.X;
					}
					goto IL_0626;
				}
			}
		}
		goto IL_0584;
		IL_0626:
		float x5 = ((System.Numerics.Vector3*)(&num12))->X;
		float y6 = ((System.Numerics.Vector3*)(&num12))->Y;
		float z5 = ((System.Numerics.Vector3*)(&num12))->Z;
		float num17 = default;
		num17.m_value = ((System.Numerics.Vector3*)(&num12))->Y;
		((System.Numerics.Vector3*)(&num3))->X = ((System.Numerics.Vector3*)(&num3))->X;
		((System.Numerics.Vector3*)(&num12))->X = ((System.Numerics.Vector3*)(&num12))->X;
		((System.Numerics.Vector3*)(&num12))->Z = ((System.Numerics.Vector3*)(&num12))->Z;
		vector.X = vector.X;
		return new System.Numerics.Vector3(x5, y6, z5);
		IL_0584:
		float static_ = RaceUtilMath.static_10;
		float x6 = (float)RaceUtilMath.VECTOR3_ZERO;
		((System.Numerics.Vector3*)(&num12))->Z = static_;
		((System.Numerics.Vector3*)(&num12))->X = x6;
		((System.Numerics.Vector3*)(&num12))->Y = num16.m_value;
		((System.Numerics.Vector3*)(&num3))->X = ((System.Numerics.Vector3*)(&num3))->X;
		((System.Numerics.Vector3*)(&num12))->X = ((System.Numerics.Vector3*)(&num12))->X;
		((System.Numerics.Vector3*)(&num12))->Z = ((System.Numerics.Vector3*)(&num12))->Z;
		vector.X = vector.X;
		goto IL_0626;
	}

	public void Sample(out UnityEngine.Vector3 position, out UnityEngine.Quaternion rotation, float time)
	{
		Key key = this.key;
		System.Numerics.Vector3 position2 = GetPosition(key, time);
		float x = position2.X;
		float y = position2.Y;
		float z = position2.Z;
		Key key2 = this.key;
		System.Numerics.Quaternion rotation2 = GetRotation(key2, time);
		float x2 = rotation2.X;
		float y2 = rotation2.Y;
		float z2 = rotation2.Z;
		float w = rotation2.W;
		position.x = x;
		position.y = y;
		position.z = z;
		rotation.x = x2;
		rotation.y = y2;
		rotation.z = z2;
		rotation.w = w;
	}

	public void Sample(out System.Numerics.Vector3 position, out System.Numerics.Quaternion rotation, float time)
	{
		Key key = this.key;
		System.Numerics.Vector3 position2 = GetPosition(key, time);
		float x = position2.X;
		float y = position2.Y;
		float z = position2.Z;
		position.X = x;
		position.Y = y;
		position.Z = z;
		Key key2 = this.key;
		System.Numerics.Quaternion rotation2 = GetRotation(key2, time);
		float x2 = rotation2.X;
		float y2 = rotation2.Y;
		float z2 = rotation2.Z;
		float w = rotation2.W;
		rotation.X = x2;
		rotation.Y = y2;
		rotation.Z = z2;
		rotation.W = w;
	}

	public float Distance2Time(float distance)
	{
		int distance2 = Distance;
		float num = distance2;
		float num2 = distance / num;
		float num3 = num2 * 1.1488461E+09f;
		return 0f;
	}
}

namespace Gallop;

public class CourseSetInfoShared
{
	public int race_id;

	public int course_set;
}

