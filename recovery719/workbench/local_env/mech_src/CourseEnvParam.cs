public class CourseEnvParam
{
	public static readonly Vector2Int SHELL_AMOUNT_MAX_RANGE;

	public static readonly Vector2 SHELL_STEP_MAX_RANGE;

	public static readonly Vector2 SHELL_STEP_SCALE_RANGE;

	static CourseEnvParam()
	{
		//IL_0013: Expected VT, but got I8
		//IL_0021: Expected VT, but got F8
		//IL_002f: Expected VT, but got F8
		SHELL_AMOUNT_MAX_RANGE = (Vector2Int)858993459201L;
		SHELL_STEP_MAX_RANGE = (Vector2)(1.0 / 128.0);
		SHELL_STEP_SCALE_RANGE = (Vector2)524288.0;
	}
}

