public class JikkyoTrigger
{
	public static readonly BlockFlags[] BLOCK_FLAGS;

	static JikkyoTrigger()
	{
		//IL_0010: Expected Obj, but got I
		//IL_002b: Expected VT, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B35DBF8]");
		object obj = 0;
		BlockFlags[] array = new BlockFlags[4];
		RuntimeFieldHandle fldHandle = (RuntimeFieldHandle)obj;
		RuntimeHelpers.InitializeArray(array, fldHandle);
		BLOCK_FLAGS = array;
	}
}

