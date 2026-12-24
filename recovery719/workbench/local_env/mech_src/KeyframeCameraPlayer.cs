public class KeyframeCameraPlayer
{
	public static readonly Color DEFAULT_MASK_COLOR;

	public static readonly string[] OFFSET_CHARA_NODE_NAME_ARRAY;

	static KeyframeCameraPlayer()
	{
		Color cOLOR_WHITE = GameDefine.COLOR_WHITE;
		DEFAULT_MASK_COLOR = cOLOR_WHITE;
		OFFSET_CHARA_NODE_NAME_ARRAY = new string[4] { "Shoulder_L", "Shoulder_R", "Elbow_L", "Elbow_R" };
	}
}

