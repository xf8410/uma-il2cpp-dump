	public static byte[] Compress(byte[] unCompressed)
	{
		//IL_05a3: Expected I, but got Obj
		//IL_05b3: Expected Obj, but got I
		//IL_04f5: Expected Obj, but got I
		//IL_008c: Expected Obj, but got I
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		//IL_04c3: Expected Obj, but got I
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected Obj, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected Obj, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected Obj, but got Unknown
		//IL_013e: Expected I, but got Obj
		//IL_014e: Expected Obj, but got I
		//IL_056d: Expected Obj, but got I
		//IL_017b: Expected Obj, but got I
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected Obj, but got Unknown
		//IL_053b: Expected Obj, but got I
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Expected Obj, but got Unknown
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected Obj, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected Obj, but got Unknown
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Expected Obj, but got Unknown
		MemoryStream memoryStream = new MemoryStream();
		GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress);
		gZipStream..ctor(memoryStream, CompressionMode.Compress);
		int count = unCompressed.Length;
		gZipStream.Write(unCompressed, 0, count);
		gZipStream.Close();
		byte[] array = memoryStream.ToArray();
		int num = 0;
		GZipStream gZipStream2 = gZipStream;
		byte[] array2 = array;
		nint num2 = (nint)gZipStream2;
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v255 @ X8_v11 (Il2CppClass<System.IO.Compression.GZipStream>)+12E]");
		object obj = 0;
		if (obj == null)
		{
			goto IL_00db;
		}
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v255 @ X8_v11 (Il2CppClass<System.IO.Compression.GZipStream>)+B0]");
		object obj2 = 0;
		object obj3 = obj2 + 8;
		while (true)
		{
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v340 @ X10_v15-8]");
			object obj4 = 0;
			if (obj4 == typeof(IDisposable))
			{
				break;
			}
			obj--;
			obj3 += 16;
			if ((nint)obj != 1)
			{
				continue;
			}
			goto IL_00db;
		}
		object obj5 = obj3;
		object obj6 = obj5 << 4;
		object obj7 = num2 + obj6;
		object obj8 = obj7 + 312;
		goto IL_04e5;
		IL_04e5:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v371 @ X0_v19+8]");
		Stream stream = (Stream)0;
		((IDisposable)gZipStream2).Dispose();
		int num3;
		byte[] result;
		if (num == 0)
		{
			num3 = 0;
			result = array2;
			if (memoryStream == null)
			{
				goto IL_0503;
			}
			nint num4 = (nint)memoryStream;
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v536 @ X8_v5 (Il2CppClass<System.IO.MemoryStream>)+12E]");
			object obj9 = 0;
			if (obj9 == null)
			{
				goto IL_01ca;
			}
			Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v536 @ X8_v5 (Il2CppClass<System.IO.MemoryStream>)+B0]");
			object obj10 = 0;
			object obj11 = obj10 + 8;
			while (true)
			{
				Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v621 @ X10_v7-8]");
				object obj12 = 0;
				if (obj12 == typeof(IDisposable))
				{
					break;
				}
				obj9--;
				obj11 += 16;
				if ((nint)obj9 != 1)
				{
					continue;
				}
				goto IL_01ca;
			}
			object obj13 = obj11;
			object obj14 = obj13 << 4;
			object obj15 = num4 + obj14;
			object obj16 = obj15 + 312;
			goto IL_055d;
		}
		throw new OutOfMemoryException();
		IL_01ca:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_055d;
		IL_055d:
		Cpp2ILHelpers.NoteDecompilerIssue("Unmanaged memory load: [v707 @ X0_v11+8]");
		stream = (Stream)0;
		((IDisposable)memoryStream).Dispose();
		goto IL_0503;
		IL_0503:
		if (num3 == 0)
		{
			return result;
		}
		throw new OutOfMemoryException();
		IL_00db:
		Cpp2ILHelpers.NoteDecompilerIssue("Method not found @46C9C04");
		goto IL_04e5;
	}
