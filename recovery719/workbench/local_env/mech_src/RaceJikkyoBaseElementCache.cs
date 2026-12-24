public class RaceJikkyoBaseElementCache
{
	public static readonly Command[] InterruptTriggerCommands;

	static RaceJikkyoBaseElementCache()
	{
		//IL_0010: Expected Obj, but got I
		//IL_002b: Expected VT, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B35DBE8]");
		object obj = 0;
		Command[] array = new Command[13];
		RuntimeFieldHandle fldHandle = (RuntimeFieldHandle)obj;
		RuntimeHelpers.InitializeArray(array, fldHandle);
		InterruptTriggerCommands = array;
	}
}

