public sealed class RaceEventCrowdController : IRaceEventCrowdController
{
	private const float FADE_IN_TIME = 0f;

	private const float FADE_OUT_TIME = 3f;

	private AudioPlayback[] _playablePlayBackArray;

	private readonly bool[] _isEventCrowdPlayedArray;

	private readonly IEventCrowdTrigger[] _eventTriggerArray;

	private string[] _crowdCueNameArray;

	private bool _isEnableRaceSound;

	public extern RaceEventCrowdController(IRaceHorseAccessor horseAccessor, IRaceCourseAttributeAccessor courseAttributeAccessor, IRaceTimeAccessor timeAccessor, global::RaceInfo raceInfo);

	private extern void InitCrowdCueNameArray(RaceInfo raceInfo);

	public extern void Update(float deltaTime);

	private extern void UpdateEvent();

	public extern void PlayEventCrowd(CrowdEventType eventType);

	public extern void StopEventCrowd();

	public extern void SetAisac(uint controlID, float controlValue);

	public extern void SetEnableVolume(bool isEnable);

	private extern CrowdType GetCrowdType(CrowdEventType eventType);

	public static extern string GetCrowdCueSheetName();

	private extern string GetCrowdCueName(CrowdType type);
}

