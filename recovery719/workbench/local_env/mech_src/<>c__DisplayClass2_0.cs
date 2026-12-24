internal sealed class <>c__DisplayClass2_0
{
	public Func<IHorseRaceInfo, float> getter;

	internal int <ApplyOrder>b__0(IHorseRaceInfo a, IHorseRaceInfo b)
	{
		//IL_0017: Expected Obj, but got F4
		//IL_0038: Expected Obj, but got F4
		//IL_008d: Invalid comparison between F4 and I4
		//IL_009c: Invalid comparison between F4 and I4
		//IL_00af: Expected Obj, but got F4
		//IL_00bc: Expected Obj, but got F4
		//IL_00fe: Expected Obj, but got I4
		//IL_0130: Expected I8, but got I4
		//IL_0163: Expected I4, but got I8
		Func<IHorseRaceInfo, float> func = getter;
		object obj = func(a);
		Func<IHorseRaceInfo, float> func2 = getter;
		object obj2 = func2(b);
		float num = default;
		if (!RaceUtilMath.Approximately(num, num))
		{
			float num2 = num - num;
			bool flag = num2 < 0f;
			bool flag2 = num2 == 0f;
			object obj3 = num ^ num;
			object obj4 = num ^ num2;
			object obj5 = obj3 & obj4;
			bool flag3 = (nint)obj5 < 0;
			bool flag4 = flag == flag3;
			bool flag5 = !flag2;
			object obj6 = flag4 & flag5;
			object obj7 = ~obj6;
			long num3 = ((obj7 != null) ? 1 : 4294967295L);
			return (int)num3;
		}
		int horseIndex = a.get_HorseIndex();
		int horseIndex2 = b.get_HorseIndex();
		return horseIndex - horseIndex2;
	}
}

internal sealed class <>c__DisplayClass2_0
{
	public DrivenKeyComponent drivenKeyComponent;

	public FaceGroupType targetGroup;

	public extern <>c__DisplayClass2_0();

	internal extern bool <TryGetEndEyeHideTransitionList>b__0(KeyValuePair<, > kv);
}

internal sealed class <>c__DisplayClass2_0
{
	public bool fallbackSelfToTargetChara;

	public TrainingRoadmapCharacterIdentifierVo identifier;

	public extern <>c__DisplayClass2_0();

	internal extern CharacterButtonInfo <CreateDelegateForTrainingRoadmapCompare>b__0(SuccessionCharaPosition position);
}

internal struct <>c__DisplayClass2_0
{
	public WorkSupportCardData workSupportCardData;

	public int[] supportCardIdArray;

	public FriendCardInfoModel friendSupportCardInfoModel;

	public int friendSupportCardPosition;

	public WorkSupportDeckData workSupportDeckData;
}

internal sealed class <>c__DisplayClass2_0
{
	public int campaignId;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetIsValidCampaign>b__0(CampaignInfo v);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action onSuccess;

	public extern <>c__DisplayClass2_0();

	internal extern void <SendApiCampaignWalkingGoWalking>b__0(CampaignWalkingGoWalkingResponse response);
}

internal sealed class <>c__DisplayClass2_0
{
	public CollectRaidTopInfo collectRaidTopInfo;

	public extern <>c__DisplayClass2_0();

	internal extern void <Setup>b__0();
}

internal sealed class <>c__DisplayClass2_0
{
	private SkillData[] havingSkillDataArray;

	public extern <>c__DisplayClass2_0();

	internal extern bool <LoadSortFilterSetting>b__0(int skillId);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action<> onSearch;

	public DialogIDSearch inner;

	public ButtonCommon rightButton;

	public string notifyText;

	public extern <>c__DisplayClass2_0();

	internal extern void <PushDialog>b__0(DialogCommon dialog);

	internal extern void <PushDialog>b__1(string inputParam);
}

internal sealed class <>c__DisplayClass2_0
{
	public long viewerId;

	public int trainedCharaId;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetFriendDataArrayForRaceFitAssistanceFollowAndRental>b__0(UserInfoAtFriend x);

	internal extern bool <GetFriendDataArrayForRaceFitAssistanceFollowAndRental>b__1(UserTrainedCharaAtFriend x);

	internal extern bool <GetFriendDataArrayForRaceFitAssistanceFollowAndRental>b__2(UserFriend x);
}

internal sealed class <>c__DisplayClass2_0<TRaceInfo, TGradeInfo>
{
	public List<TGradeInfo> gradeList;

	public Action<TGradeInfo> onClick;

	public extern <>c__DisplayClass2_0();

	internal extern void <CreateList>b__3(RaceGroupGradeListItem item);
}

internal sealed class <>c__DisplayClass2_0
{
	public TargetRaceFitAssistanceEventInfo targetRaceFitAssistanceEventInfo;

	public DialogCommon dialogCommon;

	public extern <>c__DisplayClass2_0();

	internal extern void <OnSelectRaceListItem>b__0();
}

internal sealed class <>c__DisplayClass2_0
{
	public Accessor accessor;

	private Action<> onNext;

	private Action<, , , , > <>9__2;

	private Action <>9__1;

	public extern <>c__DisplayClass2_0();

	internal extern void <OpenFriendSelect>b__0();

	internal extern void <OpenFriendSelect>b__1();

	internal extern void <OpenFriendSelect>b__2(long viewerId, UserInfoAtFriend friendUserInfo, TrainedCharaData trainedCharaData, FriendListItemInfo friendListItemInfo, bool isFollowerCountExceeded);
}

internal sealed class <>c__DisplayClass2_0
{
	public SelectedTargetRaceInfo selectedTargetRace;

	public extern <>c__DisplayClass2_0();

	internal extern bool <CreateTargetModel>b__1(<>f__AnonymousType5<, > x);
}

internal sealed class <>c__DisplayClass2_0
{
	public bool isGetFriendInfo;

	private Action onComplete;

	public extern <>c__DisplayClass2_0();

	internal extern void <UpdateFriendTrainedCharaData>b__0(TrainingRoadmapGetFriendTrainedCharaResponse res);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action<> onSuccess;

	public extern <>c__DisplayClass2_0();

	internal extern void <SendFactorResearchTaskPredict>b__0(FactorResearchTaskPredictResponse response);
}

internal sealed class <>c__DisplayClass2_0
{
	public GachaInfoList info;

	public extern <>c__DisplayClass2_0();

	internal extern bool <UpdateList>b__0(GachaFreeCampaign x);
}

internal sealed class <>c__DisplayClass2_0
{
	public int gachaId;

	public extern <>c__DisplayClass2_0();

	internal extern bool <Remove>b__0(SelectGachaInfo item);
}

internal sealed class <>c__DisplayClass2_0
{
	public GachaLimitInfo <>4__this;

	private Action onClose;

	private Action onChangeView;

	public extern <>c__DisplayClass2_0();

	internal extern void <OpenDialog>b__0();
}

internal sealed class <>c__DisplayClass2_0
{
	private Action onClose;

	public extern <>c__DisplayClass2_0();

	internal extern void <OpenDialog>b__0();
}

internal sealed class <>c__DisplayClass2_0
{
	private Action onClose;

	public HeroesRankingRealRewardReminderDialogInfo <>4__this;

	public extern <>c__DisplayClass2_0();

	internal extern void <Show>b__0(HeroesGetAppliedRealRewardFormResponse res);
}

internal sealed class <>c__DisplayClass2_0
{
	public EpisodeStartSetings settings;

	private Action onEndStory;

	public extern <>c__DisplayClass2_0();

	internal extern void <StartStoryWithRemoveDialog>b__0();
}

internal sealed class <>c__DisplayClass2_0
{
	private Action<> onSelect;

	public PlushieIconData data;

	public extern <>c__DisplayClass2_0();

	internal extern void <Setup>b__0();
}

internal sealed class <>c__DisplayClass2_0
{
	public CharacterSystemText voice;

	public extern <>c__DisplayClass2_0();

	internal extern bool <ConvertToContentsInfoDict>b__0(CharacterSystemLottery x);
}

internal sealed class <>c__DisplayClass2_0
{
	public ListItemSelector[] listItemSelectorArray;

	public extern <>c__DisplayClass2_0();

	internal extern IEnumerable<> <ConvertToUnlockVoiceUseItemConfirm>b__0(KeyValuePair<, > contentsInfoPair);
}

internal sealed class <>c__DisplayClass2_0
{
	public int scenarioId;

	public extern <>c__DisplayClass2_0();

	internal extern bool <Setup>b__0(DirectoryCardData d);
}

internal sealed class <>c__DisplayClass2_0
{
	public SingleModeStoryData storyData;

	public extern <>c__DisplayClass2_0();

	internal extern bool <SelectGalleryData>b__0(SingleModeStoryData d);

	internal extern bool <SelectGalleryData>b__1(SingleModeStoryData d);
}

internal sealed class <>c__DisplayClass2_0
{
	public PhotoStudioCuttModel model;

	public extern <>c__DisplayClass2_0();

	internal extern bool <.ctor>g__IsPhotoStudioCharaId|1(int charaId);
}

internal sealed class <>c__DisplayClass2_0
{
	public ItemExchange itemExchange;

	public int exchangeCount;

	private Action<> onSuccess;

	public extern <>c__DisplayClass2_0();

	internal extern void <StartDashExchange>b__0(ItemExchangeStartDashResponse res);
}

internal sealed class <>c__DisplayClass2_0
{
	public int practiceRaceId;

	private Action<> onSuccess;

	private Action<> onError;

	public extern <>c__DisplayClass2_0();

	internal extern void <SendRaceReplay>b__0(PracticeRaceRaceReplayResponse res);

	internal extern void <SendRaceReplay>b__1(ErrorType type, int code);
}

internal sealed class <>c__DisplayClass2_0
{
	public ObscuredLong ownViewerId;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetPlayingRaceType>b__0(HorseData u);
}

internal sealed class <>c__DisplayClass2_0
{
	public int charaId;

	public extern <>c__DisplayClass2_0();

	internal extern bool <CachePlayerCharaSettingData>b__0(PlayerCharaSettingData x);
}

internal sealed class <>c__DisplayClass2_0
{
	private IEnumerable<> currentTurnProgramIdList;

	public extern <>c__DisplayClass2_0();

	internal extern bool <get_IsRivalEffect>b__1(SingleModeRivalRaceInfo singleModeRivalRaceInfo);
}

internal sealed class <>c__DisplayClass2_0
{
	public int charaId;

	public int targetType;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetCuttCharaType>b__0(CharaType data);
}

internal sealed class <>c__DisplayClass2_0
{
	public int musicId;

	public extern <>c__DisplayClass2_0();

	internal extern void <Setup>b__0();
}

internal sealed class <>c__DisplayClass2_0
{
	private Action<> onSelect;

	public SingleMode09Board masterBoard;

	public extern <>c__DisplayClass2_0();

	internal extern void <Setup>b__0();
}

internal sealed class <>c__DisplayClass2_0
{
	public FacilityIdEnum facilityIdEnum;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetFacility>b__0(ISingleModeScenarioPioneerFacilityEntity x);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action onComplete;

	private Action <>9__3;

	private Action <>9__2;

	private Action <>9__4;

	public extern <>c__DisplayClass2_0();

	internal extern void <PlaySingleModeRouteResultDialogAfterRace>b__0(DialogCommon _);

	internal extern void <PlaySingleModeRouteResultDialogAfterRace>b__2();

	internal extern void <PlaySingleModeRouteResultDialogAfterRace>b__3();

	internal extern void <PlaySingleModeRouteResultDialogAfterRace>b__1(DialogCommon _);

	internal extern void <PlaySingleModeRouteResultDialogAfterRace>b__4();
}

internal sealed class <>c__DisplayClass2_0
{
	private IReadOnlyList<> intaractableRegionFeelingList;

	public extern <>c__DisplayClass2_0();

	internal extern RegionFeelingEntity <CreateViewModelByUraf>b__0(RegionVO region);
}

internal sealed class <>c__DisplayClass2_0
{
	public int cardId;

	public int dressId;

	public extern <>c__DisplayClass2_0();

	internal extern bool <Find>b__0(Model model);
}

internal sealed class <>c__DisplayClass2_0
{
	public long serverTime;

	public SaveTag saveTag;

	public extern <>c__DisplayClass2_0();

	internal extern bool <CreateSetupParameterForSupportCard>b__0(ObscuredSupportCardSkillFilterInfo x);

	internal extern void <CreateSetupParameterForSupportCard>b__2(SortFilterSetting setting);
}

internal sealed class <>c__DisplayClass2_0
{
	public SingleModeProgram raceProgram;

	public extern <>c__DisplayClass2_0();

	internal extern bool <ClickRaceEntryButton>b__0(DialogSingleModeRaceListItem item);
}

internal sealed class <>c__DisplayClass2_0
{
	public int scenarioId;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetValidProgramListForRaceReserve>b__0(SingleModeProgram x);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action<, > callback;

	public extern <>c__DisplayClass2_0();

	internal extern void <SendFactorSelectRequest>b__0(SingleModeFactorSelectCommon singleModeFactorSelectCommon, SingleModeFactorOrderCommon singleModeFactorOrderCommon);
}

internal sealed class <>c__DisplayClass2_0
{
	public SingleModeScenario lastOpenScenario;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetNotifyNewScenarioId>b__1(ObscuredInt id);

	internal extern bool <GetNotifyNewScenarioId>b__2(ObscuredInt id);
}

internal sealed class <>c__DisplayClass2_0
{
	public Accessor accessor;

	private Nullable<> highPriorityFactorTargetType;

	public TrainedCharaData first;

	public extern <>c__DisplayClass2_0();

	internal extern bool <ExecuteAutoSelect>b__0(TrainedCharaData trainedChara);

	internal extern int <ExecuteAutoSelect>b__14(TrainedCharaData t);

	internal extern int <ExecuteAutoSelect>b__17(TrainedCharaData t);

	internal extern int <ExecuteAutoSelect>b__2(TrainedCharaData t);

	internal extern int <ExecuteAutoSelect>b__4(TrainedCharaData t);

	internal extern IEnumerable<> <ExecuteAutoSelect>g__GetCanRentalChara|7(IEnumerable<> targets, bool isEventRental);

	internal extern bool <ExecuteAutoSelect>g__CanRentalChara|8(TrainedCharaData chara, bool isEventRental);

	internal extern bool <ExecuteAutoSelect>b__9(TrainedCharaData t);

	internal extern int <ExecuteAutoSelect>b__11(TrainedCharaData t);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action<, > onComplete;

	public int index;

	public StoryChoiceParam choiceParam;

	public TweenCallback <>9__1;

	public extern <>c__DisplayClass2_0();

	internal extern void <ShowConfirmPioneerPtDialog>b__0();

	internal extern void <ShowConfirmPioneerPtDialog>b__1();
}

internal sealed class <>c__DisplayClass2_0
{
	private Action onClosePopup;

	private Action onDecideSkip;

	public extern <>c__DisplayClass2_0();

	internal extern void <PushDialogCommon>b__0(DialogCommon _);

	internal extern void <PushDialogCommon>g__OnDecideSkip|1(bool isOn);
}

internal sealed class <>c__DisplayClass2_0
{
	public MasterTeamStadiumRawScore masterRawScore;

	public extern <>c__DisplayClass2_0();

	internal extern int <SortScore>b__0(TeamStadiumResultScoreData a, TeamStadiumResultScoreData b);
}

internal sealed class <>c__DisplayClass2_0
{
	private RewardItemInfo rewardItemInfo;

	public extern <>c__DisplayClass2_0();

	internal extern bool <CreateRewardSummaryInfoByStoryRewardInfo>b__0(UserSupportCardLimitBreakInfo x);
}

internal sealed class <>c__DisplayClass2_0
{
	public SingleModeScenarioPioneerFacilityStateLevelDomainService facilityStateLevelDomainService;

	public extern <>c__DisplayClass2_0();
}

internal sealed class <>c__DisplayClass2_0
{
	private IReadOnlyList<> selectableRegionList;

	private List<> obtainTrainingCommandIdList;

	public ObscuredSingleModeRamenTrainingExecInfo[] execInfoArray;

	public extern <>c__DisplayClass2_0();

	internal extern bool <SelectRegion>b__0(ServingPracticeRegionEffectEntity regionEffect);

	internal extern bool <SelectRegion>b__2(ServingPracticeRegionEffectEntity regionEffect);

	internal extern int <SelectRegion>b__3(ServingPracticeRegionEffectEntity regionEffect);
}

internal sealed class <>c__DisplayClass2_0
{
	public AutoPlayTrainingActionInfoSelectedSkillContext <>4__this;

	private IReadOnlyList<> acquiredSkillList;

	private IReadOnlyList<> hintGainSkillIdList;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GettableSkillIdList>b__0(int skillId);
}

internal sealed class <>c__DisplayClass2_0
{
	public SkillSetSkill skill;

	private Func<, > <>9__2;

	public extern <>c__DisplayClass2_0();

	internal extern bool <IsMatchSkillInfo>b__1(IGrouping<, > sameGroupFilters);

	internal extern bool <IsMatchSkillInfo>b__2(FilterMenu filter);
}

internal sealed class <>c__DisplayClass2_0
{
	public ServingPracticeRegionEffectEntity regionEffect;

	private IReadOnlyList<> equipSupportCardList;

	public ServingPracticeUseFeelingContext context;

	private Action onCloseDialog;

	public extern <>c__DisplayClass2_0();

	internal extern void <ShowConfirmServingPracticeDialog>b__0(DialogCommon dialog);
}

internal sealed class <>c__DisplayClass2_0
{
	public IOnsenDigItemEntity digItem;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetDigPowerValue>b__0(IOnsenDigPowerEntity x);
}

internal sealed class <>c__DisplayClass2_0
{
	public int onsenId;

	public extern <>c__DisplayClass2_0();

	internal extern bool <GetOnsenInfo>b__0(IOnsenInfoEntity x);
}

internal sealed class <>c__DisplayClass2_0
{
	public bool isNeedForcePlayLive;

	public bool isNewMusic;

	public extern <>c__DisplayClass2_0();

	internal extern void <ChangeEndingLiveView>g__OnCompleteEndingLiveApi|0();

	internal extern void <ChangeEndingLiveView>g__SendLiveStartApi|1();

	internal extern void <ChangeEndingLiveView>g__OnCompleteLiveStartApi|2();

	internal extern void <ChangeEndingLiveView>g__OnCompleteLiveView|3();
}

internal sealed class <>c__DisplayClass2_0
{
	public ISingleModeScenarioPioneerPlanningFacilityPreferenceSettingEntity planningFacilityPreferenceSetting;

	public extern <>c__DisplayClass2_0();

	internal extern void <SaveByOpenDialog>b__0(SingleModePioneerAutoPlanningDialogCheckedResponse _);
}

internal sealed class <>c__DisplayClass2_0
{
	private IReadOnlyList<> facilityList;

	private IReadOnlyList<> selectableFacilityList;

	public SingleModeScenarioPioneerFacilityStateLevelDomainService facilityStateLevelService;

	public extern <>c__DisplayClass2_0();

	internal extern IPioneerPlanningFacilityEntity <GetTargetPreferenceFacilityList>b__0(int stateId);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action onTransed;

	public extern <>c__DisplayClass2_0();

	internal extern void <Open>b__1(DialogCommon _);
}

internal sealed class <>c__DisplayClass2_0
{
	private Action<> onSuccess;

	public extern <>c__DisplayClass2_0();

	internal extern void <RequestExamSelect>b__0(TrainingChallengeExamSelectResponse res);
}

