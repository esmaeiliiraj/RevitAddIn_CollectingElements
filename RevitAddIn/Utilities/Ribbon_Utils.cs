using System.Diagnostics;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Autodesk.Revit.UI;

namespace RevitAddIn.Utilities
{
    public static class Ribbon_Utils
    {
        /// <summary>
        /// Create a PushButtonData object.
        /// </summary>
        /// <param name="panel">This is the ribbon panel to add to (Extended).</param>
        /// <param name="buttonName">The name the user sees.</param>
        /// <param name="className">The full class name the button runs.</param>
        /// <returns>A PushButtonData object.</returns>
        public static PushButtonData NewPushButtonData(string buttonName, string className)
        {
            // Get our base name
            var baseName = CommandToBaseName(className);

			// Create a data object
            PushButtonData pushButtonData = new PushButtonData(baseName, buttonName, Globals.AssemblyPath, className);

			// Set the values
            pushButtonData.ToolTip = LookupTooltip(baseName);
            pushButtonData.Image = GetIcon(baseName, resolution: 16);
            pushButtonData.LargeImage = GetIcon(baseName, resolution: 32);

			// Return the object
			return pushButtonData;
        }

        /// <summary>
        /// Create a PulldownButtonData object.
        /// </summary>
        /// <param name="panel">This is the ribbon panel to add to (Extended).</param>
        /// <param name="buttonName">The name the user sees.</param>
        /// <param name="className">The full class name the button runs.</param>
        /// <returns>A PulldownButtonData object.</returns>
        public static PulldownButtonData NewPulldownButtonData(string buttonName, string className)
        {
            // Get our base name
            var baseName = CommandToBaseName(className);

            // Create a data object
            PulldownButtonData pulldownButtonData = new PulldownButtonData(baseName, buttonName);

            // Set the values
            pulldownButtonData.ToolTip = LookupTooltip(baseName);
            pulldownButtonData.Image = GetIcon(baseName, resolution: 16);
            pulldownButtonData.LargeImage = GetIcon(baseName, resolution: 32);

            // Return the object
            return pulldownButtonData;
        }


        // Method to get base name
        public static string CommandToBaseName(string commandName)
		{
			return commandName.Replace("RevitAddIn.Cmds_", "").Replace(".Cmd", "");
		}

		// Method to get a value from a dictionary key
		public static string LookupTooltip(string key, string failValue = null)
		{
			failValue ??= "No tooltip was found.";

			if (Globals.Tooltips.TryGetValue(key, out string value))
			{
				return value;
			}

			return failValue;
		}

		// Method to get an icon as an image source
		public static ImageSource GetIcon(string baseName, int resolution = 32)
		{
			var resourcePath = $"RevitAddIn.Resources.Icons{resolution}.{baseName}{resolution}.png";

			using(var stream = Globals.Assembly.GetManifestResourceStream(resourcePath))
			{
				if (stream is null) { return null; }

				var decoder = new PngBitmapDecoder(
					stream,
					BitmapCreateOptions.PreservePixelFormat,
					BitmapCacheOption.Default);

				if (decoder.Frames.Count > 0)
				{
					return decoder.Frames.First();
				}
				else
				{
					return null;
				}
			}
		}
    }
}
