namespace UIWidgets
{
	using System;
	using System.Collections;
	using System.Collections.Generic;
	using UnityEngine;
	using UnityEngine.UI;

	/// <summary>
	/// Utilities.
	/// </summary>
	[Obsolete("Replaced with Utilities class.")]
	public static class Utilites
	{
		/// <summary>
		/// Finds the canvas.
		/// </summary>
		/// <returns>The canvas.</returns>
		/// <param name="currentObject">Current object.</param>
		[Obsolete("Replaced with UtilitiesUI.FindCanvas().")]
		public static Transform FindCanvas(Transform currentObject)
		{
			return UtilitiesUI.FindCanvas(currentObject);
		}

		/// <summary>
		/// Finds the topmost canvas.
		/// </summary>
		/// <returns>The canvas.</returns>
		/// <param name="currentObject">Current object.</param>
		[Obsolete("Replaced with UtilitiesUI.FindTopmostCanvas().")]
		public static Transform FindTopmostCanvas(Transform currentObject)
		{
			return UtilitiesUI.FindTopmostCanvas(currentObject);
		}

		/// <summary>
		/// Calculates the drag position.
		/// </summary>
		/// <returns>The drag position.</returns>
		/// <param name="screenPosition">Screen position.</param>
		/// <param name="canvas">Canvas.</param>
		/// <param name="canvasRect">Canvas RectTransform.</param>
		[Obsolete("Replaced with UtilitiesUI.CalculateDragPosition().")]
		public static Vector3 CalculateDragPosition(Vector3 screenPosition, Canvas canvas, RectTransform canvasRect)
		{
			return UtilitiesUI.CalculateDragPosition(screenPosition, canvas, canvasRect);
		}

		/// <summary>
		/// Updates the layout.
		/// </summary>
		/// <param name="layout">Layout.</param>
		[Obsolete("Use LayoutUtilities.UpdateLayout() instead.")]
		public static void UpdateLayout(LayoutGroup layout)
		{
			LayoutUtilities.UpdateLayout(layout);
		}

		/// <summary>
		/// Get top left corner position of specified RectTransform.
		/// </summary>
		/// <param name="rect">RectTransform.</param>
		/// <returns>Top left corner position.</returns>
		[Obsolete("Replaced with UtilitiesRectTransform.GetTopLeftCorner().")]
		public static Vector2 GetTopLeftCorner(RectTransform rect)
		{
			return UtilitiesRectTransform.GetTopLeftCorner(rect);
		}

		/// <summary>
		/// Set top left corner position of specified RectTransform.
		/// </summary>
		/// <param name="rect">RectTransform.</param>
		/// <param name="position">Top left corner position.</param>
		[Obsolete("Replaced with UtilitiesRectTransform.SetTopLeftCorner().")]
		public static void SetTopLeftCorner(RectTransform rect, Vector2 position)
		{
			UtilitiesRectTransform.SetTopLeftCorner(rect, position);
		}

		/// <summary>
		/// Determines if slider is horizontal.
		/// </summary>
		/// <returns><c>true</c> if slider is horizontal; otherwise, <c>false</c>.</returns>
		/// <param name="slider">Slider.</param>
		[Obsolete("Replaced with UtilitiesUI.IsHorizontal().")]
		public static bool IsHorizontal(Slider slider)
		{
			return UtilitiesUI.IsHorizontal(slider);
		}

		/// <summary>
		/// Determines if scrollbar is horizontal.
		/// </summary>
		/// <returns><c>true</c> if scrollbar is horizontal; otherwise, <c>false</c>.</returns>
		/// <param name="scrollbar">Scrollbar.</param>
		[Obsolete("Replaced with UtilitiesUI.IsHorizontal().")]
		public static bool IsHorizontal(Scrollbar scrollbar)
		{
			return UtilitiesUI.IsHorizontal(scrollbar);
		}

		/// <summary>
		/// Is two float values is nearly equal?
		/// </summary>
		/// <param name="a">First value.</param>
		/// <param name="b">Second value.</param>
		/// <param name="epsilon">Epsilon.</param>
		/// <returns>true if two float values is nearly equal; otherwise false.</returns>
		[Obsolete("Replaced with Mathf.Approximately(a, b)")]
		public static bool NearlyEqual(float a, float b, float epsilon)
		{
			return Mathf.Approximately(a, b);
		}

		/// <summary>
		/// Default handle for the property changed event.
		/// </summary>
		/// <param name="sender">Sender.</param>
		/// <param name="e">Event arguments.</param>
		[Obsolete("Replaced with Utilities.DefaultPropertyHandler().")]
		public static void DefaultPropertyHandler(object sender, System.ComponentModel.PropertyChangedEventArgs e)
		{
			// do nothing
		}

		/// <summary>
		/// Default handle for the changed event.
		/// </summary>
		[Obsolete("Replaced with Utilities.DefaultHandler().")]
		public static void DefaultHandler()
		{
			// do nothing
		}
		

		#region Obsolete Input
		
		#endregion

		#region Obsolete Time

		/// <summary>
		/// Function to get time to use with animations.
		/// Can be replaced with custom function.
		/// </summary>
		[Obsolete("Replaced with UtilitiesTime.GetTime().")]
		public static readonly Func<bool, float> GetTime = UtilitiesTime.DefaultGetTime;

		/// <summary>
		/// Function to get unscaled time to use by widgets.
		/// Can be replaced with custom function.
		/// </summary>
		[Obsolete("Replaced with UtilitiesTime.GetTime(true)")]
		public static readonly Func<float> GetUnscaledTime = UtilitiesTime.DefaultGetUnscaledTime;

		/// <summary>
		/// Function to get delta time to use with animations.
		/// Can be replaced with custom function.
		/// </summary>
		[Obsolete("Replaced with UtilitiesTime.GetDeltaTime().")]
		public static readonly Func<bool, float> GetDeltaTime = UtilitiesTime.DefaultGetDeltaTime;

		/// <summary>
		/// Default GetTime function from the default Time class.
		/// </summary>
		/// <param name="unscaledTime">Return unscaled time.</param>
		/// <returns>Time.</returns>
		[Obsolete("Replaced with UtilitiesTime.DefaultGetTime().")]
		public static float DefaultGetTime(bool unscaledTime)
		{
			return UtilitiesTime.DefaultGetTime(unscaledTime);
		}

		/// <summary>
		/// Default GetUnscaledTime function.
		/// </summary>
		/// <returns>Default Time.unscaledTime.</returns>
		[Obsolete("Replaced with UtilitiesTime.DefaultGetUnscaledTime().")]
		public static float DefaultGetUnscaledTime()
		{
			return UtilitiesTime.DefaultGetUnscaledTime();
		}

		/// <summary>
		/// Default GetDeltaTime function from the default Time class.
		/// </summary>
		/// <param name="unscaledTime">Return unscaled delta time.</param>
		/// <returns>Delta Time.</returns>
		[Obsolete("Replaced with UtilitiesTime.DefaultGetDeltaTime().")]
		public static float DefaultGetDeltaTime(bool unscaledTime)
		{
			return UtilitiesTime.DefaultGetDeltaTime(unscaledTime);
		}

		/// <summary>
		/// Suspends the coroutine execution for the given amount of seconds using unscaled time.
		/// </summary>
		/// <param name="seconds">Delay in seconds.</param>
		/// <returns>Yield instruction to wait.</returns>
		[Obsolete("Replaced with UtilitiesTime.Wait(seconds, true).")]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "HAA0401:Possible allocation of reference type enumerator", Justification = "Enumerator is reusable.")]
		public static IEnumerator WaitForSecondsUnscaled(float seconds)
		{
			return UtilitiesTime.Wait(seconds, true);
		}

		/// <summary>
		/// Check how much time takes to run specified action.
		/// </summary>
		/// <param name="action">Action.</param>
		/// <param name="log">Text to add to log.</param>
		[Obsolete("Replaced with UtilitiesTime.CheckRunTime().")]
		public static void CheckRunTime(Action action, string log = "")
		{
			UtilitiesTime.CheckRunTime(action, log);
		}
		#endregion

		#region Obsolete color

		/// <summary>
		/// Convert specified color to RGB hex.
		/// </summary>
		/// <returns>RGB hex.</returns>
		/// <param name="c">Color.</param>
		[Obsolete("Replaced with UtilitiesColor.RGB2Hex().")]
		public static string RGB2Hex(Color32 c)
		{
			return UtilitiesColor.RGB2Hex(c);
		}

		/// <summary>
		/// Convert specified color to RGBA hex.
		/// </summary>
		/// <returns>RGBA hex.</returns>
		/// <param name="c">Color.</param>
		[Obsolete("Replaced with UtilitiesColor.RGBA2Hex().")]
		public static string RGBA2Hex(Color32 c)
		{
			return UtilitiesColor.RGBA2Hex(c);
		}

		/// <summary>
		/// Converts the string representation of a number to its Byte equivalent. A return value indicates whether the conversion succeeded or failed.
		/// </summary>
		/// <returns><c>true</c> if hex was converted successfully; otherwise, <c>false</c>.</returns>
		/// <param name="hex">A string containing a number to convert.</param>
		/// <param name="result">When this method returns, contains the 8-bit unsigned integer value equivalent to the number contained in s if the conversion succeeded, or zero if the conversion failed. The conversion fails if the s parameter is null or String.Empty, is not of the correct format, or represents a number less than MinValue or greater than MaxValue. This parameter is passed uninitialized; any value originally supplied in result will be overwritten.</param>
		[Obsolete("Replaced with UtilitiesColor.TryParseHex().")]
		public static bool TryParseHex(string hex, out byte result)
		{
			return UtilitiesColor.TryParseHex(hex, out result);
		}

		/// <summary>
		/// Converts the string representation of a color to its Color equivalent. A return value indicates whether the conversion succeeded or failed.
		/// </summary>
		/// <returns><c>true</c> if hex was converted successfully; otherwise, <c>false</c>.</returns>
		/// <param name="hex">A string containing a color to convert.</param>
		/// <param name="result">When this method returns, contains the color value equivalent to the color contained in hex if the conversion succeeded, or Color.black if the conversion failed. The conversion fails if the hex parameter is null or String.Empty, is not of the correct format. This parameter is passed uninitialized; any value originally supplied in result will be overwritten.</param>
		[Obsolete("Use ColorUtility.TryParseHtmlString().")]
		public static bool TryHexToRGBA(string hex, out Color32 result)
		{
			return UtilitiesColor.TryHexToRGBA(hex, out result);
		}
		#endregion

		#region Obsolete Editor
		#endregion
	}
}