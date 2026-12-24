public class SetParamMaterial
{
	public static readonly PropertyId[] CACHE_PROPERTY_ID_ARRAY;

	static SetParamMaterial()
	{
		//IL_0010: Expected Obj, but got I
		//IL_002b: Expected VT, but got Obj
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [B35DAA0]");
		object obj = 0;
		PropertyId[] array = new PropertyId[4];
		RuntimeFieldHandle fldHandle = (RuntimeFieldHandle)obj;
		RuntimeHelpers.InitializeArray(array, fldHandle);
		CACHE_PROPERTY_ID_ARRAY = array;
	}
}

public class SetParamMaterial
{
	public static readonly PropertyId[] CACHE_PROPERTY_ID_ARRAY;

	public static readonly PropertyId[] CACHE_TEX_PROPERTY_ID_ARRAY;

	public extern SetParamMaterial();

	static extern SetParamMaterial();
}

