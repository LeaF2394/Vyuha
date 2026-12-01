// SPDX-License-Identifier: MIT

using System;
using System.Globalization;
using System.Text.Json;
using TPF.Core.Api;

namespace TPF.Core;

[Serializable]
public readonly record struct AppVersion(
	int  Major,
	int  Minor,
	int  Patch,
	bool IsSnapshot = false) : IVersion {
	public AppVersion(int major, int minor, bool isSnapshot = false)
		: this(major, minor, isSnapshot? 1 : 0, isSnapshot) { }

	public static AppVersion Class { get; } = new(0, 1, 0);

	public string Release()  => $"{Major}.{Minor}.{Patch}";
	public string Snapshot() => $"{Major}.{Minor}-SNAPSHOT-{Patch}";

	public override string ToString() => IsSnapshot? Snapshot() : Release();

	public IVersion Release(string  version) => Parse(version, isSnapshot: false);
	public IVersion Snapshot(string version) => Parse(version, isSnapshot: true);

	private sealed record VersionDto(int Major, int Minor, int Patch, bool Snapshot);

	public string Json() => JsonSerializer.Serialize(
		new VersionDto(Major, Minor, Patch, IsSnapshot));

	public IVersion Json(string json) {
		VersionDto dto = JsonSerializer.Deserialize<VersionDto>(json)
		              ?? throw new FormatException("JSON is not a valid version object");
		return new AppVersion(dto.Major, dto.Minor, dto.Patch, dto.Snapshot);
	}

	public AppVersion Build() => this with { Patch = Patch + 1 };

	public AppVersion UpdateMinor() => this with {
		Minor = Minor + 1,
		Patch = IsSnapshot? 1 : 0
	};

	public AppVersion UpdateMajor() => this with {
		Major = Major + 1,
		Minor = 0,
		Patch = IsSnapshot? 1 : 0
	};

	public AppVersion ToSnapshot() => this with { IsSnapshot = true, Patch = 1 };
	public AppVersion ToRelease()  => this with { IsSnapshot = false, Patch = 0 };

	private static AppVersion Parse(string version, bool isSnapshot) {
		if(string.IsNullOrWhiteSpace(version))
			throw new ArgumentException("Version number cannot be empty", nameof(version));

		string text         = version.Trim();
		int    defaultPatch = isSnapshot? 1 : 0;

		const string mark = "-SNAPSHOT";
		int          i    = text.IndexOf(mark, StringComparison.OrdinalIgnoreCase);
		if(i >= 0) {
			if(!isSnapshot)
				throw new FormatException($"The official version should not have the SNAPSHOT label: {version}");

			string tail                      = text[( i + mark.Length )..].TrimStart('-');
			if(tail.Length > 0) defaultPatch = ParseInt(tail, version);
			text = text[..i];
		}

		string[] parts = text.Split('.');
		if(parts.Length is < 2 or > 3)
			throw new FormatException($"The version format should be X.Y.Z or X.Y-SNAPSHOT-Z, but it is actually: {version}");

		int major = ParseInt(parts[0], version);
		int minor = ParseInt(parts[1], version);
		int patch = parts.Length == 3? ParseInt(parts[2], version) : defaultPatch;

		return new AppVersion(major, minor, patch, isSnapshot);
	}

	private static int ParseInt(string s, string raw)
		=> int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out int n) && n >= 0
			   ? n
			   : throw new FormatException($"Version number contains invalid digits '{s}': {raw}");
}
