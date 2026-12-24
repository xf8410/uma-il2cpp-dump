public class RaceLoaderCourseAudience : IRaceLoaderView, IRaceCourseDownloadView
{
	private const int AUDIENCE_TYPE_FROM_GRADE = 0;

	private GameObject <CourseAudiencePrefab>k__BackingField;

	private Texture <CourseAudienceTexture>k__BackingField;

	private AudienceImpostorsAssetLoader <ImpostorsLoader>k__BackingField;

	private RegisterInfo _resInfoAudiencePrefab;

	private RegisterInfo _resInfoAudienceTexture;

	private const int LOAD_DEFAULT_NUM = 2;

	private int _loadNum;

	private int _loadTargetNum;

	[SpecialName]
	public extern GameObject get_CourseAudiencePrefab();

	[SpecialName]
	private extern void set_CourseAudiencePrefab(GameObject value);

	[SpecialName]
	public extern Texture get_CourseAudienceTexture();

	[SpecialName]
	private extern void set_CourseAudienceTexture(Texture value);

	[SpecialName]
	public extern AudienceImpostorsAssetLoader get_ImpostorsLoader();

	[SpecialName]
	private extern void set_ImpostorsLoader(AudienceImpostorsAssetLoader value);

	public extern void RegisterPath(ref RaceLoadParam loadParam, DownloadPathRegister register, Mode bootMode);

	public extern IEnumerator OnLoadEnd(Mode bootMode);

	public extern void Release();

	public extern void RegisterDownloadOnlyPath(ref RaceLoadParam loadParam, DownloadPathRegister register);

	public extern void RegisterDownloadOnlyPath(int courseId, Audience audience, BgSeason season, Weather weather, Time time, DownloadPathRegister register);

	private static extern void GetAudiencePath(RaceLoadParam loadParam, out string pathPrefab, out string pathTexture);

	public static extern Audience GetAudienceType(RaceInfo raceInfo);

	public static extern Audience GetAudienceTypeWithoutOverwrite(RaceInfo raceInfo, bool isRaceCrowd);

	public static extern bool IsNeedOverwriteAudience(RaceInfo raceInfo);

	private static extern bool IsNeedOverwriteByAudienceEffect();

	private static extern bool IsNeedOverwriteByAudienceOverwrite(RaceInfo raceInfo);

	private static extern bool IsNeedOverwriteByAudienceOverwrite(SingleModeAudienceOverwrite overwriteData);

	private static extern Audience GetOriginAudienceType(RaceInfo raceInfo, bool isRaceCrowd);

	private static extern Audience GetOriginAudienceType(Grade grade);

	private static extern Audience GetOriginAudienceTypeForRaceCrowd(Grade grade);

	private static extern int GetAudienceReductionEffectValue();

	public static extern (float, float) GetAudienceRate(RaceInfo raceInfo);

	public static extern (float, float) GetAudienceRate(RaceType raceType, Grade grade, Audience originAudience);

	private static extern (float, float) GetAudienceRateWithAudienceEffectAndOverwrite(RaceType raceType, Grade grade, (float, float) originRate);

	public extern void Load(int couseId, Audience audience, int prefabResourceId, int textureResourceId);

	public extern void Load(int courseId, Audience audience, BgSeason season, Weather weather, Time time);

	public extern void LoadSync(int courseId, Audience audience, BgSeason season, Weather weather, Time time);

	public extern void LoadSync(int couseId, Audience audience, int prefabResourceId, int textureResourceId);

	[SpecialName]
	public extern bool get_IsLoadEnd();

	public extern RaceLoaderCourseAudience();

	internal static extern Audience <GetAudienceType>g__GetAudienceTypeWithOverwrite|21_0(RaceType raceType, Grade grade, Audience originAudience);

	internal static extern Audience <GetAudienceTypeWithoutOverwrite>g__GetAudienceTypeWithAudienceEffect|22_0(Audience originAudience);

	internal static extern (float, float) <GetAudienceRateWithAudienceEffectAndOverwrite>g__GetAudienceRateWithAudienceEffect|33_0((float, float) originRate);

	internal static extern (float, float) <GetAudienceRateWithAudienceEffectAndOverwrite>g__GetAudienceRateWithOverwrite|33_1(RaceType raceType, Grade grade, (float, float) originRate);
}

