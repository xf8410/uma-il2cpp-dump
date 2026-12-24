public class RaceOverRunResultBase
{
	public static readonly string[] ORDER_TXT_OBJ_NAME_ARRAY;

	public static readonly string[] NEAR_GOAL_MOTION_OBJ_NAME_ARRAY;

	public static readonly string[] FINISH_DIFF_TXT_OBJ_NAME_ARRAY;

	public static readonly string[] FINISH_DIFF_OBJ_NAME_ARRAY;

	static RaceOverRunResultBase()
	{
		ORDER_TXT_OBJ_NAME_ARRAY = new string[5] { "TXT_txt_num_01st", "TXT_txt_num_02nd", "TXT_txt_num_03rd", "TXT_txt_num_04th", "TXT_txt_num_05th" };
		NEAR_GOAL_MOTION_OBJ_NAME_ARRAY = new string[5] { "MOT_mc_arrival_01st", "MOT_mc_arrival_02nd", "MOT_mc_arrival_03rd", "MOT_mc_arrival_04th", "MOT_mc_arrival_05th" };
		FINISH_DIFF_TXT_OBJ_NAME_ARRAY = new string[4] { "TXT_txt_num_wearing01_02", "TXT_txt_num_wearing02_03", "TXT_txt_num_wearing03_04", "TXT_txt_num_wearing04_05" };
		FINISH_DIFF_OBJ_NAME_ARRAY = new string[4] { "MOT_mc_wearing_01_02", "MOT_mc_wearing_02_03", "MOT_mc_wearing_03_04", "MOT_mc_wearing_04_05" };
	}
}

