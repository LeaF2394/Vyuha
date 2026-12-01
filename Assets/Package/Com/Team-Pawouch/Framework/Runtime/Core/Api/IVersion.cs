// SPDX-License-Identifier: MIT

namespace TPF.Core.Api;

public interface IVersion {
	int Major { get; }
	int Minor { get; }
	int Patch { get; }

	string Release();
	string Snapshot();

	IVersion Release(string  version);
	IVersion Snapshot(string version);

	string   Json();
	IVersion Json(string json);
}
