// SPDX-License-Identifier: MIT

#define JETBRAIN_RIDER
using System.Collections.Generic;
using System.Diagnostics;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;

namespace TPF.Editor {
	[InitializeOnLoad]
	public static class CompilationTime {
		private class TimeRecord {
			public int        Serial { get; }
			public Stopwatch? Watch  { get; set; }

			public TimeRecord(int serial, Stopwatch watch) {
				Serial = serial;
				Watch  = watch;
			}
		}

		private static readonly Dictionary<object, TimeRecord> _records = new();
		private static readonly object                         _lock    = new();

		static CompilationTime() {
			CompilationPipeline.compilationStarted -= Started;
			CompilationPipeline.compilationStarted += Started;

			CompilationPipeline.compilationFinished -= Stopped;
			CompilationPipeline.compilationFinished += Stopped;
		}

		private static void Started(object obj) {
			lock(_lock) {
				int serial = EditorPrefs.GetInt(EditorPrefsKey.COMPILE_TIME, 0);

				_records.Add(obj, new TimeRecord(serial, Stopwatch.StartNew()));

				EditorIO.Log(LogType.Log, "Compiler: Start <color=#{0}>#{1}</color>", ColorUtility.ToHtmlStringRGB(Color.softYellow), serial);
			}
		}

		private static void Stopped(object obj) {
			lock(_lock) {
				if(!_records.TryGetValue(obj, out TimeRecord? record) || record == null) {
					EditorIO.Log(LogType.Warning, "Compiler: Finish but <color=#{0}>REFERENCE MISSING</color>", ColorUtility.ToHtmlStringRGB(Color.crimson));

					return;
				}

				if(record.Watch == null) {
					EditorIO.Log(LogType.Error, "Compiler: Invalid Task <color=#{0}>#{1}</color>", ColorUtility.ToHtmlStringRGB(Color.softYellow), record.Serial);
					_records.Remove(obj);
					return;
				}

				record.Watch.Stop();

				int    serial     = record.Serial;
				double elapsedSec = record.Watch.Elapsed.TotalSeconds;
				double elapsedMS  = record.Watch.Elapsed.TotalMilliseconds;

				record.Watch.Reset();
				record.Watch = null;

				_records.Remove(obj);

				EditorPrefs.SetInt(EditorPrefsKey.COMPILE_TIME, serial + 1);

				EditorIO.Log(LogType.Log, "Compiler: Finish <color=#{0}>#{1}</color>. DUR: <color=#{0}>{2:F2} s</color> (<color=#{0}>{3:F3} ms</color>)", ColorUtility.ToHtmlStringRGB(Color.softYellow), serial, elapsedSec, elapsedMS);
			}
		}
	}
}
