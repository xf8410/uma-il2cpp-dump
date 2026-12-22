
// ===== chunk: 4 types from umamusume.dll =====
using System.Runtime.CompilerServices;
using Gallop;

public class RaceReplayCheckInfoDaily
{
	private readonly Gallop.RaceRewardData[] <FirstRewardArray>k__BackingField;

	private readonly Gallop.RaceRewardData[] <WinRewardArray>k__BackingField;

	private readonly Gallop.RaceRewardData[] <DropRewardArray>k__BackingField;

	private readonly Gallop.RaceRewardData[] <PlusBonusRewards>k__BackingField;

	private bool _isItemNumLimit;

	[SpecialName]
	public Gallop.RaceRewardData[] get_FirstRewardArray()
	{
		return <FirstRewardArray>k__BackingField;
	}

	[SpecialName]
	public Gallop.RaceRewardData[] get_WinRewardArray()
	{
		return <WinRewardArray>k__BackingField;
	}

	[SpecialName]
	public Gallop.RaceRewardData[] get_DropRewardArray()
	{
		return <DropRewardArray>k__BackingField;
	}

	[SpecialName]
	public Gallop.RaceRewardData[] get_PlusBonusRewards()
	{
		return <PlusBonusRewards>k__BackingField;
	}

	[SpecialName]
	public bool get_IsItemNumLimit()
	{
		return _isItemNumLimit;
	}

	public RaceReplayCheckInfoDaily(DataHeader header, CommonResponse response)
	{
		if (header != null && response != null)
		{
			RaceRewardData[] first_clear_reward_array = response.first_clear_reward_array;
			<FirstRewardArray>k__BackingField = (Gallop.RaceRewardData[])(object)first_clear_reward_array;
			RaceRewardData[] rare_reward_array = response.rare_reward_array;
			RaceRewardData[] normal_reward_array = response.normal_reward_array;
			<WinRewardArray>k__BackingField = (Gallop.RaceRewardData[])(object)rare_reward_array;
			<DropRewardArray>k__BackingField = (Gallop.RaceRewardData[])(object)normal_reward_array;
			RaceRewardData[] bonus_reward_array = response.bonus_reward_array;
			<PlusBonusRewards>k__BackingField = (Gallop.RaceRewardData[])(object)bonus_reward_array;
			RewardSummaryInfo reward_summary_info = response.reward_summary_info;
			int add_present_num = reward_summary_info.add_present_num;
			bool flag = add_present_num < 0;
			bool flag2 = add_present_num == 0;
			int num = add_present_num ^ add_present_num;
			int num2 = add_present_num & num;
			bool flag3 = num2 < 0;
			bool flag4 = flag == flag3;
			bool flag5 = !flag2;
			bool isItemNumLimit = flag4 & flag5;
			_isItemNumLimit = isItemNumLimit;
		}
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CodeStage.AntiCheat.ObscuredTypes;
using StandaloneSimulator;
using UnityEngine;

namespace Gallop;

public class RaceInfo
{
	private const int HALF_GATE_ENTRY_NUM = 9;

	public const int DEFAULT_RACE_INSTANCE_ID = 101001;

	private RaceType <RaceType>k__BackingField;

	private bool <IsExistPlayerRace>k__BackingField;

	private bool <IsExistGhostRace>k__BackingField;

	private bool <IsExistFollowRace>k__BackingField;

	private bool <IsMultiplePlayerRace>k__BackingField;

	private int <RandomSeed>k__BackingField;

	private int <SingleRaceProgramId>k__BackingField;

	private int <OpponentEvaluate>k__BackingField;

	private int <SelfEvaluate>k__BackingField;

	private int <SupportCardScoreBonus>k__BackingField;

	private int <ScoreCalcTeamId>k__BackingField;

	private int <RaceNo>k__BackingField;

	private RaceCourseSet <RaceCourseSet>k__BackingField;

	private RaceFenceSet <FenceSet>k__BackingField;

	private RaceTrack <RaceTrack>k__BackingField;

	private int <GoalGate>k__BackingField;

	private int <GoalGateFlower>k__BackingField;

	private int <RaceTrackVariationId>k__BackingField;

	private InitialLaneType <InitialLaneType>k__BackingField;

	private Rotation <RotationCategory>k__BackingField;

	private ResultBoardConditionType <ResultBoardConditionType>k__BackingField;

	private float <CourseSectionDistance>k__BackingField;

	private CourseDistanceType <CourseDistanceType>k__BackingField;

	private int <CourseFurlongNum>k__BackingField;

	private bool <IsHalfGate>k__BackingField;

	private bool <IsHorseNumVariationGate>k__BackingField;

	private TurfVisionType <TurfVisionType>k__BackingField;

	private GroundCondition <GroundCondition>k__BackingField;

	private Weather <Weather>k__BackingField;

	private SubWeather <SubWeather>k__BackingField;

	private BgSeason <Season>k__BackingField;

	private Time <Time>k__BackingField;

	private float _baseSpeed;

	private float <BorderTimeScaled>k__BackingField;

	private Difficulty <RaceDifficulty>k__BackingField;

	private int <SpRuleDataId>k__BackingField;

	private int <NumRaceHorses>k__BackingField;

	private int <PostNumberMax>k__BackingField;

	private int _playerHorseIndex;

	private int <OverridePlayerHorseIndex>k__BackingField;

	private int <OverWrittenRaceHorseNum>k__BackingField;

	private HorseData[] <PlayerTeamMemberArray>k__BackingField;

	private HorseData <PlayerTeamTopFinishOrderHorse>k__BackingField;

	private bool <IsGateInPopularityInitialized>k__BackingField;

	private HorseData[] <RaceHorse>k__BackingField;

	private int[] <OverWrittenHorseNumberArray>k__BackingField;

	private RaceBibColor <RaceBibMaster>k__BackingField;

	private Race _raceMaster;

	private RaceInstance _raceInstanceMaster;

	private string <SimDataBase64>k__BackingField;

	private RaceSimulateData <SimData>k__BackingField;

	private RaceSimulateReader <SimReader>k__BackingField;

	private int <EpisodeRaceReplayId>k__BackingField;

	private bool <IsNotSimulateExport>k__BackingField;

	private List<CourseSlope> <SlopeList>k__BackingField;

	private List<CourseCorner> <CornerList>k__BackingField;

	private List<CourseStraight> <StraightList>k__BackingField;

	private static bool <IsSkipMemberList>k__BackingField;

	private float <LaneDistanceMax>k__BackingField;

	private RaceReplayCheckInfo <ReplayCheckInfo>k__BackingField;

	private RaceReplayCheckInfoDaily <ReplayCheckInfoDaily>k__BackingField;

	private RaceReplayCheckInfoLegend <ReplayCheckInfoLegend>k__BackingField;

	private bool <IsDailyLegendRace>k__BackingField;

	private RaceReplayCheckInfoChallengeMatch <ReplayCheckInfoChallengeMatch>k__BackingField;

	public RaceRewardInfoSingle RaceRewardSingle;

	private int <ResultHorseIndex>k__BackingField;

	private CharaGradeType <PrevGradeType>k__BackingField;

	private RaceGimmickType <MainStoryRaceGimmickType>k__BackingField;

	private bool <IsMainStoryRaceMatchGimmick>k__BackingField;

	private readonly uint <UnlockFlags>k__BackingField;

	public const int PLAYER_HORSE_INDEX_NULL = -1;

	private RacePhaseCalculator _phaseCalculator;

	private const int LIVE_FINISH_ORDER_THRESHOLD = 2;

	private int[] <HorseIndexByFinishOrder>k__BackingField;

	private int[] <HorseIndexByPopularity>k__BackingField;

	public int CommercialType;

	public int CommercialVoiceId;

	public bool IsOutgameCommercial;

	[SpecialName]
	public RaceType get_RaceType()
	{
		return <RaceType>k__BackingField;
	}

	[SpecialName]
	private void set_RaceType(RaceType value)
	{
		<RaceType>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsExistPlayerRace()
	{
		return <IsExistPlayerRace>k__BackingField;
	}

	[SpecialName]
	public void set_IsExistPlayerRace(bool value)
	{
		<IsExistPlayerRace>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsExistGhostRace()
	{
		return <IsExistGhostRace>k__BackingField;
	}

	[SpecialName]
	public void set_IsExistGhostRace(bool value)
	{
		<IsExistGhostRace>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsExistFollowRace()
	{
		return <IsExistFollowRace>k__BackingField;
	}

	[SpecialName]
	public void set_IsExistFollowRace(bool value)
	{
		<IsExistFollowRace>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsMultiplePlayerRace()
	{
		return <IsMultiplePlayerRace>k__BackingField;
	}

	[SpecialName]
	public void set_IsMultiplePlayerRace(bool value)
	{
		<IsMultiplePlayerRace>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsStoryRace()
	{
		//IL_0018: Expected Obj, but got I4
		RaceType raceType = <RaceType>k__BackingField;
		object obj = raceType - 3;
		return obj == null;
	}

	[SpecialName]
	public int get_RandomSeed()
	{
		return <RandomSeed>k__BackingField;
	}

	[SpecialName]
	public void set_RandomSeed(int value)
	{
		<RandomSeed>k__BackingField = value;
	}

	[SpecialName]
	public int get_RaceInstanceId()
	{
		RaceInstance raceInstanceMaster = _raceInstanceMaster;
		return raceInstanceMaster.Id;
	}

	[SpecialName]
	public int get_RaceId()
	{
		Race raceMaster = _raceMaster;
		return raceMaster.Id;
	}

	[SpecialName]
	public int get_SingleRaceProgramId()
	{
		return <SingleRaceProgramId>k__BackingField;
	}

	[SpecialName]
	public void set_SingleRaceProgramId(int value)
	{
		<SingleRaceProgramId>k__BackingField = value;
	}

	[SpecialName]
	public int get_OpponentEvaluate()
	{
		return <OpponentEvaluate>k__BackingField;
	}

	[SpecialName]
	public void set_OpponentEvaluate(int value)
	{
		<OpponentEvaluate>k__BackingField = value;
	}

	[SpecialName]
	public int get_SelfEvaluate()
	{
		return <SelfEvaluate>k__BackingField;
	}

	[SpecialName]
	public void set_SelfEvaluate(int value)
	{
		<SelfEvaluate>k__BackingField = value;
	}

	[SpecialName]
	public int get_SupportCardScoreBonus()
	{
		return <SupportCardScoreBonus>k__BackingField;
	}

	[SpecialName]
	public void set_SupportCardScoreBonus(int value)
	{
		<SupportCardScoreBonus>k__BackingField = value;
	}

	[SpecialName]
	public int get_ScoreCalcTeamId()
	{
		return <ScoreCalcTeamId>k__BackingField;
	}

	[SpecialName]
	public void set_ScoreCalcTeamId(int value)
	{
		<ScoreCalcTeamId>k__BackingField = value;
	}

	[SpecialName]
	public unsafe string get_RaceTitleName()
	{
		//IL_038b: Expected Obj, but got I4
		//IL_04ee: Expected I4, but got VT
		//IL_02b7: Expected I4, but got VT
		//IL_00e4: Expected Obj, but got I4
		//IL_0590: Expected I4, but got Obj
		RaceType raceType = <RaceType>k__BackingField;
		string result;
		ObscuredInt obscuredInt = default;
		ObscuredInt value = default;
		if (raceType > (RaceType)7)
		{
			if (raceType != (RaceType)16)
			{
				if (raceType != (RaceType)14)
				{
					goto IL_03e9;
				}
				if (!Singleton<WorkDataManager>.HasInstance())
				{
					goto IL_0440;
				}
				WorkDataManager instance = Singleton<WorkDataManager>._instance;
				WorkTeamStadiumData workTeamStadiumData = instance.<TeamStadiumData>k__BackingField;
				TeamStadiumInfo teamStadiumInfo = workTeamStadiumData.<TeamStadiumInfo>k__BackingField;
				int num = teamStadiumInfo.get_Class();
				TeamStadiumStatus teamStadiumStatus = workTeamStadiumData.<TeamStadiumStatus>k__BackingField;
				int round = teamStadiumStatus.<SimulateRaceRound>k__BackingField;
				result = ((RaceInfo)num).GetTeamStadiumRaceTitleName(num, round);
				obscuredInt.currentCryptoKey = obscuredInt.currentCryptoKey;
				value.fakeValueActive = value.fakeValueActive;
				value.currentCryptoKey = value.currentCryptoKey;
			}
			else
			{
				WorkDataManager instance2 = Singleton<WorkDataManager>._instance;
				WorkHeroesData workHeroesData = instance2.<HeroesData>k__BackingField;
				FinalCurrentRaceInfo finalCurrentRace = workHeroesData._finalCurrentRace;
				int num2 = default;
				ObscuredInt obscuredInt5 = default;
				if (finalCurrentRace.IsValid())
				{
					FinalCurrentRaceInfo finalCurrentRace2 = workHeroesData._finalCurrentRace;
					FinalRoundInfo finalRoundInfo = finalCurrentRace2.<RoundInfo>k__BackingField;
					bool fakeValueActive = finalRoundInfo.<Round>k__BackingField.fakeValueActive;
					ObscuredInt obscuredInt2 = finalRoundInfo.<Round>k__BackingField;
					ObscuredInt obscuredInt3 = default;
					obscuredInt3.fakeValueActive = fakeValueActive;
					((ObscuredInt*)(&num2))->fakeValueActive = obscuredInt3.fakeValueActive;
					num2 = (int)obscuredInt2;
				}
				else
				{
					Stage1CurrentRaceInfo stage1CurrentRace = workHeroesData._stage1CurrentRace;
					Stage1RoundInfo currentRoundInfo = stage1CurrentRace.GetCurrentRoundInfo();
					bool fakeValueActive2 = currentRoundInfo.<Round>k__BackingField.fakeValueActive;
					ObscuredInt obscuredInt4 = currentRoundInfo.<Round>k__BackingField;
					obscuredInt5.fakeValueActive = fakeValueActive2;
					((ObscuredInt*)(&num2))->fakeValueActive = obscuredInt5.fakeValueActive;
					num2 = (int)obscuredInt4;
				}
				bool fakeValueActive3 = ((ObscuredInt*)(&num2))->fakeValueActive;
				((ObscuredInt*)(&num2))->fakeValueActive = fakeValueActive3;
				int num3 = ObscuredInt.op_Implicit(value);
				object[] array = new object[2];
				RaceInstance raceInstanceMaster = _raceInstanceMaster;
				string raceNameShort = raceInstanceMaster.get_RaceNameShort();
				if (raceNameShort != null)
				{
				}
				array[0] = raceNameShort;
				object obj2 = default;
				object obj = (int)obj2;
				if (obj != null)
				{
				}
				array[1] = obj;
				result = LocalizeExtention.Format(TextId.Heroes9467001, array);
				obscuredInt.currentCryptoKey = num2;
				value.fakeValueActive = ((ObscuredInt*)(&num2))->fakeValueActive;
				value.currentCryptoKey = value.currentCryptoKey;
				obscuredInt5.fakeValueActive = ((ObscuredInt*)(&num2))->fakeValueActive;
			}
		}
		else if (raceType != (RaceType)5)
		{
			if (raceType != (RaceType)7)
			{
				goto IL_03e9;
			}
			SingleModeAoharuSchedule nextAoharuSchedule = SingleModeScenarioTeamRaceUtils.GetNextAoharuSchedule();
			if (nextAoharuSchedule == null)
			{
				goto IL_0440;
			}
			int id = nextAoharuSchedule.Id;
			result = TextUtil.GetMasterText((Category)218, id);
			obscuredInt.currentCryptoKey = obscuredInt.currentCryptoKey;
			value.fakeValueActive = value.fakeValueActive;
			value.currentCryptoKey = value.currentCryptoKey;
		}
		else
		{
			if (!Singleton<WorkDataManager>.HasInstance())
			{
				goto IL_03e9;
			}
			WorkDataManager instance3 = Singleton<WorkDataManager>._instance;
			WorkChampionsData workChampionsData = instance3.<ChampionsData>k__BackingField;
			ChampionsRoundDetail currentRoundDetail = workChampionsData.GetCurrentRoundDetail();
			int round2 = currentRoundDetail.Round;
			int num4 = round2 - 1;
			bool flag = num4 < 1;
			bool flag2 = !flag;
			int num5 = num4 - 1;
			bool flag3 = num5 == 0;
			bool flag4 = !flag3;
			object obj3 = flag2 & flag4;
			int raceNum;
			if (obj3 == null)
			{
				TempData instance4 = Singleton<TempData>._instance;
				ChampionsTempData championsTempData = instance4.<ChampionsData>k__BackingField;
				ChampionsRaceInfo championsRaceInfo = championsTempData.<RaceInfo>k__BackingField;
				raceNum = championsRaceInfo.<RaceNum>k__BackingField;
			}
			else
			{
				raceNum = 0;
			}
			result = GetChampionsRaceTitleName((Round)round2, raceNum);
			obscuredInt.currentCryptoKey = obscuredInt.currentCryptoKey;
			value.fakeValueActive = value.fakeValueActive;
			value.currentCryptoKey = value.currentCryptoKey;
		}
		goto IL_0635;
		IL_03e9:
		RaceInstance raceInstanceMaster2 = _raceInstanceMaster;
		result = raceInstanceMaster2.get_RaceName();
		obscuredInt.currentCryptoKey = obscuredInt.currentCryptoKey;
		value.fakeValueActive = value.fakeValueActive;
		value.currentCryptoKey = value.currentCryptoKey;
		goto IL_0635;
		IL_0635:
		obscuredInt.currentCryptoKey = obscuredInt.currentCryptoKey;
		value.fakeValueActive = value.fakeValueActive;
		value.currentCryptoKey = value.currentCryptoKey;
		return result;
		IL_0440:
		result = string.Empty;
		obscuredInt.currentCryptoKey = obscuredInt.currentCryptoKey;
		value.fakeValueActive = value.fakeValueActive;
		value.currentCryptoKey = value.currentCryptoKey;
		goto IL_0635;
	}

	public string GetTeamStadiumRaceTitleName(int teamClass, int round)
	{
		//IL_00b2: Expected I4, but got Obj
		//IL_0047: Expected I4, but got Obj
		object[] array = new object[2];
		object obj2 = default;
		object obj = (int)obj2;
		if (obj != null)
		{
		}
		array[0] = obj;
		object obj4 = default;
		object obj3 = (int)obj4;
		if (obj3 != null)
		{
		}
		array[1] = obj3;
		return LocalizeExtention.Format(TextId.TeamStadium0062, array);
	}

	public string GetChampionsRaceTitleName(Round round, int raceNum)
	{
		//IL_01a8: Expected Obj, but got I4
		//IL_00c9: Expected I4, but got Obj
		//IL_0110: Expected I4, but got Obj
		object obj = round - 1;
		if ((nint)obj >= 2)
		{
			RaceInstance raceInstanceMaster = _raceInstanceMaster;
			if (round == Round.Final)
			{
				string raceNameShort = raceInstanceMaster.get_RaceNameShort();
				round.value__ = round.value__;
				return raceNameShort;
			}
			string raceName = raceInstanceMaster.get_RaceName();
			round.value__ = round.value__;
			return raceName;
		}
		object[] array = new object[3];
		RaceInstance raceInstanceMaster2 = _raceInstanceMaster;
		string raceNameShort2 = raceInstanceMaster2.get_RaceNameShort();
		if (raceNameShort2 != null)
		{
		}
		array[0] = raceNameShort2;
		object obj3 = default;
		object obj2 = (int)obj3;
		if (obj2 != null)
		{
		}
		array[1] = obj2;
		object obj5 = default;
		object obj4 = (int)obj5;
		if (obj4 != null)
		{
		}
		array[2] = obj4;
		string result = LocalizeExtention.Format(TextId.Champions0118, array);
		round.value__ = round.value__;
		return result;
	}

	[SpecialName]
	public string get_RaceTableName()
	{
		string raceTitleName = get_RaceTitleName();
		string empty = string.Empty;
		return raceTitleName.Replace("\n", empty);
	}

	[SpecialName]
	public string get_RaceName()
	{
		RaceInstance raceInstanceMaster = _raceInstanceMaster;
		return raceInstanceMaster.get_RaceName();
	}

	[SpecialName]
	public string get_RaceNameShort()
	{
		RaceInstance raceInstanceMaster = _raceInstanceMaster;
		return raceInstanceMaster.get_RaceNameShort();
	}

	[SpecialName]
	public RaceGroup get_RaceGroup()
	{
		Race raceMaster = _raceMaster;
		return (RaceGroup)raceMaster.Group;
	}

	[SpecialName]
	public int get_RaceNo()
	{
		return <RaceNo>k__BackingField;
	}

	[SpecialName]
	private void set_RaceNo(int value)
	{
		<RaceNo>k__BackingField = value;
	}

	[SpecialName]
	public Grade get_Grade()
	{
		Race raceMaster = _raceMaster;
		return (Grade)raceMaster.Grade;
	}

	[SpecialName]
	public RaceCourseSet get_RaceCourseSet()
	{
		return <RaceCourseSet>k__BackingField;
	}

	[SpecialName]
	private void set_RaceCourseSet(RaceCourseSet value)
	{
		<RaceCourseSet>k__BackingField = value;
	}

	[SpecialName]
	public RaceFenceSet get_FenceSet()
	{
		return <FenceSet>k__BackingField;
	}

	[SpecialName]
	private void set_FenceSet(RaceFenceSet value)
	{
		<FenceSet>k__BackingField = value;
	}

	[SpecialName]
	public RaceTrack get_RaceTrack()
	{
		return <RaceTrack>k__BackingField;
	}

	[SpecialName]
	private void set_RaceTrack(RaceTrack value)
	{
		<RaceTrack>k__BackingField = value;
	}

	[SpecialName]
	public int get_GoalGate()
	{
		return <GoalGate>k__BackingField;
	}

	[SpecialName]
	private void set_GoalGate(int value)
	{
		<GoalGate>k__BackingField = value;
	}

	[SpecialName]
	public int get_GoalGateFlower()
	{
		return <GoalGateFlower>k__BackingField;
	}

	[SpecialName]
	private void set_GoalGateFlower(int value)
	{
		<GoalGateFlower>k__BackingField = value;
	}

	[SpecialName]
	public int get_RaceTrackId()
	{
		RaceCourseSet raceCourseSet = <RaceCourseSet>k__BackingField;
		return raceCourseSet.RaceTrackId;
	}

	[SpecialName]
	public int get_RaceTrackVariationId()
	{
		return <RaceTrackVariationId>k__BackingField;
	}

	[SpecialName]
	private void set_RaceTrackVariationId(int value)
	{
		<RaceTrackVariationId>k__BackingField = value;
	}

	[SpecialName]
	public InitialLaneType get_InitialLaneType()
	{
		return <InitialLaneType>k__BackingField;
	}

	[SpecialName]
	private void set_InitialLaneType(InitialLaneType value)
	{
		<InitialLaneType>k__BackingField = value;
	}

	[SpecialName]
	public CourseAround get_Inout()
	{
		RaceCourseSet raceCourseSet = <RaceCourseSet>k__BackingField;
		return (CourseAround)raceCourseSet.Inout;
	}

	[SpecialName]
	public Rotation get_Rotation()
	{
		RaceCourseSet raceCourseSet = <RaceCourseSet>k__BackingField;
		return (Rotation)raceCourseSet.Turn;
	}

	[SpecialName]
	public Rotation get_RotationCategory()
	{
		return <RotationCategory>k__BackingField;
	}

	[SpecialName]
	private void set_RotationCategory(Rotation value)
	{
		<RotationCategory>k__BackingField = value;
	}

	[SpecialName]
	public GroundType get_GroundType()
	{
		RaceCourseSet raceCourseSet = <RaceCourseSet>k__BackingField;
		return (GroundType)raceCourseSet.Ground;
	}

	[SpecialName]
	public ResultBoardConditionType get_ResultBoardConditionType()
	{
		return <ResultBoardConditionType>k__BackingField;
	}

	[SpecialName]
	private void set_ResultBoardConditionType(ResultBoardConditionType value)
	{
		<ResultBoardConditionType>k__BackingField = value;
	}

	[SpecialName]
	public int get_CourseOnlyDistance()
	{
		RaceCourseSet raceCourseSet = <RaceCourseSet>k__BackingField;
		return raceCourseSet.Distance;
	}

	[SpecialName]
	public int get_RunUpDistance()
	{
		RaceCourseSet raceCourseSet = <RaceCourseSet>k__BackingField;
		return raceCourseSet.RunUp;
	}

	public int GetCourseDistanceWithRunUp()
	{
		RaceCourseSet raceCourseSet = <RaceCourseSet>k__BackingField;
		int distance = raceCourseSet.Distance;
		int runUp = raceCourseSet.RunUp;
		return runUp + distance;
	}

	[SpecialName]
	public float get_CourseSectionDistance()
	{
		float num = <CourseSectionDistance>k__BackingField;
		return 0f;
	}

	[SpecialName]
	private void set_CourseSectionDistance(float value)
	{
		<CourseSectionDistance>k__BackingField = value;
	}

	[SpecialName]
	public CourseDistanceType get_CourseDistanceType()
	{
		return <CourseDistanceType>k__BackingField;
	}

	[SpecialName]
	private void set_CourseDistanceType(CourseDistanceType value)
	{
		<CourseDistanceType>k__BackingField = value;
	}

	[SpecialName]
	public int get_CourseFurlongNum()
	{
		return <CourseFurlongNum>k__BackingField;
	}

	[SpecialName]
	private void set_CourseFurlongNum(int value)
	{
		<CourseFurlongNum>k__BackingField = value;
	}

	[SpecialName]
	public int get_MaxEntryNum()
	{
		Race raceMaster = _raceMaster;
		return raceMaster.EntryNum;
	}

	[SpecialName]
	public string get_FanfareCueSheetName()
	{
		Race raceMaster = _raceMaster;
		string realFfCuesheetName = raceMaster.RealFfCuesheetName;
		string result = raceMaster.FfCuesheetName;
		if (!string.IsNullOrEmpty(realFfCuesheetName))
		{
			SaveDataManager instance = MonoSingleton<SaveDataManager>.get_Instance();
			ApplicationSettingSaveLoader applicationSettingSaveLoder = instance._applicationSettingSaveLoder;
			ObscuredBool isFanfareGameOriginalSound = applicationSettingSaveLoder.get_IsFanfareGameOriginalSound();
			if (!ObscuredBool.op_Implicit(isFanfareGameOriginalSound))
			{
				Race raceMaster2 = _raceMaster;
				result = raceMaster2.RealFfCuesheetName;
			}
		}
		return result;
	}

	[SpecialName]
	public string get_FanfareCueName()
	{
		Race raceMaster = _raceMaster;
		string realFfCueName = raceMaster.RealFfCueName;
		string text = raceMaster.FfCueName;
		if (string.IsNullOrEmpty(realFfCueName))
		{
			return text;
		}
		SaveDataManager instance = MonoSingleton<SaveDataManager>.get_Instance();
		ApplicationSettingSaveLoader applicationSettingSaveLoder = instance._applicationSettingSaveLoder;
		ObscuredBool isFanfareGameOriginalSound = applicationSettingSaveLoder.get_IsFanfareGameOriginalSound();
		if (!ObscuredBool.op_Implicit(isFanfareGameOriginalSound))
		{
			Race raceMaster2 = _raceMaster;
			text = raceMaster2.RealFfCueName;
		}
		return RaceUtil.GetFanfareCueNameWithSuffix(text, this);
	}

	[SpecialName]
	public bool get_IsHalfGate()
	{
		return <IsHalfGate>k__BackingField;
	}

	[SpecialName]
	private void set_IsHalfGate(bool value)
	{
		<IsHalfGate>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsHorseNumVariationGate()
	{
		return <IsHorseNumVariationGate>k__BackingField;
	}

	[SpecialName]
	private void set_IsHorseNumVariationGate(bool value)
	{
		<IsHorseNumVariationGate>k__BackingField = value;
	}

	[SpecialName]
	public TurfVisionType get_TurfVisionType()
	{
		return <TurfVisionType>k__BackingField;
	}

	[SpecialName]
	private void set_TurfVisionType(TurfVisionType value)
	{
		<TurfVisionType>k__BackingField = value;
	}

	[SpecialName]
	public GroundCondition get_GroundCondition()
	{
		return <GroundCondition>k__BackingField;
	}

	[SpecialName]
	private void set_GroundCondition(GroundCondition value)
	{
		<GroundCondition>k__BackingField = value;
	}

	[SpecialName]
	public Weather get_Weather()
	{
		return <Weather>k__BackingField;
	}

	[SpecialName]
	public void set_Weather(Weather value)
	{
		<Weather>k__BackingField = value;
	}

	[SpecialName]
	public SubWeather get_SubWeather()
	{
		return <SubWeather>k__BackingField;
	}

	[SpecialName]
	public void set_SubWeather(SubWeather value)
	{
		<SubWeather>k__BackingField = value;
	}

	[SpecialName]
	public BgSeason get_Season()
	{
		return <Season>k__BackingField;
	}

	[SpecialName]
	public void set_Season(BgSeason value)
	{
		<Season>k__BackingField = value;
	}

	[SpecialName]
	public Time get_Time()
	{
		return <Time>k__BackingField;
	}

	[SpecialName]
	public void set_Time(Time value)
	{
		<Time>k__BackingField = value;
	}

	[SpecialName]
	public float get_BaseSpeed()
	{
		float baseSpeed = _baseSpeed;
		return 0f;
	}

	[SpecialName]
	public void set_BaseSpeed(float value)
	{
		_baseSpeed = value;
	}

	[SpecialName]
	public float get_BorderTimeScaled()
	{
		float num = <BorderTimeScaled>k__BackingField;
		return 0f;
	}

	[SpecialName]
	private void set_BorderTimeScaled(float value)
	{
		<BorderTimeScaled>k__BackingField = value;
	}

	[SpecialName]
	public Difficulty get_RaceDifficulty()
	{
		return <RaceDifficulty>k__BackingField;
	}

	[SpecialName]
	public void set_RaceDifficulty(Difficulty value)
	{
		<RaceDifficulty>k__BackingField = value;
	}

	[SpecialName]
	public int get_SpRuleDataId()
	{
		return <SpRuleDataId>k__BackingField;
	}

	[SpecialName]
	public void set_SpRuleDataId(int value)
	{
		<SpRuleDataId>k__BackingField = value;
	}

	[SpecialName]
	public int get_NumRaceHorses()
	{
		return <NumRaceHorses>k__BackingField;
	}

	[SpecialName]
	private void set_NumRaceHorses(int value)
	{
		<NumRaceHorses>k__BackingField = value;
	}

	[SpecialName]
	public int get_PostNumberMax()
	{
		return <PostNumberMax>k__BackingField;
	}

	[SpecialName]
	private void set_PostNumberMax(int value)
	{
		<PostNumberMax>k__BackingField = value;
	}

	[SpecialName]
	public int get_PlayerHorseIndex()
	{
		int num = <OverridePlayerHorseIndex>k__BackingField;
		if (num + 1 != 0)
		{
			return num;
		}
		return _playerHorseIndex;
	}

	[SpecialName]
	public void set_PlayerHorseIndex(int value)
	{
		_playerHorseIndex = value;
	}

	[SpecialName]
	public bool get_IsPlayerHorseIndexInitialized()
	{
		int playerHorseIndex = _playerHorseIndex;
		int num = playerHorseIndex + 1;
		bool flag = num == 0;
		return !flag;
	}

	[SpecialName]
	public int get_OverridePlayerHorseIndex()
	{
		return <OverridePlayerHorseIndex>k__BackingField;
	}

	[SpecialName]
	private void set_OverridePlayerHorseIndex(int value)
	{
		<OverridePlayerHorseIndex>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsForceSoloModeRace()
	{
		RaceType raceType = <RaceType>k__BackingField;
		WorkHeroesData workHeroesData;
		int num2;
		if (raceType == (RaceType)16)
		{
			WorkDataManager instance = Singleton<WorkDataManager>._instance;
			workHeroesData = instance.<HeroesData>k__BackingField;
			if (workHeroesData != null)
			{
				TempData instance2 = Singleton<TempData>._instance;
				RaceTempData raceData = instance2.RaceData;
				if (!raceData.<IsHeroesFinalTeamRaceSetting>k__BackingField)
				{
					int num = <OverridePlayerHorseIndex>k__BackingField;
					if (num + 1 != 0)
					{
						num2 = 0;
						goto IL_0165;
					}
				}
				bool flag = RaceUtil.IsNotPlayerHorseDynamicCameraSetting();
				bool flag2 = !flag;
				num2 = (flag2 ? 1 : 0);
				goto IL_0165;
			}
		}
		return false;
		IL_0165:
		FinalCurrentRaceInfo finalCurrentRace = workHeroesData._finalCurrentRace;
		bool flag3 = finalCurrentRace.IsValid();
		bool flag4 = num2 == 0;
		return flag4 & flag3;
	}

	[SpecialName]
	public int get_OverWrittenRaceHorseNum()
	{
		return <OverWrittenRaceHorseNum>k__BackingField;
	}

	[SpecialName]
	private void set_OverWrittenRaceHorseNum(int value)
	{
		<OverWrittenRaceHorseNum>k__BackingField = value;
	}

	[SpecialName]
	public HorseData[] get_PlayerTeamMemberArray()
	{
		return <PlayerTeamMemberArray>k__BackingField;
	}

	[SpecialName]
	private void set_PlayerTeamMemberArray(HorseData[] value)
	{
		<PlayerTeamMemberArray>k__BackingField = value;
	}

	[SpecialName]
	public HorseData get_PlayerTeamTopFinishOrderHorse()
	{
		return <PlayerTeamTopFinishOrderHorse>k__BackingField;
	}

	[SpecialName]
	private void set_PlayerTeamTopFinishOrderHorse(HorseData value)
	{
		<PlayerTeamTopFinishOrderHorse>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsGateInPopularityInitialized()
	{
		return <IsGateInPopularityInitialized>k__BackingField;
	}

	[SpecialName]
	private void set_IsGateInPopularityInitialized(bool value)
	{
		<IsGateInPopularityInitialized>k__BackingField = value;
	}

	[SpecialName]
	public HorseData[] get_RaceHorse()
	{
		return <RaceHorse>k__BackingField;
	}

	[SpecialName]
	private void set_RaceHorse(HorseData[] value)
	{
		<RaceHorse>k__BackingField = value;
	}

	[SpecialName]
	public int[] get_OverWrittenHorseNumberArray()
	{
		return <OverWrittenHorseNumberArray>k__BackingField;
	}

	[SpecialName]
	private void set_OverWrittenHorseNumberArray(int[] value)
	{
		<OverWrittenHorseNumberArray>k__BackingField = value;
	}

	[SpecialName]
	public int get_LastOrder()
	{
		int num = <NumRaceHorses>k__BackingField;
		return num - 1;
	}

	[SpecialName]
	public RaceBibColor get_RaceBibMaster()
	{
		return <RaceBibMaster>k__BackingField;
	}

	[SpecialName]
	public void set_RaceBibMaster(RaceBibColor value)
	{
		<RaceBibMaster>k__BackingField = value;
	}

	[SpecialName]
	public Race get_RaceMaster()
	{
		return _raceMaster;
	}

	[SpecialName]
	public RaceInstance get_RaceInstanceMaster()
	{
		return _raceInstanceMaster;
	}

	public bool HasRaceSimData()
	{
		RaceSimulateData raceSimulateData = <SimData>k__BackingField;
		int num;
		if (raceSimulateData != null)
		{
			num = 1;
		}
		else
		{
			string value = <SimDataBase64>k__BackingField;
			bool flag = string.IsNullOrEmpty(value);
			num = (flag ? 1 : 0) ^ 1;
		}
		return (byte)(num & 1) != 0;
	}

	[SpecialName]
	public string get_SimDataBase64()
	{
		return <SimDataBase64>k__BackingField;
	}

	[SpecialName]
	private void set_SimDataBase64(string value)
	{
		<SimDataBase64>k__BackingField = value;
	}

	[SpecialName]
	public RaceSimulateData get_SimData()
	{
		return <SimData>k__BackingField;
	}

	[SpecialName]
	private void set_SimData(RaceSimulateData value)
	{
		<SimData>k__BackingField = value;
	}

	[SpecialName]
	public RaceSimulateReader get_SimReader()
	{
		return <SimReader>k__BackingField;
	}

	[SpecialName]
	private void set_SimReader(RaceSimulateReader value)
	{
		<SimReader>k__BackingField = value;
	}

	public void SetAndDeserializeBase64(string simDataBase64)
	{
		//IL_002f: Expected Obj, but got I
		<SimDataBase64>k__BackingField = simDataBase64;
		if (!string.IsNullOrEmpty(simDataBase64))
		{
			string @base = <SimDataBase64>k__BackingField;
			RaceSimulateImporterBase64 raceSimulateImporterBase = new RaceSimulateImporterBase64(@base);
			((RaceSimulateImporterBase64)0).Import();
			RaceSimulateData simData = raceSimulateImporterBase.<ImportedSimData>k__BackingField;
			SetupSimulateData(simData);
		}
	}

	public void SetupSimulateData(RaceSimulateData simData)
	{
		//IL_0088: Expected I4, but got Obj
		<SimData>k__BackingField = simData;
		if (simData != null)
		{
			RaceSimulateReader raceSimulateReader = (<SimReader>k__BackingField = new RaceSimulateReader());
			RaceSimulateData simulateData = <SimData>k__BackingField;
			raceSimulateReader.ImportDirect(simulateData);
			RaceSimulateData raceSimulateData = <SimData>k__BackingField;
			CacheHorseFinishOrder(raceSimulateData);
			DecidePlayerHorseIndexByFinishOrder();
			int playerHorseIndex = _playerHorseIndex;
			int num = playerHorseIndex + 1;
			bool flag = num == 0;
			int num2 = (int)raceSimulateData;
			if (!flag)
			{
				int num3 = <OverridePlayerHorseIndex>k__BackingField;
				HorseData[] raceHorses = <RaceHorse>k__BackingField;
				num2 = ((num3 + 1 != 0) ? num3 : playerHorseIndex);
				RaceUtil.CalcGateInPopularity(raceHorses, num2);
				<IsGateInPopularityInitialized>k__BackingField = true;
			}
			InitDefeat();
		}
	}

	private void InitDefeat()
	{
		HorseData[] array = <RaceHorse>k__BackingField;
		int num = 0;
		while (true)
		{
			int num2 = array.Length;
			if (num < num2)
			{
				RaceSimulateReader raceSimulateReader = <SimReader>k__BackingField;
				HorseData horseData = array[num];
				DefeatType defeat = raceSimulateReader.GetDefeat(num);
				horseData.<Defeat>k__BackingField = defeat;
				array = <RaceHorse>k__BackingField;
				num++;
				continue;
			}
			break;
		}
	}

	public void ReimportSimulateData()
	{
		RaceSimulateData simData = <SimData>k__BackingField;
		SetupSimulateData(simData);
	}

	public bool IsEnableRaceAnalyze()
	{
		RaceSimulateData raceSimulateData = <SimData>k__BackingField;
		RaceSimulateDataHeader raceSimulateDataHeader = raceSimulateData.<Header>k__BackingField;
		int version = raceSimulateDataHeader.Version;
		int num = version - 100000003;
		bool flag = num < 0;
		bool flag2 = num == 0;
		int num2 = version ^ 0x5F5E103;
		int num3 = version ^ num;
		int num4 = num2 & num3;
		bool flag3 = num4 < 0;
		bool flag4 = flag == flag3;
		bool flag5 = !flag2;
		return flag4 & flag5;
	}

	[SpecialName]
	public bool get_IsDoneSimulate()
	{
		RaceSimulateData raceSimulateData = <SimData>k__BackingField;
		bool flag = raceSimulateData == null;
		return !flag;
	}

	[SpecialName]
	public int get_EpisodeRaceReplayId()
	{
		return <EpisodeRaceReplayId>k__BackingField;
	}

	[SpecialName]
	private void set_EpisodeRaceReplayId(int value)
	{
		<EpisodeRaceReplayId>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsNotSimulateExport()
	{
		return <IsNotSimulateExport>k__BackingField;
	}

	[SpecialName]
	public void set_IsNotSimulateExport(bool value)
	{
		<IsNotSimulateExport>k__BackingField = value;
	}

	[SpecialName]
	public SimulateExportType get_CurSimulateExportType()
	{
		return SimulateExportType.Null;
	}

	[SpecialName]
	public List<CourseSlope> get_SlopeList()
	{
		return <SlopeList>k__BackingField;
	}

	[SpecialName]
	public void set_SlopeList(List<CourseSlope> value)
	{
		<SlopeList>k__BackingField = value;
	}

	[SpecialName]
	public List<CourseCorner> get_CornerList()
	{
		return <CornerList>k__BackingField;
	}

	[SpecialName]
	public void set_CornerList(List<CourseCorner> value)
	{
		<CornerList>k__BackingField = value;
	}

	[SpecialName]
	public List<CourseStraight> get_StraightList()
	{
		return <StraightList>k__BackingField;
	}

	[SpecialName]
	public void set_StraightList(List<CourseStraight> value)
	{
		<StraightList>k__BackingField = value;
	}

	[SpecialName]
	public static bool get_IsSkipMemberList()
	{
		return <IsSkipMemberList>k__BackingField;
	}

	[SpecialName]
	public static void set_IsSkipMemberList(bool value)
	{
		<IsSkipMemberList>k__BackingField = value;
	}

	[SpecialName]
	public static float get_LaneDistanceMin()
	{
		_ = 0;
		return 0f;
	}

	[SpecialName]
	public float get_LaneDistanceMax()
	{
		float num = <LaneDistanceMax>k__BackingField;
		return 0f;
	}

	[SpecialName]
	private void set_LaneDistanceMax(float value)
	{
		<LaneDistanceMax>k__BackingField = value;
	}

	[SpecialName]
	public RaceReplayCheckInfo get_ReplayCheckInfo()
	{
		return <ReplayCheckInfo>k__BackingField;
	}

	[SpecialName]
	public void set_ReplayCheckInfo(RaceReplayCheckInfo value)
	{
		<ReplayCheckInfo>k__BackingField = value;
	}

	[SpecialName]
	public RaceReplayCheckInfoDaily get_ReplayCheckInfoDaily()
	{
		return <ReplayCheckInfoDaily>k__BackingField;
	}

	[SpecialName]
	public void set_ReplayCheckInfoDaily(RaceReplayCheckInfoDaily value)
	{
		<ReplayCheckInfoDaily>k__BackingField = value;
	}

	[SpecialName]
	public RaceReplayCheckInfoLegend get_ReplayCheckInfoLegend()
	{
		return <ReplayCheckInfoLegend>k__BackingField;
	}

	[SpecialName]
	public void set_ReplayCheckInfoLegend(RaceReplayCheckInfoLegend value)
	{
		<ReplayCheckInfoLegend>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsDailyLegendRace()
	{
		return <IsDailyLegendRace>k__BackingField;
	}

	[SpecialName]
	public void set_IsDailyLegendRace(bool value)
	{
		<IsDailyLegendRace>k__BackingField = value;
	}

	[SpecialName]
	public RaceReplayCheckInfoChallengeMatch get_ReplayCheckInfoChallengeMatch()
	{
		return <ReplayCheckInfoChallengeMatch>k__BackingField;
	}

	[SpecialName]
	public void set_ReplayCheckInfoChallengeMatch(RaceReplayCheckInfoChallengeMatch value)
	{
		<ReplayCheckInfoChallengeMatch>k__BackingField = value;
	}

	[SpecialName]
	public int get_ResultHorseIndex()
	{
		return <ResultHorseIndex>k__BackingField;
	}

	[SpecialName]
	public void set_ResultHorseIndex(int value)
	{
		<ResultHorseIndex>k__BackingField = value;
	}

	[SpecialName]
	public CharaGradeType get_PrevGradeType()
	{
		return <PrevGradeType>k__BackingField;
	}

	[SpecialName]
	public void set_PrevGradeType(CharaGradeType value)
	{
		<PrevGradeType>k__BackingField = value;
	}

	[SpecialName]
	public RaceGimmickType get_MainStoryRaceGimmickType()
	{
		return <MainStoryRaceGimmickType>k__BackingField;
	}

	[SpecialName]
	private void set_MainStoryRaceGimmickType(RaceGimmickType value)
	{
		<MainStoryRaceGimmickType>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsMainStoryRaceMatchGimmick()
	{
		return <IsMainStoryRaceMatchGimmick>k__BackingField;
	}

	[SpecialName]
	private void set_IsMainStoryRaceMatchGimmick(bool value)
	{
		<IsMainStoryRaceMatchGimmick>k__BackingField = value;
	}

	[SpecialName]
	public bool get_IsNeedShowOverRunResultUI()
	{
		RaceTrack raceTrack = <RaceTrack>k__BackingField;
		if (raceTrack != null)
		{
			int overrunResultType = raceTrack.OverrunResultType;
			bool flag = overrunResultType < 0;
			bool flag2 = overrunResultType == 0;
			int num = overrunResultType ^ overrunResultType;
			int num2 = overrunResultType & num;
			bool flag3 = num2 < 0;
			bool flag4 = flag == flag3;
			bool flag5 = !flag2;
			return flag4 & flag5;
		}
		return false;
	}

	[SpecialName]
	public uint get_UnlockFlags()
	{
		return <UnlockFlags>k__BackingField;
	}

	public bool IsUnlock(UnlockFlag flag)
	{
		uint num = <UnlockFlags>k__BackingField;
		int num2 = (int)num & (int)flag;
		bool flag2 = num2 == 0;
		return !flag2;
	}

	public RaceInfo(LoadRaceInfo loadRaceInfo)
	{
		//IL_0405: Invalid comparison between F4 and I4
		//IL_0429: Expected I4, but got I8
		//IL_0782: Expected Obj, but got I4
		int num = 0;
		_baseSpeed = -1f;
		_playerHorseIndex = -1;
		_phaseCalculator = new RacePhaseCalculator();
		base..ctor();
		RaceType raceType = (<RaceType>k__BackingField = loadRaceInfo.<RaceType>k__BackingField);
		<MainStoryRaceGimmickType>k__BackingField = loadRaceInfo.<MainStoryRaceGimmickType>k__BackingField;
		<IsMainStoryRaceMatchGimmick>k__BackingField = loadRaceInfo.<IsMainStoryRaceMatchGimmick>k__BackingField;
		<UnlockFlags>k__BackingField = loadRaceInfo.<UnlockFlags>k__BackingField;
		<OverWrittenRaceHorseNum>k__BackingField = loadRaceInfo.<OverWrittenRaceHorseNum>k__BackingField;
		if (raceType == (RaceType)3)
		{
			<EpisodeRaceReplayId>k__BackingField = loadRaceInfo.StoryRaceId;
		}
		if (Singleton<MasterDataManager>._instance.<masterRaceInstance>k__BackingField != null)
		{
			string text2;
			string text3;
			if ((_raceInstanceMaster = Singleton<MasterDataManager>._instance.<masterRaceInstance>k__BackingField.Get(loadRaceInfo.<RaceInstanceId>k__BackingField)) != null)
			{
				MasterDataManager instance = Singleton<MasterDataManager>._instance;
				RaceInstance raceInstanceMaster = _raceInstanceMaster;
				Race race = (_raceMaster = instance.<masterRace>k__BackingField.Get(raceInstanceMaster.RaceId));
				if (race != null)
				{
					<GoalGate>k__BackingField = race.GoalGate;
					<RandomSeed>k__BackingField = loadRaceInfo.<RandomSeed>k__BackingField;
					MasterDataManager instance2 = Singleton<MasterDataManager>._instance;
					Race raceMaster = _raceMaster;
					RaceCourseSet raceCourseSet = (<RaceCourseSet>k__BackingField = instance2.<masterRaceCourseSet>k__BackingField.Get(raceMaster.CourseSet));
					if (raceCourseSet != null)
					{
						<CourseSectionDistance>k__BackingField = (float)raceCourseSet.Distance / 24f;
						MasterDataManager instance3 = Singleton<MasterDataManager>._instance;
						RaceCourseSet raceCourseSet2 = <RaceCourseSet>k__BackingField;
						RaceTrack raceTrack = (<RaceTrack>k__BackingField = instance3.<masterRaceTrack>k__BackingField.Get(raceCourseSet2.RaceTrackId));
						if (raceTrack != null)
						{
							<InitialLaneType>k__BackingField = (InitialLaneType)raceTrack.InitialLaneType;
							<TurfVisionType>k__BackingField = (TurfVisionType)raceTrack.TurfVisionType;
							int boardConditionType = raceTrack.BoardConditionType;
							RaceCourseSet raceCourseSet3 = <RaceCourseSet>k__BackingField;
							<ResultBoardConditionType>k__BackingField = (ResultBoardConditionType)boardConditionType;
							Rotation courseRotationCategory = (Rotation)StandaloneSimulator.RaceUtil.GetCourseRotationCategory((Rotation)raceCourseSet3.Turn);
							RaceCourseSet raceCourseSet4 = <RaceCourseSet>k__BackingField;
							<RotationCategory>k__BackingField = courseRotationCategory;
							int distance = raceCourseSet4.Distance;
							float num2 = (float)distance * 0.005f;
							int num3 = (int)num2;
							if (num2 == 2.139095E+09f)
							{
								num3 = int.MinValue;
							}
							<CourseFurlongNum>k__BackingField = num3;
							CourseDistanceType courseDistanceType = (CourseDistanceType)StandaloneSimulator.RaceUtil.CalcDistanceType(distance);
							RaceCourseSet raceCourseSet5 = <RaceCourseSet>k__BackingField;
							<CourseDistanceType>k__BackingField = courseDistanceType;
							<LaneDistanceMax>k__BackingField = Math.MasterInt2Float(raceCourseSet5.FloatLaneMax);
							MasterDataManager instance4 = Singleton<MasterDataManager>._instance;
							RaceCourseSet raceCourseSet6 = <RaceCourseSet>k__BackingField;
							RaceFenceSet raceFenceSet = instance4.<masterRaceFenceSet>k__BackingField.Get(raceCourseSet6.FenceSet);
							Race raceMaster2 = _raceMaster;
							<FenceSet>k__BackingField = raceFenceSet;
							<RaceBibMaster>k__BackingField = GetBibColorMaster(raceMaster2.Id, raceMaster2.Grade);
							RaceInstance raceInstanceMaster2 = _raceInstanceMaster;
							GroundCondition groundCondition = loadRaceInfo.<GroundCondition>k__BackingField;
							Weather weather = loadRaceInfo.<Weather>k__BackingField;
							SubWeather subWeather = loadRaceInfo.<SubWeather>k__BackingField;
							BgSeason bgSeason = loadRaceInfo.<Season>k__BackingField;
							<GroundCondition>k__BackingField = groundCondition;
							<Weather>k__BackingField = weather;
							<SubWeather>k__BackingField = subWeather;
							<Season>k__BackingField = bgSeason;
							<Time>k__BackingField = (Time)raceInstanceMaster2.Time;
							<RaceNo>k__BackingField = raceInstanceMaster2.RaceNumber;
							<ReplayCheckInfo>k__BackingField = new RaceReplayCheckInfo();
							RaceRewardSingle = new RaceRewardInfoSingle();
							<IsSkipMemberList>k__BackingField = (object)(<RaceType>k__BackingField - 3) == null;
							InitRacePhase();
							RaceType raceType2 = <RaceType>k__BackingField;
							<IsGateInPopularityInitialized>k__BackingField = false;
							<SingleRaceProgramId>k__BackingField = 0;
							<OverWrittenHorseNumberArray>k__BackingField = null;
							if (raceType2 == (RaceType)3)
							{
								int num4 = <OverWrittenRaceHorseNum>k__BackingField;
								if (num4 <= 0)
								{
									num4 = loadRaceInfo.<SortedRaceHorseDataArray>k__BackingField.Length;
								}
								int[] ignoreHorseNumberArray = loadRaceInfo.<IgnoreHorseNumberArray>k__BackingField;
								int[] array = CreateHorseNumberArray(num4, ignoreHorseNumberArray);
								<OverWrittenHorseNumberArray>k__BackingField = array;
							}
							int num5 = loadRaceInfo.<RaceTrackVariationId>k__BackingField;
							<RaceTrackVariationId>k__BackingField = num5;
							return;
						}
						string text = num.ToString();
						text2 = "不正なRaceCourseSetMaster.RaceTrackIdです。Id=";
						text3 = text;
					}
					else
					{
						string text4 = num.ToString();
						text2 = "不正なRaceMaster.courseSetです。Id=";
						text3 = text4;
					}
				}
				else
				{
					string text5 = num.ToString();
					text2 = "不正なRaceIdです。Id=";
					text3 = text5;
				}
			}
			else
			{
				string text6 = num.ToString();
				text2 = "不正なRaceInstanceIdです。Id=";
				text3 = text6;
			}
			string message = text2 + text3;
			Exception ex = new Exception(message);
			throw new OutOfMemoryException();
		}
		Exception ex2 = new Exception("masterRaceInstanceが初期化されていない");
		throw new OutOfMemoryException();
	}

	public void InitByScenarioForUI()
	{
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		RaceCourseSet raceCourseSet = raceInfo.<RaceCourseSet>k__BackingField;
		int id = raceCourseSet.Id;
		string courseParamPath = ResourcePath.GetCourseParamPath(id);
		GameObject gameObject = ResourceManager.LoadOnView<GameObject>(courseParamPath, ViewId.None);
		CourseParamTable component = gameObject.GetComponent<CourseParamTable>();
		InitByRaceCourseSetForUI(component);
	}

	public void InitByRaceCourseSetForUI(CourseParamTable courseParamTable)
	{
		CourseEventManager courseEventManager = new CourseEventManager();
		courseEventManager.Init(courseParamTable, Mode.SystemTextAnimation);
		CourseParam[] courseEventCorner = courseEventManager.GetCourseEventCorner();
		RaceCourseSet raceCourseSet = <RaceCourseSet>k__BackingField;
		int distance = raceCourseSet.Distance;
		int runUp = raceCourseSet.RunUp;
		int courseDistance = runUp + distance;
		List<> list = StandaloneSimulator.RaceUtil.CalcCornerList(courseEventCorner, courseDistance);
		<CornerList>k__BackingField = (List<CourseCorner>)(object)list;
		CourseParam[] courseEventSlope = courseEventManager.GetCourseEventSlope();
		List<> list2 = StandaloneSimulator.RaceUtil.CalcSlopeList(courseEventSlope);
		<SlopeList>k__BackingField = (List<CourseSlope>)(object)list2;
		CourseParam[] courseEventStraight = courseEventManager.GetCourseEventStraight();
		bool isExistLastStraightEvent = courseEventManager.get_IsExistLastStraightEvent();
		List<> list3 = StandaloneSimulator.RaceUtil.CalcStraightList(courseEventStraight, isExistLastStraightEvent);
		<StraightList>k__BackingField = (List<CourseStraight>)(object)list3;
	}

	private static int[] CreateHorseNumberArray(int horseNum, int[] ignoreHorseNumberArray)
	{
		//IL_0127: Expected VT, but got Obj
		//IL_004a: Expected I4, but got Obj
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected Obj, but got Unknown
		<>c__DisplayClass347_0 obj = (<>c__DisplayClass347_0)ignoreHorseNumberArray;
		int[] array = new int[horseNum];
		int num2;
		if (ignoreHorseNumberArray != null)
		{
			int num = ignoreHorseNumberArray.Length;
			bool flag = num == 0;
			num2 = (flag ? 1 : 0);
		}
		else
		{
			num2 = 1;
		}
		if (horseNum >= 1)
		{
			int num3 = 0;
			bool flag2 = (byte)(int)array != 0;
			int num4 = 0;
			bool flag5;
			do
			{
				int num5;
				if ((num2 & 1) != 0)
				{
					num5 = num4 + 1;
				}
				else
				{
					bool flag4;
					do
					{
						num4++;
						flag2 = <CreateHorseNumberArray>g__IsIgnoreHorseNumber|347_0(num4, ref obj);
						bool flag3 = !flag2;
						flag4 = !flag3;
						num5 = num4;
					}
					while (flag4);
				}
				int num6 = num3 << 2;
				object obj2 = array + num6;
				num3++;
				flag5 = num3 != horseNum;
				num4 = num5;
			}
			while (flag5);
		}
		return array;
	}

	private Time GetTime(RaceInstance masterRaceInstance)
	{
		return (Time)masterRaceInstance.Time;
	}

	[SpecialName]
	public RacePhaseCalculator get_PhaseCalc()
	{
		return _phaseCalculator;
	}

	private void InitRacePhase()
	{
		RaceCourseSet raceCourseSet = <RaceCourseSet>k__BackingField;
		RacePhaseCalculator phaseCalculator = _phaseCalculator;
		int distance = raceCourseSet.Distance;
		int runUp = raceCourseSet.RunUp;
		float sectionDistance = <CourseSectionDistance>k__BackingField;
		float courseDistance = distance;
		float runUpDistance = runUp;
		phaseCalculator.Init(courseDistance, runUpDistance, sectionDistance);
	}

	public HorsePhase GetPhaseByDistance(float distance)
	{
		RacePhaseCalculator phaseCalculator = _phaseCalculator;
		return phaseCalculator.GetPhaseByDistance(distance);
	}

	public void GetPhaseDistance(HorsePhase phase, out float startDis, out float endDis)
	{
		RacePhaseCalculator phaseCalculator = _phaseCalculator;
		phaseCalculator.GetPhaseDistance(phase, out startDis, out endDis);
	}

	[SpecialName]
	public float get_PhaseMiddleStartDistance()
	{
		RacePhaseCalculator phaseCalculator = _phaseCalculator;
		float num = phaseCalculator.<PhaseMiddleStartDistance>k__BackingField;
		return 0f;
	}

	[SpecialName]
	public float get_PhaseEndStartDistance()
	{
		RacePhaseCalculator phaseCalculator = _phaseCalculator;
		float num = phaseCalculator.<PhaseEndStartDistance>k__BackingField;
		return 0f;
	}

	[SpecialName]
	public float get_PhaseLastStartDistance()
	{
		RacePhaseCalculator phaseCalculator = _phaseCalculator;
		float num = phaseCalculator.<PhaseLastStartDistance>k__BackingField;
		return 0f;
	}

	public HorseData GetPlayerHorse(bool isValidOverride)
	{
		HorseData[] array = <RaceHorse>k__BackingField;
		int num;
		if (array != null)
		{
			if (isValidOverride)
			{
				num = <OverridePlayerHorseIndex>k__BackingField;
				if (num + 1 != 0)
				{
					goto IL_0093;
				}
			}
			num = _playerHorseIndex;
			goto IL_0093;
		}
		return null;
		IL_0093:
		return array[num];
	}

	public int GetPlayerHorseFinishOrder(bool isValidOverride)
	{
		//IL_00a2: Expected I4, but got I8
		//IL_0064: Expected I4, but got I8
		//IL_0127: Expected I4, but got Obj
		int num;
		if (isValidOverride)
		{
			num = <OverridePlayerHorseIndex>k__BackingField;
			if (num + 1 != 0)
			{
				if ((int)(num & 0x80000000L) == 0)
				{
					goto IL_00ca;
				}
				goto IL_0147;
			}
		}
		num = _playerHorseIndex;
		if ((int)(num & 0x80000000L) == 0)
		{
			goto IL_00ca;
		}
		goto IL_0147;
		IL_0147:
		int result = 0;
		goto IL_0155;
		IL_00ca:
		HorseData[] array = <RaceHorse>k__BackingField;
		int num2 = array.Length;
		if (num >= num2)
		{
			goto IL_0147;
		}
		HorseData playerHorse = GetPlayerHorse(isValidOverride);
		bool flag = playerHorse == null;
		result = (int)playerHorse;
		if (!flag)
		{
			result = playerHorse.FinishOrder;
		}
		goto IL_0155;
		IL_0155:
		return result;
	}

	public bool IsPlayableWiningLive()
	{
		//IL_01bb: Expected I4, but got Obj
		//IL_00cb: Expected Obj, but got I4
		//IL_013b: Expected Obj, but got I4
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected I4, but got Unknown
		RaceType raceType = <RaceType>k__BackingField;
		bool flag = raceType == (RaceType)3;
		bool result = false;
		if (!flag)
		{
			bool flag2 = raceType == (RaceType)10;
			result = false;
			if (!flag2)
			{
				RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
				bool flag3 = raceInfo == null;
				result = (byte)(int)raceInfo != 0;
				if (!flag3)
				{
					int playerHorseFinishOrder = raceInfo.GetPlayerHorseFinishOrder(isValidOverride: false);
					RaceType raceType2 = <RaceType>k__BackingField;
					if (raceType2 == (RaceType)6)
					{
						result = true;
					}
					else
					{
						WorkDataManager instance = Singleton<WorkDataManager>._instance;
						WorkChampionsData workChampionsData = instance.<ChampionsData>k__BackingField;
						bool isFinalRace = workChampionsData.get_IsFinalRace();
						RaceType raceType3 = <RaceType>k__BackingField;
						object obj = raceType3 - 5;
						bool flag4 = obj == null;
						int num = playerHorseFinishOrder - 3;
						bool flag5 = num < 0;
						int num2 = playerHorseFinishOrder ^ 3;
						int num3 = playerHorseFinishOrder ^ num;
						int num4 = num2 & num3;
						bool flag6 = num4 < 0;
						object obj2 = isFinalRace & flag4;
						bool flag7 = flag5 == flag6;
						bool flag8 = !flag7;
						result = (byte)((flag8 | obj2) ? 1 : 0) != 0;
					}
				}
			}
		}
		return result;
	}

	public void SetupHorseData(HorseData[] horseDataArray)
	{
		<RaceHorse>k__BackingField = horseDataArray;
		int num = horseDataArray.Length;
		<NumRaceHorses>k__BackingField = num;
		InitPlayerHorse(horseDataArray);
		int horseNum = <NumRaceHorses>k__BackingField;
		int postNumberMax = StandaloneSimulator.HorsePostNumberCalculator.GetPostNumberMax(horseNum);
		<PostNumberMax>k__BackingField = postNumberMax;
		CheckUseHalfGate();
		RaceTrack raceTrack = <RaceTrack>k__BackingField;
		int horseNumGateVariation = raceTrack.HorseNumGateVariation;
		int num2 = horseNumGateVariation - 1;
		bool flag = num2 == 0;
		<IsHorseNumVariationGate>k__BackingField = flag;
		InitHorseIndexByPopularity();
	}

	private void InitPlayerHorse(HorseData[] horseDataArray)
	{
		RaceInfo raceInfo = RaceManager.<RaceInfo>k__BackingField;
		if (raceInfo == null)
		{
			return;
		}
		RaceType raceType = <RaceType>k__BackingField;
		<>c__DisplayClass366_0 obj = new <>c__DisplayClass366_0();
		Func<HorseData, bool> func;
		nint num;
		Func<HorseData, bool> func2;
		IntPtr method = default;
		if (raceType <= (RaceType)8)
		{
			if (raceType != (RaceType)5)
			{
				if (raceType != (RaceType)8)
				{
					goto IL_04c5;
				}
				int currentRaceMyTeamId = RoomMatchUtil.GetCurrentRaceMyTeamId();
				obj.teamId = currentRaceMyTeamId;
				<>c__DisplayClass366_0 obj2 = default;
				func = new Func<HorseData, bool>(obj2, method);
				num = 0;
				obj2 = obj;
			}
			else
			{
				int num2 = <OverridePlayerHorseIndex>k__BackingField;
				if (num2 + 1 == 0)
				{
					func2 = <>c.static_10;
					if (func2 == null)
					{
						<>c CS$<>8__locals0 = <>c.<>9;
						func2 = (<>c.static_10 = (global::HorseData h) => ((HorseData)(object)h)?.get_IsUser() ?? false);
					}
					goto IL_052a;
				}
				<>c__DisplayClass366_2 obj3 = new <>c__DisplayClass366_2();
				HorseData[] array = <RaceHorse>k__BackingField;
				if (array != null)
				{
					int playerHorseIndex = _playerHorseIndex;
					array = (HorseData[])(object)array[playerHorseIndex];
				}
				obj3.playerHorseData = (HorseData)(object)array;
				func = null;
				num = 0;
				<>c__DisplayClass366_0 obj2 = (<>c__DisplayClass366_0)(object)obj3;
			}
		}
		else if (raceType != (RaceType)9)
		{
			if (raceType != (RaceType)16)
			{
				goto IL_04c5;
			}
			int num3 = <OverridePlayerHorseIndex>k__BackingField;
			if (num3 + 1 == 0)
			{
				func2 = <>c.static_8;
				if (func2 == null)
				{
					<>c CS$<>8__locals1 = <>c.<>9;
					func2 = (<>c.static_8 = (global::HorseData h) => ((HorseData)(object)h)?.get_IsUser() ?? false);
				}
				goto IL_052a;
			}
			<>c__DisplayClass366_1 obj4 = new <>c__DisplayClass366_1();
			HorseData[] array2 = <RaceHorse>k__BackingField;
			if (array2 != null)
			{
				int num4 = <OverridePlayerHorseIndex>k__BackingField;
				if (num4 + 1 == 0)
				{
					num4 = _playerHorseIndex;
				}
				array2 = (HorseData[])(object)array2[num4];
			}
			obj4.playerHorseData = (HorseData)(object)array2;
			func = null;
			num = 0;
			<>c__DisplayClass366_0 obj2 = (<>c__DisplayClass366_0)(object)obj4;
		}
		else
		{
			TempData instance = Singleton<TempData>._instance;
			PracticeRaceTempData practiceRaceData = instance.PracticeRaceData;
			List<int> mainHorseIndexList = practiceRaceData.<RaceMainHorseIndexList>k__BackingField;
			obj.mainHorseIndexList = mainHorseIndexList;
			func = null;
			num = 0;
			<>c__DisplayClass366_0 obj2 = obj;
		}
		method = num;
		Func<, > predicate = (Func<, >)(object)func;
		IEnumerable<HorseData> source = horseDataArray;
		goto IL_0497;
		IL_04c5:
		func2 = <>c.static_18;
		if (func2 == null)
		{
			<>c CS$<>8__locals2 = <>c.<>9;
			func2 = (<>c.static_18 = (global::HorseData h) => ((HorseData)(object)h)?.get_IsUser() ?? false);
		}
		goto IL_052a;
		IL_0497:
		IEnumerable<HorseData> source2 = Enumerable.Where(source, predicate);
		int num5 = (<PlayerTeamMemberArray>k__BackingField = Enumerable.ToArray(source2)).Length;
		RaceInfo raceInfo2 = RaceManager.<RaceInfo>k__BackingField;
		bool flag = num5 < 0;
		bool flag2 = num5 == 0;
		int num6 = num5 ^ num5;
		int num7 = num5 & num6;
		bool flag3 = num7 < 0;
		bool flag4 = flag == flag3;
		bool flag5 = !flag2;
		bool flag6 = flag4 & flag5;
		int num8 = num5 - 1;
		bool flag7 = num8 < 0;
		bool flag8 = num8 == 0;
		int num9 = num5 ^ 1;
		int num10 = num5 ^ num8;
		int num11 = num9 & num10;
		bool flag9 = num11 < 0;
		raceInfo2.<IsExistPlayerRace>k__BackingField = flag6;
		bool flag10 = flag7 == flag9;
		bool flag11 = !flag8;
		bool flag12 = flag10 & flag11;
		raceInfo2.<IsMultiplePlayerRace>k__BackingField = flag12;
		Func<, > func3 = <>c.static_20;
		if (func3 == null)
		{
			<>c CS$<>8__locals3 = <>c.<>9;
			func3 = (Func<, >)(object)(<>c.static_20 = (global::HorseData h) =>
			{
				//IL_002a: Expected Obj, but got I4
				if (h != null)
				{
					object obj5 = h.CardId;
					bool flag15 = obj5 == null;
					return !flag15;
				}
				return false;
			});
		}
		bool flag13 = Enumerable.Any(horseDataArray, func3);
		raceInfo2.<IsExistGhostRace>k__BackingField = flag13;
		RaceInfo raceInfo3 = RaceManager.<RaceInfo>k__BackingField;
		Func<, > func4 = <>c.static_28;
		if (func4 == null)
		{
			<>c CS$<>8__locals4 = <>c.<>9;
			func4 = (Func<, >)(object)(<>c.static_28 = (global::HorseData h) => ((HorseData)(object)h)?.get_IsFollow() ?? false);
		}
		bool flag14 = Enumerable.Any(horseDataArray, func4);
		raceInfo3.<IsExistFollowRace>k__BackingField = flag14;
		return;
		IL_052a:
		predicate = (Func<, >)(object)func2;
		source = horseDataArray;
		goto IL_0497;
	}

	private void InitHorseIndexByPopularity()
	{
		HorseData[] array = <RaceHorse>k__BackingField;
		int num = array.Length;
		int[] array2 = new int[num];
		HorseData[] array3 = <RaceHorse>k__BackingField;
		<HorseIndexByPopularity>k__BackingField = array2;
		int num2 = array3.Length;
		if (num2 >= 1)
		{
			int num3 = 0;
			do
			{
				HorseData horseData = array3[num3];
				int num4 = horseData.<Popularity>k__BackingField;
				array2[num4] = num3;
				num3++;
			}
			while (num3 < num2);
		}
	}

	private void CheckUseHalfGate()
	{
		int num = <OverWrittenRaceHorseNum>k__BackingField;
		if (num <= 0)
		{
			num = <NumRaceHorses>k__BackingField;
		}
		int num2;
		if (num > 9)
		{
			num2 = 0;
		}
		else
		{
			RaceTrack raceTrack = <RaceTrack>k__BackingField;
			int enableHalfGate = raceTrack.EnableHalfGate;
			int num3 = enableHalfGate - 1;
			bool flag = num3 == 0;
			num2 = (flag ? 1 : 0);
		}
		<IsHalfGate>k__BackingField = (byte)num2 != 0;
	}

	private void CheckHorseNumGateVariation()
	{
		RaceTrack raceTrack = <RaceTrack>k__BackingField;
		int horseNumGateVariation = raceTrack.HorseNumGateVariation;
		int num = horseNumGateVariation - 1;
		bool flag = num == 0;
		<IsHorseNumVariationGate>k__BackingField = flag;
	}

	private void CalcGateInPopularity()
	{
		int playerHorseIndex = _playerHorseIndex;
		if (playerHorseIndex + 1 != 0)
		{
			int num = <OverridePlayerHorseIndex>k__BackingField;
			HorseData[] raceHorses = <RaceHorse>k__BackingField;
			int playerHorseIndex2 = ((num + 1 != 0) ? num : playerHorseIndex);
			RaceUtil.CalcGateInPopularity(raceHorses, playerHorseIndex2);
			<IsGateInPopularityInitialized>k__BackingField = true;
		}
	}

	private void CacheHorseFinishOrder(RaceSimulateData simData)
	{
		RaceUtil.InitFinishInfo(simData, out var finishOrders, out var finishTimes, out var finishTimeRawArray, out var finishDiffTimes);
		int num = <NumRaceHorses>k__BackingField;
		int[] finishOrderArray;
		if (num > 0)
		{
			HorseData[] array = <RaceHorse>k__BackingField;
			int num2 = 0;
			do
			{
				HorseData horseData = array[num2];
				int finishOrder = finishOrders[num2];
				horseData.FinishOrder = finishOrder;
				float finishTimeScaled = finishTimes[num2];
				horseData.FinishTimeScaled = finishTimeScaled;
				float finishTimeRaw = finishTimeRawArray[num2];
				horseData.FinishTimeRaw = finishTimeRaw;
				float finishDiffTimeFromPrev = finishDiffTimes[num2];
				num2++;
				horseData.FinishDiffTimeFromPrev = finishDiffTimeFromPrev;
			}
			while (num2 < num);
			finishOrderArray = finishOrders;
		}
		else
		{
			finishOrderArray = finishOrders;
		}
		RaceUtil.InitHorseIndexByFinishOrder(finishOrderArray, out var horseIndexByFinishOrder);
		bool flag = <IsExistPlayerRace>k__BackingField;
		<HorseIndexByFinishOrder>k__BackingField = horseIndexByFinishOrder;
		if (!flag)
		{
			return;
		}
		<>c__DisplayClass371_0 CS$<>8__locals3 = new <>c__DisplayClass371_0();
		HorseData[] source = <PlayerTeamMemberArray>k__BackingField;
		Func<, > func = <>c.static_30;
		if (func == null)
		{
			<>c CS$<>8__locals1 = <>c.<>9;
			func = (Func<, >)(object)(<>c.static_30 = (global::HorseData h) =>
			{
				//IL_0017: Expected I4, but got Obj
				string trainerName = h.TrainerName;
				return (int)trainerName;
			});
		}
		int topPlayerFinishOrder = Enumerable.Min<HorseData>((IEnumerable<HorseData>)source, func);
		CS$<>8__locals3.topPlayerFinishOrder = topPlayerFinishOrder;
		HorseData[] source2 = <PlayerTeamMemberArray>k__BackingField;
		Func<HorseData, bool> predicate = (HorseData h) =>
		{
			int finishOrder2 = h.FinishOrder;
			int topPlayerFinishOrder2 = CS$<>8__locals3.topPlayerFinishOrder;
			int num3 = finishOrder2 - topPlayerFinishOrder2;
			return num3 == 0;
		};
		HorseData horseData2 = Enumerable.FirstOrDefault(source2, (Func<, >)(object)predicate);
		<PlayerTeamTopFinishOrderHorse>k__BackingField = horseData2;
	}

	private void DecidePlayerHorseIndexByFinishOrder()
	{
		//IL_0067: Expected Obj, but got I4
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected Obj, but got Unknown
		//IL_011c: Expected I4, but got I8
		bool raceDynamicCameraSaveDataSetting = RaceUtil.GetRaceDynamicCameraSaveDataSetting();
		TempData instance = Singleton<TempData>._instance;
		RaceTempData raceData = instance.RaceData;
		int num = raceData.<OverrideDynamicCameraTargetPlayerIndex>k__BackingField;
		int num2 = num + 1;
		bool flag = num2 == 0;
		bool flag2 = !raceDynamicCameraSaveDataSetting;
		object obj = flag | flag2;
		object obj2 = obj & 1;
		if (obj2 == null)
		{
			TempData instance2 = Singleton<TempData>._instance;
			RaceTempData raceData2 = instance2.RaceData;
			int num3 = raceData2.<OverrideDynamicCameraTargetPlayerIndex>k__BackingField;
			<OverridePlayerHorseIndex>k__BackingField = num3;
			TempData instance3 = Singleton<TempData>._instance;
			RaceTempData raceData3 = instance3.RaceData;
			raceData3.<OverrideDynamicCameraTargetPlayerIndex>k__BackingField = -1;
			int playerHorseIndex = _playerHorseIndex;
			if (playerHorseIndex + 1 != 0)
			{
				return;
			}
		}
		HorseData[] source = <RaceHorse>k__BackingField;
		Func<, > func = <>c.static_38;
		if (func == null)
		{
			<>c CS$<>8__locals0 = <>c.<>9;
			func = (Func<, >)(object)(<>c.static_38 = (global::HorseData h) => ((HorseData)(object)h).get_IsMyData());
		}
		HorseData horseData = Enumerable.FirstOrDefault(source, func);
		if (horseData == null)
		{
			HorseData[] source2 = <RaceHorse>k__BackingField;
			Func<, > func2 = <>c.static_40;
			if (func2 == null)
			{
				<>c CS$<>8__locals1 = <>c.<>9;
				func2 = (Func<, >)(object)(<>c.static_40 = (global::HorseData h) => ((HorseData)(object)h).get_IsUser());
			}
			horseData = Enumerable.FirstOrDefault(source2, func2);
			if (horseData == null)
			{
				goto IL_0519;
			}
		}
		int horseIndex = horseData.horseIndex;
		_playerHorseIndex = horseIndex;
		goto IL_0519;
		IL_0519:
		if (!<IsExistPlayerRace>k__BackingField)
		{
			int[] array = <HorseIndexByFinishOrder>k__BackingField;
			int playerHorseIndex2 = array[0];
			_playerHorseIndex = playerHorseIndex2;
		}
		RaceType raceType = <RaceType>k__BackingField;
		Func<HorseData, bool> predicate;
		IEnumerable<HorseData> source3;
		if (raceType == (RaceType)8)
		{
			RoomRaceType playingRaceType = RoomMatchUtil.GetPlayingRaceType();
			if (playingRaceType == RoomRaceType.Audience)
			{
				<>c__DisplayClass372_0 CS$<>8__locals5 = new <>c__DisplayClass372_0();
				int currentRaceMyTeamId = RoomMatchUtil.GetCurrentRaceMyTeamId();
				CS$<>8__locals5.myTeamId = currentRaceMyTeamId;
				HorseData[] array2 = <RaceHorse>k__BackingField;
				Func<HorseData, bool> func3 = (HorseData x) =>
				{
					if (x.get_IsTeamAce())
					{
						int teamId = x.get_TeamId();
						int myTeamId = CS$<>8__locals5.myTeamId;
						int num6 = teamId - myTeamId;
						return num6 == 0;
					}
					return false;
				};
				predicate = func3;
				source3 = array2;
				goto IL_05de;
			}
			raceType = <RaceType>k__BackingField;
		}
		int playerHorseIndex3;
		if (raceType != (RaceType)11)
		{
			if (raceType != (RaceType)9)
			{
				if (!<IsMultiplePlayerRace>k__BackingField)
				{
					return;
				}
				int num4 = <OverridePlayerHorseIndex>k__BackingField;
				if (num4 + 1 != 0)
				{
					return;
				}
				HorseData[] array3 = <RaceHorse>k__BackingField;
				Func<HorseData, bool> func4 = <>c.static_48;
				if (func4 == null)
				{
					<>c CS$<>8__locals4 = <>c.<>9;
					func4 = (<>c.static_48 = (global::HorseData h) => ((HorseData)(object)h).get_IsTeamAce() && ((HorseData)(object)h).get_IsUser());
				}
				predicate = func4;
				source3 = array3;
				goto IL_05de;
			}
			TempData instance4 = Singleton<TempData>._instance;
			PracticeRaceTempData practiceRaceData = instance4.PracticeRaceData;
			List<int> list = practiceRaceData.<RaceMainHorseIndexList>k__BackingField;
			int size = list._size;
			if (size < 1)
			{
				return;
			}
			TempData instance5 = Singleton<TempData>._instance;
			PracticeRaceTempData practiceRaceData2 = instance5.PracticeRaceData;
			List<int> source4 = practiceRaceData2.<RaceMainHorseIndexList>k__BackingField;
			playerHorseIndex3 = Enumerable.First((IEnumerable<int>)source4);
		}
		else
		{
			int num5 = <OverridePlayerHorseIndex>k__BackingField;
			HorseData[] horseDataArray = <RaceHorse>k__BackingField;
			if (num5 + 1 == 0)
			{
				num5 = _playerHorseIndex;
			}
			playerHorseIndex3 = RaceUtil.GetTeamBuildingCaptainHorseIndex(horseDataArray, num5);
		}
		_playerHorseIndex = playerHorseIndex3;
		return;
		IL_05de:
		HorseData horseData2 = Enumerable.FirstOrDefault(source3, (Func<, >)(object)predicate);
		if (horseData2 != null)
		{
			int horseIndex2 = horseData2.horseIndex;
			_playerHorseIndex = horseIndex2;
		}
	}

	[SpecialName]
	public int[] get_HorseIndexByFinishOrder()
	{
		return <HorseIndexByFinishOrder>k__BackingField;
	}

	[SpecialName]
	public void set_HorseIndexByFinishOrder(int[] value)
	{
		<HorseIndexByFinishOrder>k__BackingField = value;
	}

	[SpecialName]
	public int[] get_HorseIndexByPopularity()
	{
		return <HorseIndexByPopularity>k__BackingField;
	}

	[SpecialName]
	public void set_HorseIndexByPopularity(int[] value)
	{
		<HorseIndexByPopularity>k__BackingField = value;
	}

	public void InitBaseSpeed(RaceParamDefine paramDefine)
	{
		RaceCourseSet raceCourseSet = <RaceCourseSet>k__BackingField;
		int runUp = raceCourseSet.RunUp;
		int distance = raceCourseSet.Distance;
		float raceBaseSpeedBaseSpeed = paramDefine.raceBaseSpeedBaseSpeed;
		float raceBaseSpeedBaseDistance = paramDefine.raceBaseSpeedBaseDistance;
		float raceBaseSpeedDistanceRate = paramDefine.raceBaseSpeedDistanceRate;
		int num = distance + runUp;
		float num2 = num;
		float num3 = num2 - raceBaseSpeedBaseDistance;
		float num4 = num3 / raceBaseSpeedDistanceRate;
		float baseSpeed = raceBaseSpeedBaseSpeed - num4;
		_baseSpeed = baseSpeed;
	}

	private float GetBaseSpeed(float courseDistance, RaceParamDefine paramDefine)
	{
		float raceBaseSpeedBaseDistance = paramDefine.raceBaseSpeedBaseDistance;
		float raceBaseSpeedDistanceRate = paramDefine.raceBaseSpeedDistanceRate;
		float raceBaseSpeedBaseSpeed = paramDefine.raceBaseSpeedBaseSpeed;
		float num = courseDistance - raceBaseSpeedBaseDistance;
		float num2 = num / raceBaseSpeedDistanceRate;
		float num3 = raceBaseSpeedBaseSpeed - num2;
		return 0f;
	}

	public unsafe void InitBorderTime(RaceParamDefine paramDefine)
	{
		//IL_0017: Expected F4, but got I4
		//IL_0175: Expected F4, but got I4
		int endDis = default;
		((float*)(&endDis))->m_value = 0f;
		float endDis2 = 0f;
		RacePhaseCalculator phaseCalculator = _phaseCalculator;
		SpeedParam speed = paramDefine.Speed;
		RaceGlobalParam global = paramDefine.Global;
		phaseCalculator.GetPhaseDistance(HorsePhase.End, out var startDis, out endDis2);
		RacePhaseCalculator phaseCalculator2 = _phaseCalculator;
		phaseCalculator2.GetPhaseDistance(HorsePhase.Last, out endDis2, out *(float*)(&endDis));
		RaceCourseSet raceCourseSet = <RaceCourseSet>k__BackingField;
		int distance = raceCourseSet.Distance;
		float raceBaseSpeedBaseSpeed = paramDefine.raceBaseSpeedBaseSpeed;
		float raceBaseSpeedBaseDistance = paramDefine.raceBaseSpeedBaseDistance;
		float raceBaseSpeedDistanceRate = paramDefine.raceBaseSpeedDistanceRate;
		float endAfterPhaseDistance = (float)endDis - startDis;
		float num = distance;
		float expectLastSpurtSpeed = speed.ExpectLastSpurtSpeed;
		float num2 = num - raceBaseSpeedBaseDistance;
		float num3 = num2 / raceBaseSpeedDistanceRate;
		float baseSpeed = raceBaseSpeedBaseSpeed - num3;
		float num4 = (<BorderTimeScaled>k__BackingField = RaceBorderTimeCalculator.CalcBorderTime(distance, endAfterPhaseDistance, baseSpeed, expectLastSpurtSpeed));
		float finishTimeCoef = global.FinishTimeCoef;
		float num5 = num4 * finishTimeCoef;
		<BorderTimeScaled>k__BackingField = num5;
		((float*)(&endDis))->m_value = endDis;
	}

	public static RaceBibColor GetBibColorMaster(int raceId, int grade)
	{
		//IL_0258: Expected I4, but got I8
		//IL_024b: Expected I4, but got I8
		//IL_0123: Expected I8, but got I4
		//IL_0183: Expected I8, but got I4
		//IL_0114: Expected I8, but got I4
		//IL_01e2: Expected I8, but got I4
		//IL_0174: Expected I8, but got I4
		//IL_01d3: Expected I8, but got I4
		MasterDataManager instance = Singleton<MasterDataManager>._instance;
		MasterRaceBibColor masterRaceBibColor = instance.<masterRaceBibColor>k__BackingField;
		Dictionary<ulong, RaceBibColor> dictionary = masterRaceBibColor.get_dictionary();
		global::ValueCollection<ulong, RaceBibColor> values = dictionary.get_Values();
		List<RaceBibColor> list = Enumerable.ToList((IEnumerable<RaceBibColor>)(object)values);
		int size = list._size;
		long num;
		long num2;
		long num3;
		int num9;
		if (size >= 1)
		{
			num = 4294967295L;
			num2 = 4294967295L;
			num3 = 4294967295L;
			int num4 = 1;
			int num5 = 0;
			bool flag;
			bool flag2;
			do
			{
				if ((num4 & 1) != 0)
				{
					RaceBibColor raceBibColor = list.get_Item(num5);
					int raceId2 = raceBibColor.RaceId;
					num = ((raceId2 != raceId) ? (-1) : num5);
				}
				long num6 = num3 + 1;
				if (num6 == 0)
				{
					RaceBibColor raceBibColor2 = list.get_Item(num5);
					num3 = ((raceBibColor2.Grade != 0) ? (-1) : num5);
				}
				long num7 = num2 + 1;
				if (num7 == 0)
				{
					RaceBibColor raceBibColor3 = list.get_Item(num5);
					int grade2 = raceBibColor3.Grade;
					num2 = ((grade2 != grade) ? (-1) : num5);
				}
				int size2 = list._size;
				num5++;
				long num8 = num + 1;
				flag = num8 == 0;
				flag2 = num5 < size2;
				num4 = (flag ? 1 : 0);
			}
			while (flag2);
			num9 = (flag ? 1 : 0);
		}
		else
		{
			num = 4294967295L;
			num2 = 4294967295L;
			num3 = 4294967295L;
			num9 = 1;
		}
		long num10 = num2 + 1;
		long num11 = ((num10 != 0) ? num2 : num3);
		int num12 = (int)((num9 == 0) ? num : num11);
		if (num12 + 1 != 0)
		{
			return list.get_Item(num12);
		}
		return new RaceBibColor(0, 0, 0, 0);
	}

	public int GetPlayerHorseNum()
	{
		HorseData[] array = <RaceHorse>k__BackingField;
		int num;
		if (array != null)
		{
			long viewerId = Certification.get_ViewerId();
			HorseData[] array2 = <RaceHorse>k__BackingField;
			num = 0;
			int num2 = 0;
			while (true)
			{
				int num3 = array2.Length;
				if (num2 >= num3)
				{
					break;
				}
				HorseData horseData = array2[num2];
				if (horseData != null)
				{
					RaceType raceType = <RaceType>k__BackingField;
					if (raceType == (RaceType)16)
					{
						bool isUser = horseData.get_IsUser();
						num += (isUser ? 1 : 0);
					}
					else
					{
						long viewerId2 = horseData.get_ViewerId();
						if (viewerId2 == viewerId)
						{
							num++;
						}
					}
				}
				array2 = <RaceHorse>k__BackingField;
				num2++;
			}
		}
		else
		{
			num = 0;
		}
		return num;
	}

	public HorseData GetPlayerHorseByIndex(int index)
	{
		//IL_00e5: Expected I8, but got I4
		HorseData[] array = <RaceHorse>k__BackingField;
		HorseData horseData;
		if (array != null)
		{
			long viewerId = Certification.get_ViewerId();
			HorseData[] array2 = <RaceHorse>k__BackingField;
			int num = 0;
			int num2 = 0;
			while (true)
			{
				int num3 = array2.Length;
				if (num2 >= num3)
				{
					break;
				}
				horseData = array2[num2];
				if (horseData == null)
				{
					goto IL_0160;
				}
				RaceType raceType = <RaceType>k__BackingField;
				if (raceType == (RaceType)16)
				{
					bool isUser = horseData.get_IsUser();
					bool flag = !isUser;
					bool flag2 = !flag;
					long num4 = (isUser ? 1 : 0);
					if (!flag2)
					{
						goto IL_0160;
					}
				}
				else
				{
					long num4 = horseData.get_ViewerId();
					if (num4 != viewerId)
					{
						goto IL_0160;
					}
				}
				if (num != index)
				{
					num++;
					goto IL_0160;
				}
				goto IL_017d;
				IL_0160:
				array2 = <RaceHorse>k__BackingField;
				num2++;
			}
		}
		horseData = null;
		goto IL_017d;
		IL_017d:
		return horseData;
	}

	public void SetOverridePlayerHorseIndex(int playerHorseIndex)
	{
		HorseData[] horseDataArray = <RaceHorse>k__BackingField;
		<OverridePlayerHorseIndex>k__BackingField = playerHorseIndex;
		InitPlayerHorse(horseDataArray);
		SaveDataManager instance = MonoSingleton<SaveDataManager>.get_Instance();
		ApplicationSettingSaveLoader applicationSettingSaveLoder = instance._applicationSettingSaveLoder;
		bool isTryRaceDynamicCamera = applicationSettingSaveLoder.get_IsTryRaceDynamicCamera();
		RaceType raceType = <RaceType>k__BackingField;
		bool flag = RaceUtil.IsEnableDynamicRaceType(raceType);
		int playerHorseIndex2;
		if (isTryRaceDynamicCamera && flag)
		{
			RaceSimulateData raceSimulateData = <SimData>k__BackingField;
			if (raceSimulateData == null)
			{
				return;
			}
			playerHorseIndex2 = _playerHorseIndex;
			if (playerHorseIndex2 + 1 == 0)
			{
				return;
			}
			int[] array = <HorseIndexByPopularity>k__BackingField;
			if (array == null)
			{
				return;
			}
		}
		else
		{
			playerHorseIndex2 = _playerHorseIndex;
			if (playerHorseIndex2 + 1 == 0)
			{
				return;
			}
		}
		int num = <OverridePlayerHorseIndex>k__BackingField;
		HorseData[] raceHorses = <RaceHorse>k__BackingField;
		int playerHorseIndex3 = ((num + 1 != 0) ? num : playerHorseIndex2);
		RaceUtil.CalcGateInPopularity(raceHorses, playerHorseIndex3);
		<IsGateInPopularityInitialized>k__BackingField = true;
	}

	public void ResetOverridePlayerHorseIndex()
	{
		//IL_0019: Expected I4, but got I8
		HorseData[] horseDataArray = <RaceHorse>k__BackingField;
		<OverridePlayerHorseIndex>k__BackingField = -1;
		InitPlayerHorse(horseDataArray);
	}

	public void SetRaceNo(int raceNo)
	{
		<RaceNo>k__BackingField = raceNo;
	}

	internal static bool <CreateHorseNumberArray>g__IsIgnoreHorseNumber|347_0(int targetHorseNumber, ref <>c__DisplayClass347_0 P_1)
	{
		int[] ignoreHorseNumberArray = P_1.ignoreHorseNumberArray;
		int num = ignoreHorseNumberArray.Length;
		int num2;
		if (num >= 1)
		{
			num2 = 0;
			do
			{
				int num3 = ignoreHorseNumberArray[num2];
				if (num3 == targetHorseNumber)
				{
					break;
				}
				num2++;
			}
			while (num != num2);
		}
		else
		{
			num2 = 0;
		}
		int num4 = num2 - num;
		bool flag = num4 < 0;
		int num5 = num2 ^ num;
		int num6 = num2 ^ num4;
		int num7 = num5 & num6;
		bool flag2 = num7 < 0;
		bool flag3 = flag == flag2;
		return !flag3;
	}
}

using System;
using System.Collections.Generic;
using System.Linq;
using Gallop;

public struct BuildParam
{
	public int raceInstanceId;

	public RaceHorseData[] raceHorseDataList;

	public int randomSeed;

	public int RaceTrackVariationId;

	public RaceType raceType;

	public BgSeason season;

	public Weather weather;

	public SubWeather subWeather;

	public GroundCondition groundCondition;

	public int OverWrittenRaceHorseNum;

	public int[] IgnoreHorseNumberArray;

	public string simDataBase64;

	public int raceProgramId;

	public int OpponentEvaluate;

	public int SelfEvaluate;

	public int SupportCardScoreBonus;

	public int ScoreCalcTeamId;

	public Difficulty RaceDifficulty;

	public int SpRuleDataId;

	public RaceGimmickType MainStoryRaceGimmickType;

	public bool IsMainStoryRaceMatchGimmick;

	public uint UnlockFlags;

	public ITrainedCharaDataAccessor trainedCharaDataAccessor;

	public BuildParam(int raceInstanceId, RaceHorseData[] raceHorseDataList, int randomSeed, RaceType raceType, BgSeason season, Weather weather, GroundCondition groundCondition, string simDataBase64, int raceProgramId, int opponentEvaluate, int scoreCalcTeamId, ITrainedCharaDataAccessor trainedCharaDataAccessor, int supportCardScoreBonus, int selfEvaluate, Difficulty raceDifficulty, int spRuleDataId, RaceGimmickType gimmickType, bool isMainStoryRaceMatchGimmick, uint unlockFlags, SubWeather subWeather)
	{
		BuildParam buildParam = default;
		buildParam.weather = (Weather)weather;
		buildParam.subWeather = subWeather;
		buildParam.IgnoreHorseNumberArray = null;
		buildParam.simDataBase64 = simDataBase64;
		buildParam.raceInstanceId = raceInstanceId;
		buildParam.raceHorseDataList = raceHorseDataList;
		buildParam.randomSeed = randomSeed;
		buildParam.RaceTrackVariationId = 0;
		buildParam.raceType = (RaceType)raceType;
		buildParam.season = season;
		buildParam.groundCondition = (GroundCondition)groundCondition;
		buildParam.OverWrittenRaceHorseNum = 0;
		buildParam.raceProgramId = raceProgramId;
		buildParam.OpponentEvaluate = opponentEvaluate;
		buildParam.SelfEvaluate = selfEvaluate;
		buildParam.SupportCardScoreBonus = supportCardScoreBonus;
		buildParam.trainedCharaDataAccessor = trainedCharaDataAccessor;
		buildParam.ScoreCalcTeamId = scoreCalcTeamId;
		buildParam.RaceDifficulty = raceDifficulty;
		buildParam.SpRuleDataId = spRuleDataId;
		buildParam.MainStoryRaceGimmickType = gimmickType;
		buildParam.IsMainStoryRaceMatchGimmick = isMainStoryRaceMatchGimmick;
		buildParam.UnlockFlags = unlockFlags;
	}

	public BuildParam(RaceResultInfo raceResultInfo, RaceType raceType)
	{
		//IL_00cf: Expected I4, but got I8
		//IL_00ea: Expected I4, but got Obj
		//IL_0111: Expected I4, but got Obj
		//IL_0136: Expected Obj, but got I4
		TeamBuildingScoutPointInfo teamBuildingScoutPointInfo = raceResultInfo.<AddScoutPtInfo>k__BackingField;
		List<ResponseItem> list = raceResultInfo.<BasicRewardList>k__BackingField;
		List<ResponseItem> list2 = raceResultInfo.<TotalWinRewardList>k__BackingField;
		bool flag = raceResultInfo.<IsItemNumLimit>k__BackingField;
		int num = raceResultInfo.<BeforeBestMyTeamScore>k__BackingField;
		int num2 = raceResultInfo.<AfterBestMyTeamScore>k__BackingField;
		BuildParam buildParam = default;
		buildParam.RaceTrackVariationId = 0;
		buildParam.raceType = (RaceType)raceType;
		buildParam.groundCondition = (flag ? GroundCondition.Good : ((GroundCondition)0));
		buildParam.OverWrittenRaceHorseNum = 0;
		buildParam.trainedCharaDataAccessor = null;
		buildParam.raceProgramId = 0;
		buildParam.SelfEvaluate = 0;
		buildParam.UnlockFlags = 0u;
		buildParam.ScoreCalcTeamId = 0;
		buildParam.SpRuleDataId = 0;
		buildParam.raceInstanceId = (int)teamBuildingScoutPointInfo;
		buildParam.raceHorseDataList = (RaceHorseData[])(object)list;
		buildParam.randomSeed = num;
		buildParam.season = (BgSeason)list2;
		buildParam.subWeather = SubWeather.None;
		buildParam.IgnoreHorseNumberArray = null;
		buildParam.simDataBase64 = (string)num2;
		buildParam.IsMainStoryRaceMatchGimmick = false;
	}

	public BuildParam(RaceSerializedParam serializedParam, RaceType raceType)
	{
		//IL_00d6: Expected I4, but got I8
		int race_instance_id = serializedParam.race_instance_id;
		BuildParam buildParam = default;
		buildParam.raceInstanceId = race_instance_id;
		RaceSerializedHorseParam[] race_horse_data = serializedParam.race_horse_data;
		Func<RaceSerializedHorseParam, RaceHorseData> func = <>c.static_8;
		if (func == null)
		{
			<>c CS$<>8__locals0 = <>c.<>9;
			func = (<>c.static_8 = (RaceSerializedHorseParam h) => h.ToRaceHorseData());
		}
		IEnumerable<RaceSerializedHorseParam> source = Enumerable.Select(race_horse_data, func);
		RaceHorseData[] array = Enumerable.ToArray((IEnumerable<RaceHorseData>)source);
		buildParam.raceHorseDataList = array;
		int random_seed = serializedParam.random_seed;
		int num = buildParam.raceInstanceId;
		buildParam.raceType = (RaceType)raceType;
		buildParam.randomSeed = random_seed;
		BgSeason bgSeason = RaceUtil.GetSeason(num);
		buildParam.season = bgSeason;
		Weather weather = serializedParam.weather;
		buildParam.weather = weather;
		buildParam.subWeather = SubWeather.None;
		GroundCondition ground_condition = serializedParam.ground_condition;
		buildParam.groundCondition = ground_condition;
		int[] ignore_horse_number_array = serializedParam.ignore_horse_number_array;
		buildParam.IgnoreHorseNumberArray = ignore_horse_number_array;
		string race_scenario = serializedParam.race_scenario;
		buildParam.trainedCharaDataAccessor = null;
		buildParam.SelfEvaluate = 0;
		buildParam.ScoreCalcTeamId = 0;
		buildParam.UnlockFlags = 0u;
		buildParam.SpRuleDataId = 0;
		buildParam.simDataBase64 = race_scenario;
		buildParam.raceProgramId = 0;
		buildParam.IsMainStoryRaceMatchGimmick = false;
		if (raceType == (RaceType)3)
		{
			BgSeason bgSeason2 = serializedParam.season;
			if (bgSeason2 != BgSeason.None && bgSeason2 <= BgSeason.CherryBlossom)
			{
				buildParam.season = bgSeason2;
			}
		}
	}
}

using System.Runtime.CompilerServices;
using Gallop;

public class LoadRaceInfo
{
	private int <RaceInstanceId>k__BackingField;

	public int StoryRaceId;

	private int <SingleRaceProgramId>k__BackingField;

	private RaceHorseData[] <SortedRaceHorseDataArray>k__BackingField;

	private int <OverWrittenRaceHorseNum>k__BackingField;

	private int[] <IgnoreHorseNumberArray>k__BackingField;

	private int <RandomSeed>k__BackingField;

	private int <RaceTrackVariationId>k__BackingField;

	private RaceType <RaceType>k__BackingField;

	private BgSeason <Season>k__BackingField;

	private Weather <Weather>k__BackingField;

	private SubWeather <SubWeather>k__BackingField;

	private GroundCondition <GroundCondition>k__BackingField;

	private string <SimDataBase64>k__BackingField;

	private int <OpponentEvaluate>k__BackingField;

	private int <SelfEvaluate>k__BackingField;

	private int <SupportCardScoreBonus>k__BackingField;

	private int <ScoreCalcTeamId>k__BackingField;

	private Difficulty <RaceDifficulty>k__BackingField;

	private int <SpRuleDataId>k__BackingField;

	private RaceGimmickType <MainStoryRaceGimmickType>k__BackingField;

	private bool <IsMainStoryRaceMatchGimmick>k__BackingField;

	private uint <UnlockFlags>k__BackingField;

	private ITrainedCharaDataAccessor <TrainedCharaDataAccessor>k__BackingField;

	[SpecialName]
	public extern int get_RaceInstanceId();

	[SpecialName]
	private extern void set_RaceInstanceId(int value);

	[SpecialName]
	public extern int get_SingleRaceProgramId();

	[SpecialName]
	private extern void set_SingleRaceProgramId(int value);

	[SpecialName]
	public extern RaceHorseData[] get_SortedRaceHorseDataArray();

	[SpecialName]
	private extern void set_SortedRaceHorseDataArray(RaceHorseData[] value);

	[SpecialName]
	public extern int get_OverWrittenRaceHorseNum();

	[SpecialName]
	private extern void set_OverWrittenRaceHorseNum(int value);

	[SpecialName]
	public extern int[] get_IgnoreHorseNumberArray();

	[SpecialName]
	private extern void set_IgnoreHorseNumberArray(int[] value);

	[SpecialName]
	public extern int get_RandomSeed();

	[SpecialName]
	private extern void set_RandomSeed(int value);

	[SpecialName]
	public extern int get_RaceTrackVariationId();

	[SpecialName]
	private extern void set_RaceTrackVariationId(int value);

	[SpecialName]
	public extern RaceType get_RaceType();

	[SpecialName]
	private extern void set_RaceType(RaceType value);

	[SpecialName]
	public extern BgSeason get_Season();

	[SpecialName]
	private extern void set_Season(BgSeason value);

	[SpecialName]
	public extern Weather get_Weather();

	[SpecialName]
	private extern void set_Weather(Weather value);

	[SpecialName]
	public extern SubWeather get_SubWeather();

	[SpecialName]
	private extern void set_SubWeather(SubWeather value);

	[SpecialName]
	public extern GroundCondition get_GroundCondition();

	[SpecialName]
	private extern void set_GroundCondition(GroundCondition value);

	[SpecialName]
	public extern string get_SimDataBase64();

	[SpecialName]
	private extern void set_SimDataBase64(string value);

	[SpecialName]
	public extern int get_OpponentEvaluate();

	[SpecialName]
	private extern void set_OpponentEvaluate(int value);

	[SpecialName]
	public extern int get_SelfEvaluate();

	[SpecialName]
	private extern void set_SelfEvaluate(int value);

	[SpecialName]
	public extern int get_SupportCardScoreBonus();

	[SpecialName]
	public extern void set_SupportCardScoreBonus(int value);

	[SpecialName]
	public extern int get_ScoreCalcTeamId();

	[SpecialName]
	private extern void set_ScoreCalcTeamId(int value);

	[SpecialName]
	public extern Difficulty get_RaceDifficulty();

	[SpecialName]
	public extern void set_RaceDifficulty(Difficulty value);

	[SpecialName]
	public extern int get_SpRuleDataId();

	[SpecialName]
	public extern void set_SpRuleDataId(int value);

	[SpecialName]
	public extern RaceGimmickType get_MainStoryRaceGimmickType();

	[SpecialName]
	private extern void set_MainStoryRaceGimmickType(RaceGimmickType value);

	[SpecialName]
	public extern bool get_IsMainStoryRaceMatchGimmick();

	[SpecialName]
	private extern void set_IsMainStoryRaceMatchGimmick(bool value);

	[SpecialName]
	public extern uint get_UnlockFlags();

	[SpecialName]
	public extern void set_UnlockFlags(uint value);

	[SpecialName]
	public extern ITrainedCharaDataAccessor get_TrainedCharaDataAccessor();

	[SpecialName]
	private extern void set_TrainedCharaDataAccessor(ITrainedCharaDataAccessor value);

	public extern LoadRaceInfo(ref BuildParam buildParam);

	private extern void Init(int raceInstanceId, RaceHorseData[] raceHorseDataList, int randomSeed, int raceTrackVariationId, RaceType raceType, BgSeason season, Weather weather, SubWeather subWeather, GroundCondition groundCondition, int overWrittenRaceHorseNum, int[] ignoreHorseNumberArray, string simDataBase64, int raceProgramId, int opponentEvaluate, int supportCardScoreBonus, int scoreCalcTeamId, ITrainedCharaDataAccessor trainedCharaDataAccessor, int selfEvaluate, Difficulty raceDifficulty, int spRuleDataId, RaceGimmickType gimmickType, bool isMainStoryRaceMatchGimmick, uint unlockFlags);
}

