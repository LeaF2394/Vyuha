// SPDX-License-Identifier: MIT

using System;
using System.IO;
using System.Linq;
using System.Text;
using TPF.Core;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace TPF.Editor;

public static class VersionControl {
	[MenuItem("TPF/Update/Build", priority = 1)]
	public static void Build() => VersionBuildController.Build();

	[MenuItem("TPF/Update/Major", priority = 2)]
	public static void Major() => UpdateInternal(BuildLevel.MAJOR);

	[MenuItem("TPF/Update/Minor", priority = 3)]
	public static void Minor() => UpdateInternal(BuildLevel.MINOR);

	[MenuItem("TPF/Update/Patch", priority = 4)]
	public static void Patch() => UpdateInternal(BuildLevel.PATCH);

	[MenuItem("TPF/Update/Snapshot", priority = 5)]
	public static void Snapshot() => UpdateInternal(BuildLevel.SNAPSHOT);

	[MenuItem("TPF/Update/Clear", priority = 6)]
	public static void Clear() {
		EditorPrefs.SetString(EditorPrefsKey.APP_VERSION, AppVersion.Class.Json());

		string raw     = PlayerSettings.bundleVersion;
		string version = AppVersion.Class.Release();
		PlayerSettings.bundleVersion = version;

		EditorIO.Log(LogType.Log, "BUILD: Application has reset from {0} to {1}", raw, version);
	}

	private enum BuildLevel {
		MAJOR,
		MINOR,
		PATCH,
		SNAPSHOT
	}

	private static void UpdateInternal(BuildLevel level) {
		string     json       = EditorPrefs.GetString(EditorPrefsKey.APP_VERSION, AppVersion.Class.Json());
		AppVersion appVersion = (AppVersion)AppVersion.Class.Json(json);

		string raw = PlayerSettings.bundleVersion;
		string version;
		switch(level) {
			case BuildLevel.MAJOR:
				appVersion = appVersion.UpdateMajor();
				version    = appVersion.Release();
				break;
			case BuildLevel.MINOR:
				appVersion = appVersion.UpdateMinor();
				version    = appVersion.Release();
				break;
			case BuildLevel.PATCH:
				appVersion = appVersion.Build();
				version    = appVersion.Release();
				break;
			case BuildLevel.SNAPSHOT:
				appVersion = appVersion.Build();
				version    = appVersion.Snapshot();
				break;
			default:
				throw new ArgumentOutOfRangeException(nameof(level), level, null);
		}

		PlayerSettings.bundleVersion = version;
		EditorPrefs.SetString(EditorPrefsKey.APP_VERSION, appVersion.Json());

		EditorIO.Log(LogType.Log, "BUILD: Application has updated from {0} to {1}", raw, version);
	}
}

internal static class VersionBuildController {
	internal static void Build() {
		string      ver     = PlayerSettings.bundleVersion;
		string      product = PlayerSettings.productName;
		BuildTarget target  = EditorUserBuildSettings.activeBuildTarget;
		string      plat    = GetPlatformCode(target);

		string root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
		string dir = Path.Combine(
			root,
			"Build",
			SafeSegment(product),
			"Versions",
			$"{SafeSegment(ver)}-{plat}");

		Directory.CreateDirectory(dir);

		string location = target switch {
			BuildTarget.StandaloneWindows64 or BuildTarget.StandaloneWindows
				=> Path.Combine(dir, SafeSegment(product) + ".exe"),
			BuildTarget.Android
				=> Path.Combine(dir, SafeSegment(product) + ".apk"),
			BuildTarget.iOS
				=> dir,
			_
				=> Path.Combine(dir, SafeSegment(product))
		};

		// 4) 场景：只取 Build Settings 里勾选的
		string[] scenes = EditorBuildSettings.scenes
		                                     .Where(s => s.enabled)
		                                     .Select(s => s.path)
		                                     .ToArray();

		if(scenes.Length == 0) {
			EditorIO.Log(LogType.Error,
			             "BUILD: No enabled scenes in Build Settings, abort. VER={0} PLAT={1}", ver, plat);
			return;
		}

		EditorSceneManager.SaveOpenScenes();

		EditorIO.Log(LogType.Log,
		             "BUILD: start  VER={0} PLAT={1} TARGET={2}\n       output={3}",
		             ver, plat, target, dir);

		BuildPlayerOptions options = new() {
			scenes           = scenes,
			locationPathName = location,
			target           = target,
			targetGroup      = BuildPipeline.GetBuildTargetGroup(target),
			options          = BuildOptions.None
		};

		BuildReport  report  = BuildPipeline.BuildPlayer(options);
		BuildSummary summary = report.summary;

		if(summary.result == BuildResult.Succeeded) {
			EditorIO.Log(LogType.Log,
			             "BUILD: succeeded  VER={0} PLAT={1} size={2} time={3}\n       output={4}",
			             ver, plat, summary.totalSize, summary.totalTime, dir);
		}
		else {
			EditorIO.Log(LogType.Error,
			             "BUILD: {0}  VER={1} PLAT={2} errors={3} warnings={4}\n       output={5}",
			             summary.result, ver, plat, summary.totalErrors, summary.totalWarnings, dir);
		}
	}

	private static string GetPlatformCode(BuildTarget target) => target switch {
		BuildTarget.StandaloneWindows64 => "64",
		BuildTarget.StandaloneWindows   => "8086",
		BuildTarget.Android             => "ANDROID",
		BuildTarget.iOS                 => "IOS",
		_                               => target.ToString().ToLowerInvariant()
	};

	private static string SafeSegment(string raw) {
		if(string.IsNullOrWhiteSpace(raw)) return "App";
		char[]        invalid = Path.GetInvalidFileNameChars();
		StringBuilder sb      = new(raw.Length);
		foreach(char c in raw.Trim())
			sb.Append(invalid.Contains(c) || c == '/' || c == '\\'? '_' : c);
		return sb.ToString();
	}
}
