internal sealed class <>c__DisplayClass53_0
{
	public CourseParamType targetparamType;

	internal bool <CacheEventCrowdModeControl>b__0(CourseParam e)
	{
		//IL_0029: Expected Obj, but got I4
		CourseParamType paramType = e._paramType;
		CourseParamType courseParamType = targetparamType;
		object obj = paramType - courseParamType;
		return obj == null;
	}
}

internal sealed class <>c__DisplayClass53_0
{
	public int storyId;

	public extern <>c__DisplayClass53_0();

	internal extern bool <GetStoryDataWithCardId>b__0(SingleModeStoryData s);

	internal extern bool <GetStoryDataWithCardId>b__1(SingleModeStoryData s);
}

internal sealed class <>c__DisplayClass53_0
{
	public VegetableType facilityType;

	public extern <>c__DisplayClass53_0();

	internal extern bool <GetGainMaterialNumList>b__0(KeyValuePair<, > materialData);
}

internal sealed class <>c__DisplayClass53_0
{
	public RunRaceDeckData data;

	public extern <>c__DisplayClass53_0();

	internal extern bool <GetOpponentRunRaceDeckDataArray>b__2(RaceHorseData horse);
}

internal sealed class <>c__DisplayClass53_0
{
	public WorkJukeboxData <>4__this;

	public bool enableUserRequest;

	public extern <>c__DisplayClass53_0();

	internal extern void <SetAcceptOtherUserRequest>b__0(JukeboxChangeUserRequestResponse _);
}

internal sealed class <>c__DisplayClass53_0
{
	private CommonResponse responseData;

	public extern <>c__DisplayClass53_0();

	internal extern bool <Update>b__0(SavedRaceData d);
}

internal sealed class <>c__DisplayClass53_0
{
	public CharacterButtonInfo buttonInfo;

	public extern <>c__DisplayClass53_0();

	internal extern bool <FindContainerByButtonInfo>b__1(CharacterButtonContainer container);
}

internal sealed class <>c__DisplayClass53_0
{
	private Sequence<> seq;

	public extern <>c__DisplayClass53_0();

	internal extern bool <CoroutineItemIconOut>b__0();
}

internal sealed class <>c__DisplayClass53_0
{
	public TargetRaceFitAssistanceEventInfo determineInfo;

	private Action onSuccessAction;

	public extern <>c__DisplayClass53_0();

	internal extern void <RequestDetermineRaceFitAssistance>b__0(DetermineTargetRaceResponse response);
}

internal sealed class <>c__DisplayClass53_0
{
	public DialogSupportDeckCardSelectMulti <>4__this;

	public FriendCardInfoModel selectFriendSupportCardInfo;

	public extern <>c__DisplayClass53_0();

	internal extern void <OnClickReloadButton>b__1();
}

internal sealed class <>c__DisplayClass53_0
{
	public ChampionsUserStampInfo stampInfo;

	private ChampionsStampUI <>4__this;

	public extern <>c__DisplayClass53_0();

	internal extern bool <ShowStamp>b__2(ChampionsUserStampInfo x);

	internal extern bool <ShowStamp>b__1(ChampionsEntryData x);

	internal extern bool <ShowStamp>b__5(Mono.ValueTuple<, > x);

	internal extern bool <ShowStamp>b__6(Mono.ValueTuple<, , , > x);

	internal extern bool <ShowStamp>b__9(Mono.ValueTuple<, > x);

	internal extern bool <ShowStamp>b__10(Mono.ValueTuple<, > x);
}

internal sealed class <>c__DisplayClass53_0
{
	public long viewerId;

	public extern <>c__DisplayClass53_0();

	internal extern void <OpenRemoveScoutConfirm>b__0(DialogCommon d);
}

internal sealed class <>c__DisplayClass53_0
{
	private Action onComplete;

	public extern <>c__DisplayClass53_0();

	internal extern void <PlaySegmentAnimationIfNeed>b__0();
}

internal sealed class <>c__DisplayClass53_0
{
	public EpisodeExtraCommercialViewController <>4__this;

	private Action onSuccess;

	public extern <>c__DisplayClass53_0();

	internal extern void <SendExtraCmIndexAPI>b__0(TrainedCharaExtraCmIndexResponse response);
}

internal sealed class <>c__DisplayClass53_0
{
	public GenerateSuccessionCharaStartViewController <>4__this;

	private Action onComplete;

	public extern <>c__DisplayClass53_0();

	internal extern void <RequestIndex>b__0(GenerateSuccessionIndexResponse res);
}

internal sealed class <>c__DisplayClass53_0
{
	public bool isFinishedFade;

	public extern <>c__DisplayClass53_0();

	internal extern void <PlayInView>b__0();

	internal extern bool <PlayInView>b__1();
}

internal sealed class <>c__DisplayClass53_0
{
	public HeroesTopViewController <>4__this;

	public bool complete;

	private Sequence<> sequence;

	public extern <>c__DisplayClass53_0();

	internal extern void <PlayInAnimation>b__1();

	internal extern void <PlayInAnimation>b__3();

	internal extern bool <PlayInAnimation>b__4();
}

internal sealed class <>c__DisplayClass53_0
{
	public GachaDispGroup dispGroup;

	public GachaHomeTopUI <>4__this;

	public DialogAutoOpenHistory autoOpenHistory;

	public int remainDrawNum;

	public AvailableGachaGroupInfo tempAvailableGacha;

	public extern <>c__DisplayClass53_0();

	internal extern void <OpenGachaListDialogIfNeed>g__OpenGachaDispGroupList|0();

	internal extern void <OpenGachaListDialogIfNeed>b__1();

	internal extern void <OpenGachaListDialogIfNeed>b__2(DialogCommon _);
}

internal sealed class <>c__DisplayClass53_0
{
	private JukeboxHomeTopUI <>4__this;

	public bool isPlayMusic;

	public extern <>c__DisplayClass53_0();

	internal extern void <SetPlayMusicFlag>b__0(JukeboxChangePlayMusicResponse res);
}

internal sealed class <>c__DisplayClass53_0
{
	public int prePlayMusicId;

	public extern <>c__DisplayClass53_0();

	internal extern void <LoadForRegisterDownload>b__0();
}

internal sealed class <>c__DisplayClass53_0
{
	private LiveTheaterViewController <>4__this;

	private Action onAnimationEnd;

	public extern <>c__DisplayClass53_0();

	internal extern void <PlayButtonAnimation>b__0();
}

internal sealed class <>c__DisplayClass53_0
{
	public WorkTrainingRoadmapData workTrainingRoadmapData;

	public extern <>c__DisplayClass53_0();

	internal extern bool <OnCompareSourceChanged>b__0(TrainedCharaData x);
}

internal sealed class <>c__DisplayClass53_0
{
	private GalleryViewController <>4__this;

	public int id;

	public extern <>c__DisplayClass53_0();

	internal extern void <OpenGalleryDialogCharacterDetail>b__0(List<> list, Action callback);

	internal extern void <OpenGalleryDialogCharacterDetail>b__1();
}

internal sealed class <>c__DisplayClass53_0
{
	public PartsProfileCardEditTrainerInfo <>4__this;

	private Action<> changeLeaderCharacter;

	public extern <>c__DisplayClass53_0();

	internal extern void <OnChangeLeader>b__0(int selectTrainedCharaId, int[] selectTrainedCharaIdSubArray);
}

internal sealed class <>c__DisplayClass53_0
{
	private Action callback;

	public extern <>c__DisplayClass53_0();

	internal extern void <AddEventCameraPlayCallback>b__0();
}

internal sealed class <>c__DisplayClass53_0
{
	public IdleSingleModeCharaRaceSelectContext <>4__this;

	private List<> routeRaceList;

	public ScenarioId scenarioId;

	public int charaId;

	public bool isRestricted;

	public int turnSetId;

	public bool isOverTurn;

	public bool isNotFound;

	public extern <>c__DisplayClass53_0();

	internal extern Mono.ValueTuple<, , > <RemoveUnavailableReservedRace>b__0(SingleModeReservedRace reservedRace);

	internal extern bool <RemoveUnavailableReservedRace>b__1(Mono.ValueTuple<, , > x);

	internal extern bool <RemoveUnavailableReservedRace>b__2(Mono.ValueTuple<, , > x);

	internal extern bool <RemoveUnavailableReservedRace>b__3(Mono.ValueTuple<, , > x);

	internal extern bool <RemoveUnavailableReservedRace>b__4(Mono.ValueTuple<, , > x);
}

internal sealed class <>c__DisplayClass53_0
{
	private global::Info<> info;

	public extern <>c__DisplayClass53_0();

	internal extern void <UpdateSkillUpdate>b__0();
}

internal sealed class <>c__DisplayClass53_0
{
	public int facilityId;

	public int facilityLevel;

	public extern <>c__DisplayClass53_0();

	internal extern bool <IsIncludePlanningFacilityByLevel>b__0(IPioneerFacilityEntity x);

	internal extern bool <IsIncludePlanningFacilityByLevel>b__1(ISingleModeScenarioPioneerFacilityEntity x);
}

internal sealed class <>c__DisplayClass53_0
{
	public TrainingCommandId commandId;

	public extern <>c__DisplayClass53_0();

	internal extern bool <GetTrainingFooterItem>b__0(TrainingCommandId x);
}

internal sealed class <>c__DisplayClass53_0
{
	public PartsSingleModeResultRankScore <>4__this;

	public float fallHeight;

	public TweenCallback <>9__2;

	public extern <>c__DisplayClass53_0();

	internal extern void <Hide>b__0();

	internal extern void <Hide>b__2();

	internal extern void <Hide>b__1();
}

internal sealed class <>c__DisplayClass53_0
{
	public SkillSetMyDeckEntity deckEntity;

	public DialogCommon deckListDialog;

	public SingleModeSkillLearningViewController <>4__this;

	public extern <>c__DisplayClass53_0();

	internal extern void <OnClickSkillSetButton>b__2(SingleModeSkillLearningModel skillLearningModel);
}

internal sealed class <>c__DisplayClass53_0
{
	public DialogSingleModeStartConfirmEntrySelectMode <>4__this;

	public ISingleModeTpBoostData boostData;

	public extern <>c__DisplayClass53_0();

	internal extern void <SetupTpBoostCore>b__0(bool newCheckBoxFlag);
}

internal sealed class <>c__DisplayClass53_0
{
	public PartsSingleModeStartConfirmEntryIdleTabItem <>4__this;

	public SingleModeRaceReserveDeckEntity defaultDeck;

	private Action onComplete;

	public extern <>c__DisplayClass53_0();

	internal extern void <OpenDefaultDeckDialog>b__0(DialogCommon _);

	internal extern void <OpenDefaultDeckDialog>b__1(DialogCommon _);
}

internal sealed class <>c__DisplayClass53_0
{
	public SingleModeScenario data;

	public extern <>c__DisplayClass53_0();

	internal extern bool <SetupScenarioListButton>b__2(SingleModeScenario a);
}

internal sealed class <>c__DisplayClass53_0
{
	public FlashActionPlayer flashActionPlayer;

	public extern <>c__DisplayClass53_0();

	internal extern void <CreateSpRaceA2UInstance>g__SetSortOrder|0(ParticleSystem[] particles);
}

internal sealed class <>c__DisplayClass53_0
{
	public TeamBuildingScoutViewController <>4__this;

	public int myTeamMemberId;

	public int opponentTeamMemberId;

	public RunningStyle scoutCharaRunStyle;

	private Action onComplete;

	private Action <>9__1;

	public extern <>c__DisplayClass53_0();

	internal extern void <SendScoutApi>b__0(TeamBuildingScoutResponse response);

	internal extern void <SendScoutApi>b__1();
}

internal sealed class <>c__DisplayClass53_0
{
	private TeamBuildingTopViewController <>4__this;

	private Sequence<> sequence;

	public bool complete;

	public extern <>c__DisplayClass53_0();

	internal extern void <PlayInAnimationReceivingPeriod>b__1();

	internal extern void <PlayInAnimationReceivingPeriod>b__3();

	internal extern bool <PlayInAnimationReceivingPeriod>b__4();
}

internal sealed class <>c__DisplayClass53_0
{
	private Action onCompleteHeaderAnim;

	private TransferRotationDetail <>4__this;

	private Action onStartBackButtonAnim;

	public extern <>c__DisplayClass53_0();

	internal extern void <PlayOutAnimation>b__0();

	internal extern void <PlayOutAnimation>b__1();

	internal extern void <PlayOutAnimation>b__2();
}

internal sealed class <>c__DisplayClass53_0
{
	private Action onComplete;

	public extern <>c__DisplayClass53_0();

	internal extern void <PlayInArrowButton>b__0();
}

internal sealed class <>c__DisplayClass53_0
{
	public SingleModeRaceReserveTurnEntity entity;

	public extern <>c__DisplayClass53_0();

	internal extern bool <BuildRequestData>b__1(SingleModeRaceReserveTurnEntity x);
}

internal sealed class <>c__DisplayClass53_0
{
	public SingleModeAutoPlayWeightRepositoryBase <>4__this;

	public int commandId;

	private ConditionType conditionType;

	public extern <>c__DisplayClass53_0();

	internal extern IEnumerable<> <GetModifyWeightRecordList>b__0(IOmakaseModifyRecord modifyRecord);

	internal extern IEnumerable<> <GetModifyWeightRecordList>b__1(IOmakaseModifyPtRecord modifyPtRecord);
}

internal sealed class <>c__DisplayClass53_0
{
	public PartsSingleModeScenarioFestaMainViewActInfo <>4__this;

	private Action onComplete;

	public extern <>c__DisplayClass53_0();

	internal extern void <PlayGoTrainingSelectCampEffect>b__0();
}

