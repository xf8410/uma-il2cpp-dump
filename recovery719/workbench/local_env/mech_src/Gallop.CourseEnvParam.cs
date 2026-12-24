public class CourseEnvParam : GallopCharacterImageEffectParameter
{
	public Color characterTurfShadow;

	public Color characterDirtShadow;

	public float characterShadowFadeTime;

	public float skydomeRotationAngle;

	public int courseBaseResourceId;

	public int courseStartGateReourceId;

	public int CourseStartGateBaseResourceId;

	public int CourseStartGateTypeId;

	public int audienceTextureId;

	public int audiencePrefabId;

	public bool IsUseCar;

	public int CarPrefabId;

	public bool skydomeUseCourseId;

	public int skydomeGroupId;

	public int skydomeResourceId;

	public int treeResourceId;

	public int lightProbeId;

	public string courseEffectName;

	public Vector3 courseEffectOffset;

	public string courseAttachEffectName;

	public string CourseAttachEffectNameOnlyRace;

	public MaterialTexturePair[] swapTextures;

	public MaterialTexturePair[] swapSubTextures;

	public GrassParam GrassParam;

	private const int SeasonID = 100;

	private const int WeatherID = 10;

	public extern void CopyFrom(CourseEnvParam srcParam);

	public static extern int MakeID(BgSeason season, Weather weather, Time time, SubWeather subWeather);

	public static extern BgSeason GetBgSeasonFromResourceId(int resourceId);

	public static extern Weather GetWeatherFromResourceId(int resourceId);

	public static extern Time GetTimeFromResourceId(int resourceId);

	public extern CourseEnvParam();
}

