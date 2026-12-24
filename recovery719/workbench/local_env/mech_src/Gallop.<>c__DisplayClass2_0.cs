internal sealed class <>c__DisplayClass2_0
{
	public int charaId;

	public int dressId;

	public extern <>c__DisplayClass2_0();

	internal extern bool <IsExistUsageData>b__0(UsageData x);
}

internal sealed class <>c__DisplayClass2_0
{
	public CharacterBuildInfo info;

	public SwapData[] dataArray;

	public ViewId currentView;

	public extern <>c__DisplayClass2_0();

	internal extern bool <Initialize>g__IsSameDressIdAndCharaId|0(SwapData data);

	internal extern bool <Initialize>g__IsSameDressIdOnly|1(SwapData data);

	internal extern bool <Initialize>g__IsSameCharaIdOnly|2(SwapData data);

	internal extern bool <Initialize>g__TryGetMotion|3(Predicate<> match, SwapMotionData motion);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action<, > onSuccess;

	public extern <>c__DisplayClass2_0();

	internal extern void <ExecTrainingBase>b__0(SingleModeCommandResult commandResult, int turn);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action<, > onSuccess;

	public extern <>c__DisplayClass2_0();

	internal extern void <SendShimaTrainingExec>b__0(SingleModeCommandResult commandResult, int turn);
}

internal sealed class <>c__DisplayClass2_0
{
	public int turn;

	public extern <>c__DisplayClass2_0();

	internal extern bool <.ctor>b__0(SingleModeTurn t);
}

internal sealed class <>c__DisplayClass2_0
{
	public TrainingCommandId trainingCommandId;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetDressId>b__0(ISingleModeScenarioPioneerShimaTrainingCommandEntity x);
}

internal sealed class <>c__DisplayClass2_0
{
	public ISingleModeTrainingPartnerEntity trainingPartner;

	public extern <>c__DisplayClass2_0();

	internal extern bool <HasTipsEvent>b__0(SingleModeTrainingPartnerTipsEntity x);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action onSuccess;

	public extern <>c__DisplayClass2_0();

	internal extern void <SaveCompareSource>b__0(TrainingRoadmapSetCompareResponse res);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action onSuccess;

	public extern <>c__DisplayClass2_0();

	internal extern void <UpdateSelectedCharaIdentifier>b__0(TrainingRoadmapUpdateSelectedCharacterResponse res);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action<> onSuccess;

	public extern <>c__DisplayClass2_0();

	internal extern void <SaveCompareSource>b__0(TrainingRoadmapSetCompareResponse res);
}

internal sealed class <>c__DisplayClass2_0
{
	private IReadOnlyList<> subCameraList;

	private List<> postProcessPassList;

	public extern <>c__DisplayClass2_0();

	internal extern void <Setup>b__0(CustomRenderPass pass, ScriptableRenderContext context, ref RenderingData data);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action onClose;

	public extern <>c__DisplayClass2_0();

	internal extern void <Setup>b__0(DialogCommon dialog);
}

internal sealed class <>c__DisplayClass2_0
{
	public DialogCampaignListModel model;

	private Action<> onClickItem;

	public extern <>c__DisplayClass2_0();

	internal extern void <Setup>b__0();

	internal extern void <Setup>b__1();
}

internal sealed class <>c__DisplayClass2_0
{
	private Action onEndAction;

	public extern <>c__DisplayClass2_0();

	internal extern void <FadeInCanvas>b__0();
}

internal sealed class <>c__DisplayClass2_0
{
	private Action<> onReset;

	public int skillId;

	public extern <>c__DisplayClass2_0();

	internal extern void <Setup>b__0();
}

internal sealed class <>c__DisplayClass2_0
{
	public bool isClicked;

	public extern <>c__DisplayClass2_0();

	internal extern void <WaitForTapScreen>b__0();

	internal extern bool <WaitForTapScreen>b__1();
}

internal sealed class <>c__DisplayClass2_0
{
	public bool useEffect;

	public DialogStampSelectItem <>4__this;

	public DialogCommon dialog;

	private Action<> onSendStamp;

	public extern <>c__DisplayClass2_0();
}

internal sealed class <>c__DisplayClass2_0
{
	public PartsGenerateSuccessionCharaExecNumControl <>4__this;

	private Action<> onUpdateValue;

	public extern <>c__DisplayClass2_0();

	internal extern void <Setup>b__0(int value);
}

internal sealed class <>c__DisplayClass2_0
{
	public RaceFitAssistanceSettingRaceSpRuleHelper <>4__this;

	public RaceSpRuleScheduleEntity inTermEntity;

	public extern <>c__DisplayClass2_0();

	internal extern void <OpenRaceSpRuleIfNeed>b__0();
}

internal sealed class <>c__DisplayClass2_0
{
	public RaceSpRuleScheduleEntity raceSpRuleScheduleEntity;

	private global::Info<> info;

	public extern <>c__DisplayClass2_0();

	internal extern void <Setup>b__0();
}

internal sealed class <>c__DisplayClass2_0
{
	public PartsSkillListContent <>4__this;

	public bool isDrawUniqSkillInfo;

	public extern <>c__DisplayClass2_0();
}

internal sealed class <>c__DisplayClass2_0
{
	public ResourceHash hash;

	public extern <>c__DisplayClass2_0();

	internal extern Texture <Setup>b__0(string path);
}

internal sealed class <>c__DisplayClass2_0
{
	public TrainedCharaData trainedData;

	public extern <>c__DisplayClass2_0();

	internal extern void <CreateCharaButtonInfo>b__0(CharacterButton _);
}

internal sealed class <>c__DisplayClass2_0
{
	public DialogTrainingRoadmapRaceReserveSetListControl <>4__this;

	public IDialogTrainingRoadmapRaceReserveSetListControlEventDispatch eventDispatch;

	public int turn;

	public DegreeType degreeType;

	public extern <>c__DisplayClass2_0();
}

internal sealed class <>c__DisplayClass2_0
{
	public PartsTrainingRoadmapShareSnsButtons <>4__this;

	public string expirationTime;

	private Action onClickSns;

	private Action onClickSave;

	public extern <>c__DisplayClass2_0();

	internal extern void <Setup>b__0();

	internal extern void <Setup>b__1();
}

internal sealed class <>c__DisplayClass2_0
{
	private Action<> onClickAction;

	public SkillSetMyDeckEntity deckEntity;

	public extern <>c__DisplayClass2_0();

	internal extern void <Setup>b__0();
}

internal sealed class <>c__DisplayClass2_0
{
	public TrainingRoadmapRaceReserveListCoreControl <>4__this;

	private Param param;

	public extern <>c__DisplayClass2_0();

	internal extern IDialogRaceListItemViewModel <Setup>b__0(DegreeType degreeType, int turn, SingleModeProgram raceProgram);

	internal extern void <Setup>b__1(int _, SingleModeProgram program, SingleModeRaceReserveListCoreTurnItemView _, int turn, IDialogRaceListItemViewModel _);

	internal extern void <Setup>b__2(SingleModeProgram program, DegreeType _, int turn);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action<> onSendStamp;

	public extern <>c__DisplayClass2_0();
}

internal sealed class <>c__DisplayClass2_0
{
	public ItemRequestInfo itemRequest;

	private Action <>9__2;

	public extern <>c__DisplayClass2_0();

	internal extern void <PushDialog>b__0();

	internal extern void <PushDialog>b__1(Mono.ValueTuple<, > list);

	internal extern void <PushDialog>b__2();
}

internal sealed class <>c__DisplayClass2_0
{
	public DialogCommon d;

	public extern <>c__DisplayClass2_0();

	internal extern void <CreateDialogData>b__2(CircleUserSetProfileResponse res);
}

internal sealed class <>c__DisplayClass2_0
{
	public int charaId;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetCountDisplayList>b__0(ObscuredNoteDataForDisplay x);
}

internal sealed class <>c__DisplayClass2_0
{
	public int currentRewardPoint;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetTaskRewardRemainNumTuple>b__0(FactorResearchTaskPointReward x);
}

internal sealed class <>c__DisplayClass2_0
{
	public SupportCardData cardData;

	public extern <>c__DisplayClass2_0();

	internal extern void <ShowIcon>b__0(CharacterButton button);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action onUpdateBadge;

	private Action<> <>9__1;

	public extern <>c__DisplayClass2_0();

	internal extern void <Setup>b__0();

	internal extern void <Setup>b__1(DialogCommon _);
}

internal sealed class <>c__DisplayClass2_0
{
	public bool success;

	public extern <>c__DisplayClass2_0();

	internal extern void <Unlock>b__0();

	internal extern bool <Unlock>b__1();
}

internal sealed class <>c__DisplayClass2_0
{
	public LegendPaddockViewInfo viewInfo;

	public extern <>c__DisplayClass2_0();

	internal extern void <InitializeView>b__0();
}

internal sealed class <>c__DisplayClass2_0
{
	private Action onClick;

	public extern <>c__DisplayClass2_0();

	internal extern void <Setup>b__0();
}

internal sealed class <>c__DisplayClass2_0
{
	private SortFilterSetting sortFilterSetting;

	private Action<> onLongTapCharaIcon;

	private UniTaskCompletionSource<> tcs;

	private Func<, > <>9__2;

	public extern <>c__DisplayClass2_0();

	internal extern void <GetFriendSearchTrainedCharaListItemsAsync>b__0(FriendSearchTrainedCharaResponse response);

	internal extern FriendListItemInfo <GetFriendSearchTrainedCharaListItemsAsync>b__2(FriendData friendData);

	internal extern void <GetFriendSearchTrainedCharaListItemsAsync>b__1(ErrorType _, int _);
}

internal sealed class <>c__DisplayClass2_0
{
	public bool isComplete;

	public extern <>c__DisplayClass2_0();

	internal extern void <InitializeEachPlayIn>b__0(PhotoLibraryResponse res);

	internal extern bool <InitializeEachPlayIn>b__1();
}

internal sealed class <>c__DisplayClass2_0
{
	public int id;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetInternal>b__0(PhotoStudioCharaDressSetDataModel x);
}

internal sealed class <>c__DisplayClass2_0
{
	public int honorId;

	public extern <>c__DisplayClass2_0();

	internal extern bool <UpdateItem>b__0(Honor x);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action<> onClickCallback;

	public ShopItem shopItem;

	public SupportCardData supportCardData;

	public DialogSupportCardLimitBreakConfirmCallback limitBreakCallback;

	public extern <>c__DisplayClass2_0();

	internal extern void <Setup>b__0(CharacterButton _);

	internal extern void <Setup>b__1(CharacterButton _);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action onComplete;

	public extern <>c__DisplayClass2_0();

	internal extern void <SendRequestUpdateSupportCardDeckGenerateSuccession>b__0(GenerateSuccessionChangeSupportCardDeckResponse res);
}

internal sealed class <>c__DisplayClass2_0
{
	public long currentTimeStamp;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetTargetTrainingChallengeMaster>b__0(TrainingChallengeMaster x);
}

internal sealed class <>c__DisplayClass2_0
{
	public bool isComplete;

	public bool isCompleteLoadAPI;

	public bool isLoadedTrialCharacter;

	public extern <>c__DisplayClass2_0();

	internal extern void <InitializeEachPlayIn>b__0();

	internal extern void <InitializeEachPlayIn>b__1();

	internal extern void <InitializeEachPlayIn>b__2();

	internal extern void <InitializeEachPlayIn>b__3();

	internal extern bool <InitializeEachPlayIn>b__4();
}

internal sealed class <>c__DisplayClass2_0
{
	public object infoMatrix;

	public extern <>c__DisplayClass2_0();

	internal extern void <Setup>b__2(LoopScrollItemBase item);
}

internal sealed class <>c__DisplayClass2_0
{
	public bool isSingleMode;

	public bool showConditionCompleteIcon;

	public bool isConditionComplete;

	public bool showUpgradeConditionButton;

	public ResourceHash resourceHash;

	public bool applyInteractableMulColor;

	public extern <>c__DisplayClass2_0();

	internal extern void <Setup>b__1(PartsSingleModeSkillListItem item, SkillUpgradeSpeciality masterSpeciality);
}

internal sealed class <>c__DisplayClass2_0
{
	public ObscuredLong startTime;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetLocalUpdatedSuccessionDeckHistoryEntityList>b__2(SingleModeSuccessionDeckHistoryEntity entity);
}

internal sealed class <>c__DisplayClass2_0
{
	public ApprovalInfo approvalInfo;

	public extern <>c__DisplayClass2_0();

	internal extern bool <Setup>b__1(RaceHorseData a);
}

internal sealed class <>c__DisplayClass2_0
{
	public int rank;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetApprovalPointGainByRaceProgram>b__0(SingleModeArcWinPt a);
}

internal sealed class <>c__DisplayClass2_0
{
	public NowloadingSingleModeScenarioCookWipe inst;

	public bool isSetSystemUILayer;

	public extern <>c__DisplayClass2_0();

	internal extern FlashPlayer <Show>b__0();
}

internal sealed class <>c__DisplayClass2_0
{
	private Action onComplete;

	private Action <>9__3;

	private Action <>9__2;

	private Action <>9__4;

	public extern <>c__DisplayClass2_0();

	internal extern void <PlaySingleModeRouteResultDialogAfterRace>b__0(DialogCommon dialog);

	internal extern void <PlaySingleModeRouteResultDialogAfterRace>b__2();

	internal extern void <PlaySingleModeRouteResultDialogAfterRace>b__3();

	internal extern void <PlaySingleModeRouteResultDialogAfterRace>b__1(DialogCommon _);

	internal extern void <PlaySingleModeRouteResultDialogAfterRace>b__4();
}

internal sealed class <>c__DisplayClass2_0
{
	public SingleModeScenarioFreeShopEffectParameterUpType effectParameterUpType;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetShopEffectValue>b__0(SingleModeFreeShopEffect masterSingleModeFreeShopEffect);
}

internal sealed class <>c__DisplayClass2_0
{
	public PartsSingleModeScenarioOnsenBathingCutInController controller;

	private Action <>9__1;

	public extern <>c__DisplayClass2_0();

	internal extern void <PlayBathingCutInImpl>b__0();

	internal extern void <PlayBathingCutInImpl>b__1();
}

internal sealed class <>c__DisplayClass2_0
{
	public TrainingCommandId selectedTrainingCommandId;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetDefaultCommandId>b__0(TrainingCommandId commandId);
}

internal sealed class <>c__DisplayClass2_0
{
	public TrainingCommandId trainingCommandId;

	public extern <>c__DisplayClass2_0();

	internal extern bool <IsShimaTrainingCommand>b__0(ISingleModeScenarioPioneerShimaTrainingCommandEntity x);
}

internal sealed class <>c__DisplayClass2_0
{
	public TrainingCommandId[] competitionCommandIdArray;

	public CompetitionResult competitionResult;

	public extern <>c__DisplayClass2_0();

	internal extern void <Setup>b__1(LoopScrollItemBase item);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action onComplete;

	private Action <>9__3;

	private Action <>9__2;

	private Action <>9__4;

	public extern <>c__DisplayClass2_0();

	internal extern void <PlaySingleModeRouteResultDialogAfterRace_SportLive>b__0(DialogCommon dialog);

	internal extern void <PlaySingleModeRouteResultDialogAfterRace_SportLive>b__2();

	internal extern void <PlaySingleModeRouteResultDialogAfterRace_SportLive>b__3();

	internal extern void <PlaySingleModeRouteResultDialogAfterRace_SportLive>b__1(DialogCommon dialog);

	internal extern void <PlaySingleModeRouteResultDialogAfterRace_SportLive>b__4();
}

internal sealed class <>c__DisplayClass2_0
{
	public int i;

	public extern <>c__DisplayClass2_0();

	internal extern bool <SetupFragmentIcon>b__0(SingleModeVenusSpiritInfo info);
}

internal sealed class <>c__DisplayClass2_0
{
	private global::Info<> planInfo;

	public extern <>c__DisplayClass2_0();

	internal extern void <Setup>b__0();
}

internal sealed class <>c__DisplayClass2_0
{
	public int modifyId;

	public int planId;

	public extern <>c__DisplayClass2_0();

	internal extern bool <Setup>b__0(IAutoPlayModifyPtRecord x);

	internal extern void <Setup>b__1(int index);
}

internal sealed class <>c__DisplayClass2_0
{
	private WorkSingleModeCharaData character;

	public WorkSingleModeData workData;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetUseHideCharaTextScenarioList>b__0(HideCharaTextScenario x);

	internal extern bool <GetUseHideCharaTextScenarioList>b__1(HideCharaTextScenario x);
}

internal sealed class <>c__DisplayClass2_0
{
	private RaceInfo raceInfo;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetMasterSingleModeRaceLive>b__0(SingleModeRaceLive rl);

	internal extern bool <GetMasterSingleModeRaceLive>b__1(SingleModeRaceLive rl);
}

internal sealed class <>c__DisplayClass2_0
{
	public TrainingCommandId selectedCommandId;

	public extern <>c__DisplayClass2_0();

	internal extern bool <get_PreferredSelectCommandId>b__0(TurnInfo info);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action onComplete;

	public extern <>c__DisplayClass2_0();

	internal extern void <Play>b__0();
}

internal sealed class <>c__DisplayClass2_0
{
	public CharaGradeType charaGrade;

	public extern <>c__DisplayClass2_0();

	internal extern bool <FilterByGrade>b__0(SingleModeProgram program);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action onClosed;

	public extern <>c__DisplayClass2_0();

	internal extern void <ShowCommonDialog>b__0(DialogCommon _);
}

internal sealed class <>c__DisplayClass2_0
{
	public SaveDataForCard saveData;

	public extern <>c__DisplayClass2_0();

	internal extern bool <UpdateSaveDataForCard>b__0(SaveDataForCard data);
}

internal sealed class <>c__DisplayClass2_0
{
	public ObscuredSuccessionDeckChara serverChara;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetTrainedCharaData>b__0(TrainedCharaData t);
}

internal sealed class <>c__DisplayClass2_0
{
	public GenerateInfo generateInfo;

	public extern <>c__DisplayClass2_0();

	internal extern void <RemoveIfNeed>g__RemoveAction|0(bool isFirst);
}

internal sealed class <>c__DisplayClass2_0
{
	private KeyValuePair<, > managedInfo;

	public extern <>c__DisplayClass2_0();

	internal extern bool <Apply>b__1(ObscuredUserInfoAtFriend info);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action onEnd;

	public extern <>c__DisplayClass2_0();

	internal extern void <InitCommon>b__0(CutInTimelineController controller);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action<> onClick;

	private Action<> <>9__0;

	public extern <>c__DisplayClass2_0();

	internal extern void <Setup>b__0(int trainedCharIid);
}

internal sealed class <>c__DisplayClass2_0
{
	public UltimateRaceRaceEntryEntity raceEntryEntity;

	public UltimateRacePaddockViewController <>4__this;

	public extern <>c__DisplayClass2_0();

	internal extern void <InitializeView>b__0();
}

internal sealed class <>c__DisplayClass2_0
{
	public IEnumerator routine;

	public extern <>c__DisplayClass2_0();

	internal extern IEnumerator <StartCoroutine>g__PlayCoroutineInternal|0(Action onCompleteInternal);
}

internal sealed class <>c__DisplayClass2_0
{
	public string timelineName;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetPreset>b__0(TweenAnimationTimelineData data);
}

internal sealed class <>c__DisplayClass2_0
{
	public string timelineName;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetPreset>b__0(TweenAnimationTimelineData data);
}

internal sealed class <>c__DisplayClass2_0
{
	public int ignoreCharaId;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetShuffleScenarioLinkTrainingCharaIdList>b__0(int x);
}

