using System;
using Google.Protobuf.Reflection;

namespace FufuLauncher.Services.Yae.Proto;

public static class AchievementInfoReflection
{
	private static FileDescriptor descriptor;

	public static FileDescriptor Descriptor => descriptor;

	static AchievementInfoReflection()
	{
		descriptor = FileDescriptor.FromGeneratedCode(Convert.FromBase64String("ChVBY2hpZXZlbWVudEluZm8ucHJvdG8igwEKGUFjaGlldmVtZW50UHJvdG9G" + "aWVsZEluZm8SCgoCaWQYASABKA0SDgoGc3RhdHVzGAIgASgNEhYKDnRvdGFs" + "X3Byb2dyZXNzGAMgASgNEhgKEGN1cnJlbnRfcHJvZ3Jlc3MYBCABKA0SGAoQ" + "ZmluaXNoX3RpbWVzdGFtcBgFIAEoDSJQCg9BY2hpZXZlbWVudEl0ZW0SCwoD" + "cHJlGAEgASgNEg0KBWdyb3VwGAIgASgNEgwKBG5hbWUYAyABKAkSEwoLZGVz" + "Y3JpcHRpb24YBCABKAki/gEKD01ldGhvZFJ2YUNvbmZpZxIOCgZkb19jbWQY" + "ASABKA0SGgoSdXBkYXRlX25vcm1hbF9wcm9wGAMgASgNEhIKCm5ld19zdHJp" + "bmcYBCABKA0SGAoQZmluZF9nYW1lX29iamVjdBgFIAEoDRIbChNldmVudF9z" + "eXN0ZW1fdXBkYXRlGAYgASgNEh4KFnNpbXVsYXRlX3BvaW50ZXJfY2xpY2sY" + "ByABKA0SEAoIdG9faW50MzIYCCABKA0SFQoNdGNwX3N0YXRlX3B0chgJIAEo" + "DRIXCg9zaGFyZWRfaW5mb19wdHIYCiABKA0SEgoKZGVjb21wcmVzcxgLIAEo" + "DSLTAQoPTmF0aXZlTGliQ29uZmlnEhQKDHN0b3JlX2NtZF9pZBgBIAEoDRIa" + "ChJhY2hpZXZlbWVudF9jbWRfaWQYAiABKA0SFQoNYXZhdGFyX2NtZF9pZBgD" + "IAEoDRIzCgptZXRob2RfcnZhGAogAygLMh8uTmF0aXZlTGliQ29uZmlnLk1l" + "dGhvZFJ2YUVudHJ5GkIKDk1ldGhvZFJ2YUVudHJ5EgsKA2tleRgBIAEoDRIf" + "CgV2YWx1ZRgCIAEoCzIQLk1ldGhvZFJ2YUNvbmZpZzoCOAEivgIKD0FjaGll" + "dmVtZW50SW5mbxIPCgd2ZXJzaW9uGAEgASgJEioKBWdyb3VwGAIgAygLMhsu" + "QWNoaWV2ZW1lbnRJbmZvLkdyb3VwRW50cnkSKgoFaXRlbXMYAyADKAsyGy5B" + "Y2hpZXZlbWVudEluZm8uSXRlbXNFbnRyeRIrCgdwYl9pbmZvGAQgASgLMhou" + "QWNoaWV2ZW1lbnRQcm90b0ZpZWxkSW5mbxInCg1uYXRpdmVfY29uZmlnGAUg" + "ASgLMhAuTmF0aXZlTGliQ29uZmlnGiwKCkdyb3VwRW50cnkSCwoDa2V5GAEg" + "ASgNEg0KBXZhbHVlGAIgASgJOgI4ARo+CgpJdGVtc0VudHJ5EgsKA2tleRgB" + "IAEoDRIfCgV2YWx1ZRgCIAEoCzIQLkFjaGlldmVtZW50SXRlbToCOAFCIqoC" + "H0Z1ZnVMYXVuY2hlci5TZXJ2aWNlcy5ZYWUuUHJvdG9iBnByb3RvMw=="), new FileDescriptor[0], new GeneratedClrTypeInfo(null, null, new GeneratedClrTypeInfo[5]
		{
			new GeneratedClrTypeInfo(typeof(AchievementProtoFieldInfo), AchievementProtoFieldInfo.Parser, new string[5] { "Id", "Status", "TotalProgress", "CurrentProgress", "FinishTimestamp" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(AchievementItem), AchievementItem.Parser, new string[4] { "Pre", "Group", "Name", "Description" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(MethodRvaConfig), MethodRvaConfig.Parser, new string[10] { "DoCmd", "UpdateNormalProp", "NewString", "FindGameObject", "EventSystemUpdate", "SimulatePointerClick", "ToInt32", "TcpStatePtr", "SharedInfoPtr", "Decompress" }, null, null, null, null),
			new GeneratedClrTypeInfo(typeof(NativeLibConfig), NativeLibConfig.Parser, new string[4] { "StoreCmdId", "AchievementCmdId", "AvatarCmdId", "MethodRva" }, null, null, null, new GeneratedClrTypeInfo[1]),
			new GeneratedClrTypeInfo(typeof(AchievementInfo), AchievementInfo.Parser, new string[5] { "Version", "Group", "Items", "PbInfo", "NativeConfig" }, null, null, null, new GeneratedClrTypeInfo[2])
		}));
	}
}
