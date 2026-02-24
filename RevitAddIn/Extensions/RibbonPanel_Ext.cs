using Autodesk.Revit.UI;
using System.Diagnostics;
using ribbonUtils = RevitAddIn.Utilities.Ribbon_Utils;

namespace RevitAddIn.Extensions
{
    public static class RibbonPanel_Ext
    {
        /// <summary>
        /// Creates a PushButton on a RibbonPanel.
        /// </summary>
        /// <param name="panel">This is the ribbon panel to add to (Extended).</param>
        /// <param name="buttonName">Test</param>
        /// <param name="className">Test</param>
        /// <returns></returns>
        public static PushButton Ext_AddPushButton(this RibbonPanel panel, string buttonName, string className)
        {
            // If no panel, return an error
            if (panel is null)
            {
                Debug.WriteLine($"Error: Could not create {buttonName}.");
                return null;
            }

            // Create a data object
            PushButtonData pushButtonData = ribbonUtils.NewPushButtonData(buttonName, className);

            if (panel.AddItem(pushButtonData) is PushButton pushButton)
            {
                return pushButton;
            }
            else
            {
                Debug.WriteLine($"Error: Could not create {buttonName}.");
                return null;
            }
        }


        /// <summary>
        /// Creates a PulldownButton on a RibbonPanel.
        /// </summary>
        /// <param name="panel">This is the ribbon panel to add to (Extended).</param>
        /// <param name="buttonName">Test</param>
        /// <param name="className">Test</param>
        /// <returns>A PulldownButton</returns>
        public static PulldownButton Ext_AddPulldownButton(this RibbonPanel panel, string buttonName, string className)
        {
            // If no panel, return an error
            if (panel is null)
            {
                Debug.WriteLine($"Error: Could not create {buttonName}.");
                return null;
            }

            // Create a data object
            var pulldownButtonData = ribbonUtils.NewPulldownButtonData(buttonName, className);

            if (panel.AddItem(pulldownButtonData) is PulldownButton pulldownButton)
            {
                return pulldownButton;
            }
            else
            {
                Debug.WriteLine($"Error: Could not create {buttonName}.");
                return null;
            }
        }
    }
}
