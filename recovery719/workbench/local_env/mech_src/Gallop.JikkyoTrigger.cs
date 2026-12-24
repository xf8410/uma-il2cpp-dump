public class JikkyoTrigger
{
	private const float HORSE_LANE_SIZE = 0.055f;

	private const float HORSE_LENGTH_DISTANCE_HALF = 1.25f;

	private const float FLOAT_SCALE = 10000f;

	private const int PARAM_VALUE_SCALE = 100;

	private const int SINGLE_MODE_FREE_RANK_NULL = -1;

	private readonly JikkyoControllerBase _jikkyo;

	private IHorseRaceInfo _curHorseInfo;

	private IHorseRaceInfo _paddockHorseInfo;

	private Dictionary<Command, (Func<RaceJikkyoTriggerElementCache, bool>, Func<bool>)> _commandFuncDic;

	private int _curTimeSec;

	private int[] _prevOrder;

	private FrameData[] _frameDataList;

	private List<IHorseRaceInfo> _tmpHorseList;

	private const int AfterCheckTriggerSize = 128;

	private List<RaceJikkyoTriggerElementCache> _afterCheckTrigger;

	private IHorseRaceInfo[] _targetHorsesFinishRankTop3;

	private int _nextOrderHorseIndex;

	private bool[] _nextOrderCheckList;

	private int[] _interruptOrderHorseIndexList;

	private int[] _prevInterruptOrderHorseIndexList;

	private int _interruptOrderIndex;

	private int _lastCalledHorseIndex;

	private IHorseRaceInfo _pickupHorseInfo;

	private int[] _paramSpeedRankPerList;

	private int[] _paramStaminaRankPerList;

	private int[] _paramPowerRankPerList;

	private int[] _paramGutsRankPerList;

	private int[] _paramWizRankPerList;

	private int[] _mainParamRankPerList;

	private int[] _temptationCountList;

	private bool[] _isTemptationList;

	private int _lastCheckedTemptationHorseIndex;

	private int _lastCalledTemptationHorseIndex;

	private int[] _staminaZeroRestDistanceList;

	private float _winnerStandFirstTime;

	private int[][] _positioningRange;

	private int[] _winRaceGroup1RaceInstanceIdArray;

	private Dictionary<int, int> _singleModeWinCountGIDic;

	private Dictionary<Grade, int> _singleModeWinCountGradeDic;

	private Dictionary<Grade, int> _singleModeEntryCountGradeDic;

	private int _singleModeWinCount;

	private List<SingleModeRaceResultDesc> _singleModeRaceResultList;

	private Dictionary<int, int> _singleModeEntryCountRaceTrackIdDic;

	private List<int> _teamMemberActivateSkillIdList;

	private List<int> _japaneseHorseIndexList;

	private int[] _singleModeFreePlayerRankArray;

	private SingleModeFreePointInfo[][] _singleModeFreeTotalWinPointArrayArray;

	private SingleModeFreePointInfo[][] _singleModeFreeTotalWinPointDscArrayArray;

	private int[] _singleModeArcResolvedDebufflIdArray;

	private Dictionary<int, int> _singleModeArcPotentialDataDict;

	private Dictionary<ScenarioAdditionalDataType, ScenarioData> _cachedScenarioDataDict;

	private RaceInfo _raceInfo;

	private IRaceHorseAccessor _horseAccessor;

	private IRaceTimeAccessor _timeAccessor;

	private IRaceCourseAttributeAccessor _courseAttributeAccessor;

	public extern JikkyoTrigger(JikkyoControllerBase jikkyo, global::RaceInfo raceInfo, IRaceHorseAccessor horseAccessor, IRaceTimeAccessor timeAccessor, IRaceCourseAttributeAccessor courseAttributeAccessor);

	public extern void Initialize(JikkyoParam jikkyoParam);

	public extern void Release();

	public extern void Update();

	public extern IHorseRaceInfo GetHorse(HorseType horse);

	public extern bool IsJikkyoTriggerOK(RaceJikkyoBaseElementCache jikkyoBase, bool isNoSelect);

	private static extern bool _IsAfterCheckHorseType(HorseType horseType);

	private extern bool _CheckTrigger(RaceJikkyoTriggerElementCache trigger, bool isNoSelect);

	private extern Func<RaceJikkyoTriggerElementCache, bool> _GetCommandFunc(Command cmd);

	private extern void _InitTriggerCmd();

	private static extern bool PreCheck_IsPlayer();

	private static extern bool PreCheck_IsPlayerTeam();

	private static extern Func<RaceJikkyoTriggerElementCache, bool> BaseCommand(Func<RaceJikkyoTriggerElementCache, bool> cmd, Func<bool> preCheck);

	private static extern bool Cmd_Null(RaceJikkyoTriggerElementCache trigger);

	private static extern bool Cmd_None(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_NoPlayer(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Weather(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Course(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_CourseSetId(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Race(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Grade(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Ground(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_GroundCondition(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_CourseDis(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_CourseAround(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Popularity(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Order(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_BackOrder(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_OrderRate(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_CharaID(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_ClothType(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_JikkyouMode(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Lane(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_LaneFromLaneMax(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_LaneDistance(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_LaneDiff(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Length(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_RunStyle(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_GoodStart(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_BadStart(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_TopMember(RaceJikkyoTriggerElementCache trigger);

	private extern float GetFirstHorseDistance();

	private extern bool Cmd_BagunLen(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_RankChange(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_TimeSpeedChange(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_TimeRankChange(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Between(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_DistanceApproach(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_DistanceAway(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_FinalRank(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_RankHigher(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Block(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_BlockMotion(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_NonTemptationTime(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_LastCorner(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_HPRate(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_TopGroupExist(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Event_Distance(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Event_Corner(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Event_Param(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_RaceIdRange(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_LastSpurt(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Skill(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_SkillReceived(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_SkillExtension(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_HorseNum(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_GroundChange(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_DistanceToLastCorner(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_SkillCutinPrev(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Distance(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_NpcType(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Temptation(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_LastBaseId(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_LastTriggerId(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_LastCalledJikkyoMode(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_RelativeSpeed(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_OrderOneAfterAnother(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_InterruptOrderChange(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_FinishLength(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_ParamSpeedRank(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_ParamStaminaRank(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_ParamPowerRank(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_ParamGutsRank(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_ParamWizRank(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_PlayerTemptation(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_SkillActivate(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_StaminaZeroDistance(RaceJikkyoTriggerElementCache trigger);

	private static extern bool Cmd_JikkyouActorId(RaceJikkyoTriggerElementCache trigger);

	private static extern bool Cmd_CommentActorId(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_MainParamRank(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_StaminaZeroHorseNum(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_RelativeSpeedHorseNum(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Positioning(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_CompareDistance(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_HomeStraight(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_BackStraight(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Event_Straight(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_WinnerStandFirstTime(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_UpdateCurHorse(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Time(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_SingleModeDegreeType(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_WinSaddle(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Undefeated(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_WinRace(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_WinRaceClass(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_NotWinRaceGroup1(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_RaceGroup(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_RaceType(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_TeamStadiumPromotionType(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_TeamStadiumCurrentRound(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_TeamStadiumRoundResult(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_TeamStadiumWinCount(RaceJikkyoTriggerElementCache trigger);

	private extern int CountTeamStadiumWinCount(int round);

	private extern bool Cmd_TeamStadiumScoreRecord(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_SingleModeTeamRaceCurrentRound(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_SingleModeTeamRaceRoundResult(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_SingleModeTeamRaceWinCount(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_SingleModeTeamRaceBossBattle(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_SingleModeTeamRaceHonor(RaceJikkyoTriggerElementCache trigger);

	private extern int GetSingleModeTeamRaceBestFinishOrder(int round);

	private extern int CountSingleModeTeamRaceWinCount(int round);

	public static extern bool IsSingleModeScenarioFree();

	private static extern RaceHistoryInfo GetTSCPlayerResult(int round);

	private static extern int GetTSCPlayerWinPoint(int round);

	private static extern int GetTSCPlayerTotalWinPoint(int round);

	private static extern global::SingleModeTwikleRaceNpcResult GetTSCNPCResult(int round);

	private static extern SingleModeFreePointInfo[] GetTSCNPCTotalWinPoint(int round);

	private extern void InitSingleModeFree();

	private extern bool Cmd_SingleModeFreeRaceResult(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_SingleModeFreeTopPointDiff(RaceJikkyoTriggerElementCache trigger);

	private extern IHorseRaceInfo GetNPCHorse(int npcId);

	private extern bool Cmd_SingleModeFreeTopAndSecondPointDiff(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_SingleModeFreeTotalPointRank(RaceJikkyoTriggerElementCache trigger);

	private static extern bool IsSingleModeScenarioArc();

	private extern void InitSingleModeArc();

	private extern bool Cmd_SingleModeArcResolveDebuff(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_SingleModeArcPotential(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_SingleModeArcIsJapaneseHorse(RaceJikkyoTriggerElementCache trigger);

	private static extern bool IsSingleModeScenarioBreeders();

	private extern bool Cmd_SingleModeBreedersIsAllMemberWin(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_UltimateRaceEventId(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_SingleModeScenarioId(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_SingleModePlayRaceInstanceId(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_SingleModeNpcId(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_PopularityMarkRank(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_PopularityMarkRankTopCount(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_Motivation(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_ProperGround(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_ProperDistance(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_ProperRunningStyle(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_IsJapaneseHorse(RaceJikkyoTriggerElementCache trigger);

	private extern void InitJapaneseHorseList();

	private extern void InitSingleModeRaceResultList();

	private extern void InitSingleModeWinRaceByDegree();

	private extern void InitSingleModeWinCountGIDic();

	private extern void InitSingleModeWinCountGradeDic();

	private extern void InitSingleModeEntryCountGradeDic();

	private extern void InitSingleModeWinCount();

	private extern bool Cmd_SingleModeWinCountGI(RaceJikkyoTriggerElementCache trigger);

	private extern void InitSingleModeEntryCountRaceTrackIdDic();

	private extern bool Cmd_SingleModeNotWinGIRaceCourse(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_CharaIdEntry(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_SingleModeWinCountGrade(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_SingleModeEntryCountGrade(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_SingleModeCourseExp(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_CrowdSoundType(RaceJikkyoTriggerElementCache trigger);

	private extern bool IsDefaultAudienceSettingTrigger(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_AudienceType(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_SingleModeWinCount(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_GroundType(RaceJikkyoTriggerElementCache trigger);

	private static extern bool _CheckHPRate(IHorseRaceInfo info, RaceJikkyoTriggerElementCache trigger);

	private static extern bool _CheckTopGroupExist(IHorseRaceInfo horse1, IHorseRaceInfo horse2, IHorseRaceInfo horse3, int groupBasin, int noGroupBasin);

	private static extern bool CheckSkill(RaceJikkyoTriggerElementCache trigger, ISkillDetail skillDetail);

	private static extern LaneType _GetLaneDiff(IHorseRaceInfo horseFront, IHorseRaceInfo horseBack);

	private extern bool _CheckTimeSpeedCheck(IHorseRaceInfo horseInfo, RaceJikkyoTriggerElementCache trigger, out int absRelSpeed);

	private extern IHorseRaceInfo _CheckTimeSpeedCheckMaxHorse(IHorseRaceInfo[] targetHorses, RaceJikkyoTriggerElementCache trigger);

	private extern bool _CheckTimeRankChange(IHorseRaceInfo horseInfo, RaceJikkyoTriggerElementCache trigger);

	private extern bool _HorseDistanceCheck(RaceJikkyoTriggerElementCache trigger, bool isApproach);

	public extern float CalcChangeDitance(IHorseRaceInfo horse1, IHorseRaceInfo horse2, int time, bool isApproach);

	private extern bool _CheckBlock(RaceJikkyoTriggerElementCache trigger);

	private static extern bool _CheckRelativeSpeed(IHorseRaceInfo horse1, IHorseRaceInfo horse2, RaceJikkyoTriggerElementCache trigger, out int relativeSpeedAbs);

	private extern bool _CheckTemptation(IHorseRaceInfo horse, RaceJikkyoTriggerElementCache trigger);

	private extern void _SetCurHorse(IHorseRaceInfo horse);

	public extern void SetPaddockHorse(IHorseRaceInfo horse);

	private extern IHorseRaceInfo _GetHorse(HorseType horseType);

	private static extern bool _CheckInequality(int num1, int num2, Inequality inequality);

	private static extern bool _CheckInequality(float num1Float, float num2Float, Inequality inequality);

	private static extern bool _IsInequality(Inequality inequality);

	private extern void _InitFrameData();

	private extern void _UpdateFrameData();

	private extern FrameData _GetFrameData(int time);

	private extern float _GetFrameData_InterpolatedDistance(int horseIndex, int time);

	private extern float _GetFrameData_InterpolatedSpeed(int horseIndex, int time);

	public extern void UpdatePrevOrder();

	private extern void _UpdateOrderCheckList();

	private extern int _GetNextOrderHorseIndex();

	public extern void OnStartInterruptOrder();

	public extern void OnEndInterruptOrder();

	public extern void SetCalledNextOrderHorse();

	private extern void _InitParamRankPerList();

	private static extern int[] _CreateParamRankPercentageList(int horseNum, SortItem[] items, Dictionary<int, int> valueCount);

	private extern void _InitTemptationList();

	private extern void _UpdateTemptation();

	public extern void DecideLastCalledTemptationHorse();

	private extern void _InitStaminaZeroRestDistanceList();

	private extern void _InitWinnerStandFirstTime(RaceSimulateReader reader, SortItemFloat[] sortItems);

	private static extern float _SearchWinnerStandFirstTime(float time0, float time1, RaceSimulateReader reader, SortItemFloat[] sortItems, int winnerHorseIndex, int horseNum, int count);

	private extern void _InitPositioningRange();

	private extern bool _IsPositioningSuccess(IHorseRaceInfo horse);

	private extern bool _CheckStraight(float horseDistance, List<CourseStraight> straightList, RaceJikkyoTriggerElementCache trigger);

	private extern void InitTeamMemberActivateSkillIdList(RaceSimulateReader reader);

	public extern void OnStartSituation();

	private extern bool Cmd_HeroesRaceActivateHeroSkill(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_HeroesRaceCurrentRound(RaceJikkyoTriggerElementCache trigger);

	private extern bool Cmd_HeroesRaceFinalRace(RaceJikkyoTriggerElementCache trigger);
}

