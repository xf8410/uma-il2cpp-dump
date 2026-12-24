internal sealed class <>c__DisplayClass51_0
{
	public CourseParamType targetparamType;

	internal bool <CacheFirstBgmControl>b__0(CourseParam e)
	{
		//IL_0029: Expected Obj, but got I4
		CourseParamType paramType = e._paramType;
		CourseParamType courseParamType = targetparamType;
		object obj = paramType - courseParamType;
		return obj == null;
	}
}

internal sealed class <>c__DisplayClass51_0
{
	public SingleModeStoryData storyData;

	public extern <>c__DisplayClass51_0();

	internal extern bool <GetMainScenarioForChara>b__0(SingleModeStoryData s);
}

internal sealed class <>c__DisplayClass51_0
{
	public int liveDataType;

	public extern <>c__DisplayClass51_0();

	internal extern bool <GetLiveResult>b__0(LiveResultData a);
}

internal sealed class <>c__DisplayClass51_0
{
	public int charaId;

	public extern <>c__DisplayClass51_0();

	internal extern bool <GetCharaResult>b__0(SingleModeTeamRaceCharaResult data);

	internal extern bool <GetCharaResult>b__2(SingleModeTeamRaceCharaResult data);
}

internal sealed class <>c__DisplayClass51_0
{
	public PracticePartnerData practicePartnerData;

	public extern <>c__DisplayClass51_0();

	internal extern bool <Update>b__0(TrainedChara x);
}

internal sealed class <>c__DisplayClass51_0
{
	public int i;

	public extern <>c__DisplayClass51_0();

	internal extern bool <IsConflictSupportChara>b__1(SupportCardData _, int index);
}

internal sealed class <>c__DisplayClass51_0
{
	public CharacterButtonInfo firstInteractableInfo;

	public extern <>c__DisplayClass51_0();

	internal extern bool <FindInteractableButtonWithPositionMove>b__0(CharacterButton button);
}

internal sealed class <>c__DisplayClass51_0
{
	public ItemUseRecoveryItemResponse response;

	public extern <>c__DisplayClass51_0();

	internal extern void <UseRecoveryItemAsync>b__0(ItemUseRecoveryItemResponse res);

	internal extern bool <UseRecoveryItemAsync>b__1();
}

internal sealed class <>c__DisplayClass51_0
{
	public int selectedSupportCardId;

	public extern <>c__DisplayClass51_0();

	internal extern bool <OpenSelectedSupportCardDetail>b__0(CharacterButtonInfo buttonInfo);
}

internal sealed class <>c__DisplayClass51_0
{
	public int supportCardId;

	public long viewerId;

	public extern <>c__DisplayClass51_0();

	internal extern bool <SetEquipFriendSupportCard>b__0(FriendCardInfoModel x);
}

internal sealed class <>c__DisplayClass51_0
{
	public DialogSupportDeckCardSelectMulti <>4__this;

	public bool isFriendSupportCardInDeck;

	public int friendPosition;

	public FriendCardInfoModel friendSupportCardInfoModel;

	private Action onConfirmed;

	public extern <>c__DisplayClass51_0();

	internal extern void <OnFriendSelectSupportCardFromSearch>g__EditFriendSelectSupportCardFromSearch|0();
}

internal sealed class <>c__DisplayClass51_0
{
	public ChampionsUserStampInfo stampInfo;

	private ChampionsStampUI <>4__this;

	public extern <>c__DisplayClass51_0();

	internal extern void <ShowOpponentStamp>b__1();
}

internal sealed class <>c__DisplayClass51_0
{
	public DialogCommon prevDialog;

	public DialogCommon confirmDialog;

	public extern <>c__DisplayClass51_0();

	internal extern void <OnCompleteCircleJoin>b__0(DialogCommon d);
}

internal sealed class <>c__DisplayClass51_0
{
	public bool isComplete;

	public extern <>c__DisplayClass51_0();

	internal extern void <CoroutineOpenGetDialogs>b__0();

	internal extern bool <CoroutineOpenGetDialogs>b__1();
}

internal struct <>c__DisplayClass51_0
{
	private List<> getList;
}

internal sealed class <>c__DisplayClass51_0
{
	private List<> horseDataList;

	public extern <>c__DisplayClass51_0();

	internal extern void <OnClickHorseListButton>b__0(int index);
}

internal sealed class <>c__DisplayClass51_0
{
	public bool isConsolePanelAnimationFinished;

	public bool isSelectPickupGachaAnimationFinished;

	public bool isStampSheetGachaAnimationFinished;

	public bool isSelectStepupGachaAnimationFinished;

	public bool isSelectPickupGachaSelected;

	public bool isSelectStepupGachaSelected;

	public bool isStampSheetGachaSelected;

	public extern <>c__DisplayClass51_0();

	internal extern void <PlayInAnimation>b__0();

	internal extern void <PlayInAnimation>b__1();

	internal extern void <PlayInAnimation>b__2();

	internal extern void <PlayInAnimation>b__3();

	internal extern bool <PlayInAnimation>g__IsAllAnimationFinished|4();

	internal extern bool <PlayInAnimation>b__5();
}

internal sealed class <>c__DisplayClass51_0
{
	public int musicId;

	public MusicSize musicSize;

	private JukeboxHomeTopUI <>4__this;

	public bool isShort;

	private Action onChangeBgm;

	public extern <>c__DisplayClass51_0();

	internal extern void <SetPlayerRequest>b__0(JukeboxPlayUserRequestResponse response);
}

internal sealed class <>c__DisplayClass51_0
{
	public LegendRaceInfo legendRaceInfo;

	public LegendRaceViewController <>4__this;

	public GradeInfo gradeInfo;

	public extern <>c__DisplayClass51_0();

	internal extern void <DailyLegendRaceGoPaddock>b__0(DailyLegendRaceRaceEntryResponse res);
}

internal sealed class <>c__DisplayClass51_0
{
	public CampaignRaffleViewController <>4__this;

	private Action callback;

	public extern <>c__DisplayClass51_0();

	internal extern void <OnStoryExitCallback>b__0();
}

internal sealed class <>c__DisplayClass51_0
{
	public CardData currentWorkCardData;

	public CardData prevWorkCardData;

	public ScheduleBookTopViewController <>4__this;

	private Action onComplete;

	private Action <>9__1;

	public extern <>c__DisplayClass51_0();

	internal extern void <OnDecideLimitBreak>b__0();

	internal extern void <OnDecideLimitBreak>b__1();
}

internal sealed class <>c__DisplayClass51_0
{
	private RaceInfo raceInfo;

	public Texture goalCapture;

	public extern <>c__DisplayClass51_0();

	internal extern void <ChangeChampionsLiveViewRaceResult>g__OnEndLive|0();
}

internal sealed class <>c__DisplayClass51_0
{
	public DialogRoomMatchRaceDetail <>4__this;

	private Action changeToggleAction;

	public extern <>c__DisplayClass51_0();

	internal extern void <BeforeChangeToggle>b__0();
}

internal sealed class <>c__DisplayClass51_0
{
	public bool isEndDownLoad;

	public extern <>c__DisplayClass51_0();

	internal extern void <RegisterDownlodFromServerData>b__0();

	internal extern bool <RegisterDownlodFromServerData>b__1();
}

internal sealed class <>c__DisplayClass51_0
{
	public ResourceHash hash;

	public extern <>c__DisplayClass51_0();

	internal extern ScrollItemData <SetupCarouselScroll>b__0(LotteryInfo lotteryInfo);
}

internal sealed class <>c__DisplayClass51_0
{
	public PartsSingleModeScenarioCookHarvestFlashPlayer <>4__this;

	private Action callback;

	private Action <>9__2;

	public extern <>c__DisplayClass51_0();

	internal extern void <CreateInstantSequence>b__0();

	internal extern void <CreateInstantSequence>b__1();

	internal extern void <CreateInstantSequence>b__2();
}

internal struct <>c__DisplayClass51_0
{
	private Func<, > overrideNumMaxSprite;

	private Func<, > overrideNumSprite;
}

internal sealed class <>c__DisplayClass51_0
{
	public bool isComplete;

	public extern <>c__DisplayClass51_0();

	internal extern void <PlayOutCurrentMapPinAsync>b__0();

	internal extern bool <PlayOutCurrentMapPinAsync>b__1();
}

internal sealed class <>c__DisplayClass51_0
{
	public bool fromGrandResult;

	private Action onEndLiveCallback;

	public SingleModeChangeViewManager <>4__this;

	public extern <>c__DisplayClass51_0();

	internal extern void <TeamRaceChangeLiveView>b__0();
}

internal sealed class <>c__DisplayClass51_0
{
	public AudioPlayback countUpPlayback;

	public extern <>c__DisplayClass51_0();

	internal extern void <PlayCountUpSE>b__0();
}

internal sealed class <>c__DisplayClass51_0
{
	public int productMasterId;

	public extern <>c__DisplayClass51_0();

	internal extern void <InitializeRentalDeckShop>b__0();
}

internal sealed class <>c__DisplayClass51_0
{
	public bool isComplete;

	public extern <>c__DisplayClass51_0();

	internal extern void <CoroutineSkillGetChangeView>b__2();

	internal extern bool <CoroutineSkillGetChangeView>b__3();
}

internal struct <>c__DisplayClass51_0
{
	public WorkSingleModeData workSingleMode;

	private WorkSingleModeCharaData workSingleModeCharacter;
}

internal sealed class <>c__DisplayClass51_0
{
	public RouletteDirector3D <>4__this;

	public CharacterSystemText systemText;

	public extern <>c__DisplayClass51_0();

	internal extern void <OnGoalMotion>b__0();
}

internal sealed class <>c__DisplayClass51_0
{
	public bool isPlayingCutt;

	public Camera bgCamera;

	public bool backupBgCameraEnabled;

	public UltimateRaceViewController <>4__this;

	public bool isCompLoad;

	public extern <>c__DisplayClass51_0();

	internal extern void <PlayFormidableEnemyCutinCoroutineOnView>b__2(CuttEventParam_WaitTap timelineController);

	internal extern void <PlayFormidableEnemyCutinCoroutineOnView>b__0();

	internal extern bool <PlayFormidableEnemyCutinCoroutineOnView>b__1();
}

internal sealed class <>c__DisplayClass51_0
{
	public int closeCount;

	private List<> targetDialogList;

	private Action onComplete;

	private Action <>9__0;

	public extern <>c__DisplayClass51_0();

	internal extern void <CloseAllDialog>b__0();
}

internal sealed class <>c__DisplayClass51_0
{
	private Action<> onClose;

	public extern <>c__DisplayClass51_0();

	internal extern void <OpenPrivacyPolicy>b__0();
}

internal sealed class <>c__DisplayClass51_0
{
	private Action onComplete;

	public extern <>c__DisplayClass51_0();

	internal extern void <PlayInViewParts>b__0();
}

internal sealed class <>c__DisplayClass51_0
{
	public int lowEvaluationCount;

	public extern <>c__DisplayClass51_0();

	internal extern ConditionValueRangeWeightModel <ModifyEvaluationHorseWeight>b__0(IConditionValueRangeRecord weightRecord);
}

internal sealed class <>c__DisplayClass51_0
{
	public IOmakaseModifyPtRecord modifyPtRecord;

	public extern <>c__DisplayClass51_0();

	internal extern bool <GetModifyPtWeight>b__0(IAutoPlayModifyPtRecord x);
}

internal sealed class <>c__DisplayClass51_0
{
	private Action onComplete;

	public PartsSingleModeScenarioBreedersMainView <>4__this;

	public extern <>c__DisplayClass51_0();

	internal extern void <PlayMemberStatusProgressAnimation>b__0();
}

