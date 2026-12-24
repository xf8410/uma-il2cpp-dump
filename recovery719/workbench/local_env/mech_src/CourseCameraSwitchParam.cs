public class CourseCameraSwitchParam
{
	public static readonly int[] SCREEN_DIVIDE_VERTIAL_NUM;

	public static readonly int[] SCREEN_DIVIDE_HORIZONTAL_NUM;

	public static readonly int[] USE_TRANSPARENT_PARAM_NUM;

	static CourseCameraSwitchParam()
	{
		//IL_0010: Expected Obj, but got I
		//IL_0020: Expected Obj, but got I
		//IL_008b: Expected VT, but got Obj
		//IL_002d: Expected VT, but got Obj
		//IL_005e: Expected VT, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B2287C0]");
		object obj = 0;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B344558]");
		object obj2 = 0;
		int[] array = new int[3];
		RuntimeFieldHandle fldHandle = (RuntimeFieldHandle)obj;
		RuntimeHelpers.InitializeArray(array, fldHandle);
		SCREEN_DIVIDE_VERTIAL_NUM = array;
		int[] array2 = new int[3];
		RuntimeFieldHandle fldHandle2 = (RuntimeFieldHandle)obj2;
		RuntimeHelpers.InitializeArray(array2, fldHandle2);
		SCREEN_DIVIDE_HORIZONTAL_NUM = array2;
		int[] array3 = new int[3];
		RuntimeFieldHandle fldHandle3 = (RuntimeFieldHandle)obj;
		RuntimeHelpers.InitializeArray(array3, fldHandle3);
		USE_TRANSPARENT_PARAM_NUM = array3;
	}
}

