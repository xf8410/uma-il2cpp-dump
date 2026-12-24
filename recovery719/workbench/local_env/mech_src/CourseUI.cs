public class CourseUI
{
	private const int BG_ID_TURF = 76;

	private const int BG_ID_DIRT = 110;

	public static readonly Dictionary<GroundType, int> COURSE_IMAGE_BG_ID_DICT;

	private const int SUB_ID_DAYTIME = 110;

	private const int SUB_ID_EVENING = 120;

	private const int SUB_ID_NIGHT = 130;

	public static readonly Dictionary<Time, int> COURSE_IMAGE_SUB_ID_DICT;

	static CourseUI()
	{
		COURSE_IMAGE_BG_ID_DICT = new Dictionary<GroundType, int>
		{
			{
				GroundType.Turf,
				76
			},
			{
				GroundType.Dirt,
				110
			}
		};
		COURSE_IMAGE_SUB_ID_DICT = new Dictionary<Time, int>
		{
			{
				(Time)1,
				110
			},
			{
				Time.Daytime,
				110
			},
			{
				Time.Evening,
				120
			},
			{
				Time.Night,
				130
			}
		};
	}
}

