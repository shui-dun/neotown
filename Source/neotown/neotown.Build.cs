// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class neotown : ModuleRules
{
	public neotown(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"neotown",
			"neotown/Variant_Platforming",
			"neotown/Variant_Platforming/Animation",
			"neotown/Variant_Combat",
			"neotown/Variant_Combat/AI",
			"neotown/Variant_Combat/Animation",
			"neotown/Variant_Combat/Gameplay",
			"neotown/Variant_Combat/Interfaces",
			"neotown/Variant_Combat/UI",
			"neotown/Variant_SideScrolling",
			"neotown/Variant_SideScrolling/AI",
			"neotown/Variant_SideScrolling/Gameplay",
			"neotown/Variant_SideScrolling/Interfaces",
			"neotown/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
