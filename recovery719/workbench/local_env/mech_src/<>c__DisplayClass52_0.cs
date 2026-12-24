internal sealed class <>c__DisplayClass52_0
{
	public CourseParamType targetparamType;

	internal bool <CacheSecondBgmControl>b__0(CourseParam e)
	{
		//IL_0029: Expected Obj, but got I4
		CourseParamType paramType = e._paramType;
		CourseParamType courseParamType = targetparamType;
		object obj = paramType - courseParamType;
		return obj == null;
	}
}

internal sealed class <>c__DisplayClass52_0
{
	public SingleModeStoryData storyData;

	public int charaId;

	public extern <>c__DisplayClass52_0();

	internal extern bool <GetMainScenarioForChara>b__0(SingleModeStoryData s);

	internal extern bool <GetMainScenarioForChara>b__1(SingleModeStoryData s);
}

internal sealed class <>c__DisplayClass52_0
{
	public RunRaceDeckData data;

	public extern <>c__DisplayClass52_0();

	internal extern bool <GetPlayerRunRaceDeckDataArray>b__2(RaceHorseData horse);
}

internal sealed class <>c__DisplayClass52_0
{
	public CharacterListUI <>4__this;

	public int index;

	public extern <>c__DisplayClass52_0();

	internal extern bool <FindButtonByIndex>b__0(CharacterButton button);
}

internal sealed class <>c__DisplayClass52_0
{
	public CharacterButtonInfo info;

	public extern <>c__DisplayClass52_0();

	internal extern bool <UpdateCharaButtonFrameOnDetailDialog>b__0(MarkInfo markInfo);
}

internal sealed class <>c__DisplayClass52_0
{
	public FilterMenu filter;

	public extern <>c__DisplayClass52_0();

	internal extern bool <ExecFilter>b__0(int x);
}

internal sealed class <>c__DisplayClass52_0
{
	public bool isEndSingleCutIn;

	public HeroesRaceSkipCutInController <>4__this;

	public extern <>c__DisplayClass52_0();

	internal extern void <AllRoundSkipCoroutine>b__0();

	internal extern bool <AllRoundSkipCoroutine>b__1();

	internal extern bool <AllRoundSkipCoroutine>b__3();
}

internal sealed class <>c__DisplayClass52_0
{
	public AudioPlayback countupPlayback;

	public PartsJobsResultStoryEventPage <>4__this;

	public extern <>c__DisplayClass52_0();

	internal extern void <PlayIn>b__2();
}

internal sealed class <>c__DisplayClass52_0
{
	public ChampionsUserStampInfo stampInfo;

	public extern <>c__DisplayClass52_0();

	internal extern bool <HideResultOldStamp>b__0(Mono.ValueTuple<, > x);

	internal extern bool <HideResultOldStamp>b__1(Mono.ValueTuple<, , , > x);
}

internal sealed class <>c__DisplayClass52_0
{
	private ChampionsLobbyViewController <>4__this;

	public ChampionsRaceHistoryInfo[] raceHistoryInfoArray;

	public extern <>c__DisplayClass52_0();

	internal extern void <PlayAllRaceSkipCutIn>b__0();
}

internal sealed class <>c__DisplayClass52_0
{
	public int id;

	public string name;

	public DialogCommon prevDialog;

	public DialogCommon confirm;

	private Action<> <>9__2;

	public extern <>c__DisplayClass52_0();

	internal extern void <PushDialogApproveScoutWhenJoined>b__1(DialogCommon d);

	internal extern void <PushDialogApproveScoutWhenJoined>b__2(CircleUserApproveScoutResponse res);
}

internal sealed class <>c__DisplayClass52_0
{
	public GenerateSuccessionCharaStartViewController <>4__this;

	private ModelIndex index;

	public bool isHeightDiff;

	public extern <>c__DisplayClass52_0();

	internal extern void <SetupCharacterFromTrainedData>b__0(SingleRaceModelController model);
}

internal sealed class <>c__DisplayClass52_0
{
	public FlashPlayer stampPlayer;

	public string label;

	public extern <>c__DisplayClass52_0();

	internal extern void <SetStampPlayAction>b__0();
}

internal struct <>c__DisplayClass52_0
{
	public StringInfo stringInfo;
}

internal sealed class <>c__DisplayClass52_0
{
	public int jobsRewardId;

	public int cardId;

	public bool isSuccess;

	public extern <>c__DisplayClass52_0();

	internal extern void <AbortExecCoroutine>b__0(JobsAbortResponse response);

	internal extern bool <AbortExecCoroutine>b__1();
}

internal sealed class <>c__DisplayClass52_0
{
	public int addMoneyNum;

	public bool hasSendPresent;

	public extern <>c__DisplayClass52_0();

	internal extern void <OnSuccessGenerateSuccessionRemoveApi>b__0();
}

internal sealed class <>c__DisplayClass52_0
{
	private GalleryViewController <>4__this;

	public int cardId;

	public extern <>c__DisplayClass52_0();

	internal extern void <OnClickCharacter>b__0();
}

internal sealed class <>c__DisplayClass52_0
{
	public StoryTimelineTextClipData textClip;

	public TalkGalleryDirector <>4__this;

	public extern <>c__DisplayClass52_0();

	internal extern void <SetupTypewrite>b__0();
}

internal sealed class <>c__DisplayClass52_0
{
	public RaceResultBoard <>4__this;

	private InitDesc initDesc;

	public extern <>c__DisplayClass52_0();

	internal extern void <InitImgContorller>b__0();

	internal extern void <InitImgContorller>b__1();
}

internal sealed class <>c__DisplayClass52_0
{
	private Action onComplete;

	public extern <>c__DisplayClass52_0();

	internal extern void <GetRoomDetail>b__0(RoomMatchRoomDetailResponse res);
}

internal sealed class <>c__DisplayClass52_0
{
	public SingleModeReservedRace[] cancelReservedArray;

	public extern <>c__DisplayClass52_0();

	internal extern bool <UpdateCurrentSelectedReservedRaceInfo>b__0(SingleModeReservedRace x);
}

internal sealed class <>c__DisplayClass52_0
{
	public bool isComplete;

	public extern <>c__DisplayClass52_0();

	internal extern void <PlayClearCurrentListItemAsync>b__0();

	internal extern bool <PlayClearCurrentListItemAsync>b__1();
}

internal sealed class <>c__DisplayClass52_0
{
	public int stateId;

	public int facilityId;

	public extern <>c__DisplayClass52_0();

	internal extern bool <IsIncludePlanningFacility>b__0(IPioneerFacilityEntity x);

	internal extern bool <IsIncludePlanningFacility>b__1(ISingleModeScenarioPioneerFacilityEntity x);
}

internal sealed class <>c__DisplayClass52_0
{
	public PartsSingleModeResultRankScore <>4__this;

	public AudioPlayback playback;

	public extern <>c__DisplayClass52_0();

	internal extern void <ShowGaugeProgress>b__0();

	internal extern void <ShowGaugeProgress>b__1();
}

internal sealed class <>c__DisplayClass52_0
{
	public int representativeCharaId;

	public extern <>c__DisplayClass52_0();

	internal extern bool <CreateMiniCharaData>b__0(CollectRaidStagingMiniChara x);
}

internal sealed class <>c__DisplayClass52_0
{
	public MasterDataManager masterManager;

	public extern <>c__DisplayClass52_0();

	internal extern SingleModeProgram <Setup>b__1(RaceHistoryInfo info);
}

internal sealed class <>c__DisplayClass52_0
{
	public SingleModeStartStepRouteSelect <>4__this;

	private Action onClose;

	public extern <>c__DisplayClass52_0();

	internal extern void <OpenTrainingRoadmapDialog>b__0();
}

internal sealed class <>c__DisplayClass52_0
{
	private ItemIcon newItemIcon;

	public int itemIconSortingOrder;

	private DialogStoryEventItemDrop <>4__this;

	public extern <>c__DisplayClass52_0();

	internal extern void <SetupItem>b__2();
}

internal sealed class <>c__DisplayClass52_0
{
	public int scoutCharaId;

	public extern <>c__DisplayClass52_0();

	internal extern bool <GetScoutExecutableState>b__0(MemberInfo memberInfo);
}

internal sealed class <>c__DisplayClass52_0
{
	private TeamBuildingTopViewController <>4__this;

	private Sequence<> sequence;

	public bool complete;

	public extern <>c__DisplayClass52_0();

	internal extern void <PlayInAnimationInSession>b__1();

	internal extern void <PlayInAnimationInSession>b__2();

	internal extern void <PlayInAnimationInSession>b__4();

	internal extern bool <PlayInAnimationInSession>b__5();
}

internal sealed class <>c__DisplayClass52_0
{
	private TransferRotationDetail <>4__this;

	public bool isCompletedListAnim;

	private Action <>9__2;

	public extern <>c__DisplayClass52_0();

	internal extern void <PlayInAnimation>b__0();

	internal extern void <PlayInAnimation>b__2();

	internal extern bool <PlayInAnimation>b__1();
}

internal sealed class <>c__DisplayClass52_0
{
	public TransferRotationTop <>4__this;

	public bool isCompletedListAnim;

	private Action onStartListAnim;

	private Action <>9__3;

	private Action <>9__4;

	public extern <>c__DisplayClass52_0();

	internal extern void <PlayInAnimation>b__0();

	internal extern void <PlayInAnimation>b__3();

	internal extern void <PlayInAnimation>b__1();

	internal extern void <PlayInAnimation>b__4();

	internal extern bool <PlayInAnimation>b__2();
}

internal sealed class <>c__DisplayClass52_0
{
	private Action onSuccess;

	public extern <>c__DisplayClass52_0();

	internal extern void <SendClearHistoryRequest>b__0(UltimateRaceClearedHistoryResponse response);
}

internal sealed class <>c__DisplayClass52_0
{
	private Action<> onClose;

	public extern <>c__DisplayClass52_0();

	internal extern void <OpenNews>b__0();
}

internal sealed class <>c__DisplayClass52_0
{
	private Action onComplete;

	public extern <>c__DisplayClass52_0();

	internal extern void <PlayOutViewParts>b__0();
}

internal sealed class <>c__DisplayClass52_0
{
	public int presetIndex;

	public int lastTurn;

	public bool isOverTurn;

	public WorkSingleModeData workSingleMode;

	public bool isNotFount;

	public int currentTurn;

	public bool isPrevTurn;

	public SingleModeCharacterRaceEntryEntity raceEntryEntity;

	public bool isReserveRestricted;

	public SingleModeRouteRace[] targetRouteRaces;

	private Context <>4__this;

	public bool isTargetRaceTurn;

	private IReadOnlyList<> raceReserveRestrictedTurnList;

	public extern <>c__DisplayClass52_0();

	internal extern bool <BuildLoadRequestData>b__0(SingleModeRaceReserveDeckEntity x);

	internal extern bool <BuildLoadRequestData>b__2(SingleModeRaceReserveTurnEntity turnEntity);

	internal extern bool <BuildLoadRequestData>b__3(SingleModeRaceReserveTurnEntity turnEntity);

	internal extern bool <BuildLoadRequestData>b__4(SingleModeRaceReserveTurnEntity turnEntity);

	internal extern bool <BuildLoadRequestData>b__5(SingleModeRaceReserveTurnEntity turnEntity);

	internal extern bool <BuildLoadRequestData>b__6(SingleModeRouteRace x);

	internal extern bool <BuildLoadRequestData>b__8(SingleModeRaceReserveTurnEntity turnEntity);

	internal extern bool <BuildLoadRequestData>b__9(SingleModeRaceReserveTurnEntity turnEntity);
}

internal sealed class <>c__DisplayClass52_0
{
	public SingleModeAutoPlayWeightRepositoryBase <>4__this;

	private ConditionType conditionType;

	public extern <>c__DisplayClass52_0();

	internal extern IEnumerable<> <GetWeightRecordList>b__0(IOmakaseBasePtRecord basePt);
}

internal sealed class <>c__DisplayClass52_0
{
	public TimelineCharaPropData <>4__this;

	public Vector3 pos;

	public extern <>c__DisplayClass52_0();

	internal extern void <AlterUpdate_Position>b__0();

	internal extern void <AlterUpdate_Position>g__UpdateBlend|1();
}

