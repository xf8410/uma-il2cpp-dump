public class RaceJikkyoBaseElementCache
{
	private int <Id>k__BackingField;

	private Mode <Mode>k__BackingField;

	private int <SubMode>k__BackingField;

	private int <SubModeJump>k__BackingField;

	private int <Situation>k__BackingField;

	private int <SubSituation>k__BackingField;

	private bool <SituationEnd>k__BackingField;

	private bool <DisableReentrySituation>k__BackingField;

	private RaceJikkyoTriggerElementCache[] <Triggers>k__BackingField;

	private int <MessageGroup>k__BackingField;

	private int <CommentGroup>k__BackingField;

	private int <Priority>k__BackingField;

	private int <Per>k__BackingField;

	private bool <Immediate>k__BackingField;

	private bool <Discard>k__BackingField;

	private Tension <Tension>k__BackingField;

	private int <CameraId>k__BackingField;

	private bool <DisableReuse>k__BackingField;

	private HorseType <CameraHorse1>k__BackingField;

	private HorseType <CameraHorse2>k__BackingField;

	private bool <IsForcePlayEventCamera>k__BackingField;

	[SpecialName]
	public extern int get_Id();

	[SpecialName]
	private extern void set_Id(int value);

	[SpecialName]
	public extern Mode get_Mode();

	[SpecialName]
	private extern void set_Mode(Mode value);

	[SpecialName]
	public extern int get_SubMode();

	[SpecialName]
	private extern void set_SubMode(int value);

	[SpecialName]
	public extern int get_SubModeJump();

	[SpecialName]
	private extern void set_SubModeJump(int value);

	[SpecialName]
	public extern int get_Situation();

	[SpecialName]
	private extern void set_Situation(int value);

	[SpecialName]
	public extern int get_SubSituation();

	[SpecialName]
	private extern void set_SubSituation(int value);

	[SpecialName]
	public extern bool get_SituationEnd();

	[SpecialName]
	private extern void set_SituationEnd(bool value);

	[SpecialName]
	public extern bool get_DisableReentrySituation();

	[SpecialName]
	private extern void set_DisableReentrySituation(bool value);

	[SpecialName]
	public extern RaceJikkyoTriggerElementCache[] get_Triggers();

	[SpecialName]
	private extern void set_Triggers(RaceJikkyoTriggerElementCache[] value);

	[SpecialName]
	public extern int get_MessageGroup();

	[SpecialName]
	private extern void set_MessageGroup(int value);

	[SpecialName]
	public extern int get_CommentGroup();

	[SpecialName]
	private extern void set_CommentGroup(int value);

	[SpecialName]
	public extern int get_Priority();

	[SpecialName]
	private extern void set_Priority(int value);

	[SpecialName]
	public extern int get_Per();

	[SpecialName]
	private extern void set_Per(int value);

	[SpecialName]
	public extern bool get_Immediate();

	[SpecialName]
	private extern void set_Immediate(bool value);

	[SpecialName]
	public extern bool get_Discard();

	[SpecialName]
	private extern void set_Discard(bool value);

	[SpecialName]
	public extern Tension get_Tension();

	[SpecialName]
	private extern void set_Tension(Tension value);

	[SpecialName]
	public extern int get_CameraId();

	[SpecialName]
	private extern void set_CameraId(int value);

	[SpecialName]
	public extern bool get_DisableReuse();

	[SpecialName]
	private extern void set_DisableReuse(bool value);

	[SpecialName]
	public extern HorseType get_CameraHorse1();

	[SpecialName]
	private extern void set_CameraHorse1(HorseType value);

	[SpecialName]
	public extern HorseType get_CameraHorse2();

	[SpecialName]
	private extern void set_CameraHorse2(HorseType value);

	[SpecialName]
	public extern bool get_IsForcePlayEventCamera();

	[SpecialName]
	private extern void set_IsForcePlayEventCamera(bool value);

	public extern RaceJikkyoBaseElementCache(RaceJikkyoBase jikkyoBase, RaceJikkyoTriggerCache triggerCache);

	public extern RaceJikkyoBaseElementCache(RaceJikkyoBaseVenus jikkyoBaseVenus, RaceJikkyoTriggerCache triggerCache);

	public extern bool HasTrigger(Command command);
}

