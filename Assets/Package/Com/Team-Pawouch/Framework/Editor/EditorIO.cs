// SPDX-License-Identifier: MIT

#define JETBRAIN_RIDER
using System;
using System.Collections.Generic;
using System.Globalization;
#if JETBRAIN_RIDER
using JetBrains.Annotations;
#endif
using UnityEngine;

namespace TPF.Editor {
#if UNITY_6000_4_OR_NEWER
	public static class EditorIO {
		public static Dictionary<LogType, Color> ColorPalettes { get; } = new() {
			{ LogType.Error, Color.crimson },
			{ LogType.Warning, Color.coral },
			{ LogType.Assert, Color.deepPink },
			{ LogType.Log, Color.cornflowerBlue },
			{ LogType.Exception, Color.orangeRed },
		};

#if JETBRAIN_RIDER
		[StringFormatMethod("format")]
#endif
		[HideInCallstack]
		public static void Log(LogType type, string format, params object[] args) {
			string time      = string.Format(CultureInfo.InvariantCulture, "<color=#{0}>{1:HH:mm:ss.fff}</color>", ColorUtility.ToHtmlStringRGB(Color.gray4), DateTime.UtcNow);
			string formatted = string.Format(CultureInfo.InvariantCulture, format,                                 args);

			Color color = ColorPalettes[type];

			string lvl = $"<color=#{ColorUtility.ToHtmlStringRGB(color)}>[{type.ToString()}]</color>";

			Debug.unityLogger.Log(type, $"{time} {lvl} {formatted}");
		}
	}
#endif
}
