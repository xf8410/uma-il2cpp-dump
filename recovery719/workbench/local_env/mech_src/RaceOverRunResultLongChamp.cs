public class RaceOverRunResultLongChamp
{
	public const string ORDER_OBJ_NAME = "MOT_mc_obj_circle00";

	public static readonly string[] ORDER_OBJ_ANIMATION_LABEL_NAME_PORTRAIT_ARRAY;

	public static readonly string[] ORDER_OBJ_ANIMATION_LABEL_NAME_LANDSCAPE_ARRAY;

	public const string ORDER_OBJ_CHANGE_COLOR_TO_YELLOW = "in_y";

	public const string ORDER_OBJ_CHANGE_COLOR_YELLOW_TO_WHITE = "out_y";

	public const string FINISH_DIFF_OBJ_PLAY_ANIMATION_LABEL_NAME = "in";

	public static readonly Vector2 ROOT_ANCHORED_POS;

	static RaceOverRunResultLongChamp()
	{
		//IL_0136: Expected VT, but got F8
		ORDER_OBJ_ANIMATION_LABEL_NAME_PORTRAIT_ARRAY = new string[5] { "1st_arrival01", "2nd_arrival01", "3rd_arrival01", "4th_arrival01", "5th_arrival01" };
		ORDER_OBJ_ANIMATION_LABEL_NAME_LANDSCAPE_ARRAY = new string[5] { "1st_arrival02", "2nd_arrival02", "3rd_arrival02", "4th_arrival02", "5th_arrival02" };
		ROOT_ANCHORED_POS = (Vector2)(-281474976710656.0);
	}
}

