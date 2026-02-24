using Autodesk.Revit.UI;
using System.Diagnostics;
using ribbonUtils = RevitAddIn.Utilities.Ribbon_Utils;

namespace RevitAddIn.Extensions
{
    public static class PulldownButton_Ext
    {
        #region Button creation
        /// <summary>
        /// Creates a PushButton on a PulldownButton.
        /// </summary>
        /// <param name="pulldownButton">This is the PulldownButton to add to (Extended).</param>
        /// <param name="buttonName">Test</param>
        /// <param name="className">Test</param>
        /// <returns>A PushButton</returns>
        public static PushButton Ext_AddPushButton(this PulldownButton pulldownButton, string buttonName, string className)
        {
            // If no panel, return an error
            if (pulldownButton is null)
            {
                Debug.WriteLine($"Error: Could not add {buttonName} to pulldown.");
                return null;
            }

            // Create a data object
            PushButtonData pushButtonData = ribbonUtils.NewPushButtonData(buttonName, className);

            if (pulldownButton.AddPushButton(pushButtonData) is PushButton pushButton)
            {
                return pushButton;
            }
            else
            {
                Debug.WriteLine($"Error: Could not add {buttonName} to pulldown.");
                return null;
            }
        }
        #endregion
    }
}
