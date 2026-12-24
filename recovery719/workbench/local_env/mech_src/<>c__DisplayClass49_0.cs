internal sealed class <>c__DisplayClass49_0
{
	public SimulateEventType type;

	public int horseIdx;

	internal bool <GetEventList>b__0(RaceSimulateEventData item)
	{
		SimulateEventType simulateEventType = item.type;
		SimulateEventType simulateEventType2 = type;
		if (simulateEventType == simulateEventType2)
		{
			int[] param = item.param;
			int num = param[0];
			int num2 = horseIdx;
			int num3 = num - num2;
			return num3 == 0;
		}
		return false;
	}
}

internal sealed class <>c__DisplayClass49_0
{
	public int bgSeasonSub;

	public int bodyShape;

	public extern <>c__DisplayClass49_0();

	internal extern bool <ConvertClothIdBySeason>b__0(DressData x);
}

internal sealed class <>c__DisplayClass49_0
{
	public SupportCardData tmpSupportCardData;

	public extern <>c__DisplayClass49_0();

	internal extern bool <CanJoinDeckGroupSupportCard>b__0(int charaId);
}

internal sealed class <>c__DisplayClass49_0
{
	public SingleModeCookEvaluationInfo destEvaluationInfo;

	public extern <>c__DisplayClass49_0();

	internal extern bool <SetAddMember>b__0(EvaluationInfo a);
}

internal struct <>c__DisplayClass49_0
{
	public TrainedCharaData[] partnerCharaArray;
}

internal sealed class <>c__DisplayClass49_0
{
	public int id;

	public long viewerId;

	public extern <>c__DisplayClass49_0();

	internal extern bool <FindCharacterButtonByTrainedCharaIdAndViewerId>b__0(CharacterButton button);
}

internal sealed class <>c__DisplayClass49_0
{
	public TeamBuildingRecoveryTicketResponse response;

	public extern <>c__DisplayClass49_0();

	internal extern void <UseCarrotStoneForTeamBuildingTicketAsync>b__0(TeamBuildingRecoveryTicketResponse res);

	internal extern bool <UseCarrotStoneForTeamBuildingTicketAsync>b__1();
}

internal sealed class <>c__DisplayClass49_0
{
	public SetupParam setupParam;

	public extern <>c__DisplayClass49_0();

	internal extern EventRewardItemInfo <CreatePartsRewardItemSetupParam>b__1(int id);
}

internal sealed class <>c__DisplayClass49_0
{
	public int id;

	public string name;

	public DialogCommon prevDialog;

	public DialogCommon confirm;

	private Action<> <>9__2;

	private Action<, > <>9__3;

	public extern <>c__DisplayClass49_0();

	internal extern void <PushDialogApproveScoutWhenFree>b__1(DialogCommon d);

	internal extern void <PushDialogApproveScoutWhenFree>b__2(CircleUserApproveScoutResponse res);

	internal extern void <PushDialogApproveScoutWhenFree>b__3(ErrorType type, int resultCode);
}

internal sealed class <>c__DisplayClass49_0
{
	private Action onFinish;

	public extern <>c__DisplayClass49_0();

	internal extern void <SendSaveCharaDressInfoRequest>b__0(CollectRaidSaveCharaDressInfoResponse _);

	internal extern void <SendSaveCharaDressInfoRequest>b__1(ErrorType _, int _);
}

internal sealed class <>c__DisplayClass49_0
{
	public SubStoryDataSet nextSubStory;

	public ViewInfo viewInfo;

	public extern <>c__DisplayClass49_0();

	internal extern void <ChangeSubStory>b__0();

	internal extern void <ChangeSubStory>b__1();
}

internal struct <>c__DisplayClass49_0
{
	public TweenAnimationTimelineComponent[] tweenArray;
}

internal sealed class <>c__DisplayClass49_0
{
	public bool isTimeOut;

	public GachaHomeTopUI <>4__this;

	public extern <>c__DisplayClass49_0();

	internal extern void <UpdateUiOnSelectGacha>b__0();

	internal extern bool <UpdateUiOnSelectGacha>b__1();
}

internal sealed class <>c__DisplayClass49_0
{
	public bool isSuccess;

	public extern <>c__DisplayClass49_0();

	internal extern void <CheckCompleteExecCoroutine>b__0(CommonResponse _);

	internal extern bool <CheckCompleteExecCoroutine>b__1();
}

internal sealed class <>c__DisplayClass49_0
{
	public bool complete;

	public LegendRaceViewController <>4__this;

	public extern <>c__DisplayClass49_0();

	internal extern void <OpenDialogSkipRaceResult>b__0();

	internal extern bool <OpenDialogSkipRaceResult>b__1();

	internal extern void <OpenDialogSkipRaceResult>b__2();
}

internal sealed class <>c__DisplayClass49_0
{
	public int dressId;

	public extern <>c__DisplayClass49_0();

	internal extern bool <GetAllDressChangePattern>b__0(DressData x);
}

internal sealed class <>c__DisplayClass49_0
{
	private GalleryViewController <>4__this;

	public int id;

	private Func<, > openDialogFunction;

	private Action <>9__2;

	private Action <>9__1;

	public extern <>c__DisplayClass49_0();

	internal extern void <CallbackPlayStory>b__0();

	internal extern void <CallbackPlayStory>b__1();

	internal extern void <CallbackPlayStory>b__2();
}

internal sealed class <>c__DisplayClass49_0
{
	private Action<> onCreated;

	public extern <>c__DisplayClass49_0();

	internal extern void <CreateModel>b__0(SingleRaceModelController m);
}

internal sealed class <>c__DisplayClass49_0
{
	public PhotoStudioPlayCutViewController <>4__this;

	public string screenShotName;

	public extern <>c__DisplayClass49_0();

	internal extern void <CallbackRequestCaptureScreenShot>b__0();
}

internal sealed class <>c__DisplayClass49_0
{
	public CardData masterCardData;

	public extern <>c__DisplayClass49_0();

	internal extern void <OnDecideCardRelease>b__0();
}

internal sealed class <>c__DisplayClass49_0
{
	private CommonResponse responseData;

	public extern <>c__DisplayClass49_0();

	internal extern void <ChangeAsync>b__0(SupportCardSellResponse res);

	internal extern bool <ChangeAsync>b__1();
}

internal sealed class <>c__DisplayClass49_0
{
	private Action onUse;

	public DialogTalkGalleryTriggerList <>4__this;

	public int id;

	private List<> dataList;

	private Action <>9__1;

	public extern <>c__DisplayClass49_0();

	internal extern void <OnClickUseGalleryKey>b__0();

	internal extern void <OnClickUseGalleryKey>b__1();
}

internal sealed class <>c__DisplayClass49_0
{
	private Action<> onCreated;

	public extern <>c__DisplayClass49_0();

	internal extern void <CreateModel>b__0(SingleRaceModelController m);
}

internal sealed class <>c__DisplayClass49_0
{
	public PartsSingleModeScenarioCookGetMaterialIconFlashPlayer <>4__this;

	private Sequence<> nextSequence;

	private Action callback;

	private Action <>9__3;

	public TweenCallback <>9__5;

	private Action <>9__4;

	public extern <>c__DisplayClass49_0();

	internal extern void <CreateAnimationSequence>b__0();

	internal extern void <CreateAnimationSequence>b__3();

	internal extern void <CreateAnimationSequence>b__1();

	internal extern void <CreateAnimationSequence>b__2();

	internal extern void <CreateAnimationSequence>b__4();

	internal extern void <CreateAnimationSequence>b__5();
}

internal sealed class <>c__DisplayClass49_0
{
	public int adviceId;

	public extern <>c__DisplayClass49_0();

	internal extern bool <IsSelectedBaseAdviceId>b__0(AdviceEntity x);
}

internal sealed class <>c__DisplayClass49_0
{
	public bool complete;

	public extern <>c__DisplayClass49_0();

	internal extern void <PlayShimaTrainingTagCutIn>b__0();

	internal extern bool <PlayShimaTrainingTagCutIn>b__1();
}

internal sealed class <>c__DisplayClass49_0
{
	public SkillTips tips;

	public extern <>c__DisplayClass49_0();

	internal extern bool <GetSkillIdBySkillTips>b__0(SkillData a);
}

internal sealed class <>c__DisplayClass49_0
{
	public DialogSingleModeResultUpdateScenarioRecord <>4__this;

	public AnPlane comma;

	public extern <>c__DisplayClass49_0();

	internal extern void <PlayA2U>b__0();

	internal extern void <PlayA2U>b__1(object _);

	internal extern void <PlayA2U>b__2();

	internal extern void <PlayA2U>b__3();
}

internal sealed class <>c__DisplayClass49_0
{
	public SingleModeStartStepSuccessionSelect <>4__this;

	public SingleModeSuccessionDeckLastUsedEntity lastUsedDeckEntity;

	public extern <>c__DisplayClass49_0();

	internal extern void <OnClickLastUsedDeckButton>b__0();
}

internal sealed class <>c__DisplayClass49_0
{
	public int turn;

	public extern <>c__DisplayClass49_0();

	internal extern bool <CanContinueRace>b__0(SingleModeRouteRace r);
}

internal sealed class <>c__DisplayClass49_0
{
	public bool isWaiting;

	public extern <>c__DisplayClass49_0();

	internal extern void <WaitForTap>b__0();
}

internal sealed class <>c__DisplayClass49_0
{
	public DialogCommon target;

	public DialogCommonBase nextDialog;

	private Action onCompleteClose;

	public bool isNeedReopen;

	public extern <>c__DisplayClass49_0();

	internal extern bool <PopDialog>b__0(DialogCommon x);

	internal extern bool <PopDialog>b__1(DialogCommon x);

	internal extern void <PopDialog>b__2();
}

internal sealed class <>c__DisplayClass49_0
{
	public SocialServiceUtility <>4__this;

	public ACCOUNT_TYPE processingServiceType;

	public extern <>c__DisplayClass49_0();

	internal extern void <ExecuteConnectlink>b__0(DataLinkChainBySocialAccountResponse res);
}

