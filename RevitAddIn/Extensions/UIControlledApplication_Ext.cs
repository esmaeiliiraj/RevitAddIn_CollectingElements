using Autodesk.Revit.UI;
using System.Diagnostics;

namespace RevitAddIn.Extensions
{
    public static class UIControlledApplication_Ext
    {
        #region Tab setup
        /// <summary>
        /// Method to add a ribbon tab
        /// </summary>
        /// <param name="uiCtlApp">The UIControlledApplication (Extended)</param>
        /// <param name="tabName">The name of the tab to create.</param>
        /// <returns></returns>
        public static Result Ext_AddRibbonTab(this UIControlledApplication uiCtlApp, string tabName)
        {
            try
            {
                uiCtlApp.CreateRibbonTab(tabName);
                return Result.Succeeded;
            }
            catch
            {
                Debug.WriteLine($"Error: Could not create tab {tabName}");
                return Result.Failed;
            }
        }
        #endregion

        #region Ribbon panel setup
        /// <summary>
        /// Method to create a panel
        /// </summary>
        /// <param name="uiCtlApp">The UIControlledApplication (Extended)</param>
        /// <param name="tabName">The name of the tab to add the panel to.</param>
        /// <param name="panelName">The name of the panel to be created.</param>
        /// <returns></returns>
        public static RibbonPanel Ext_AddRibbonPanel(this UIControlledApplication uiCtlApp, string tabName, string panelName)
        {
            try
            {
                return uiCtlApp.CreateRibbonPanel(tabName, panelName);
            }
            catch
            {

                Debug.WriteLine($"Error: Could not add {panelName} to {tabName}");
                return null;
            }
        }

        #endregion


        #region Getting ribbon panel
        /// <summary>
        /// Method to get a panel
        /// </summary>
        /// <param name="uiCtlApp">The UIControlledApplication (Extended).</param>
        /// <param name="tabName">The name of the desired tab.</param>
        /// <param name="panelName">The name of the panel we are searching for.</param>
        /// <returns></returns>
        public static RibbonPanel GetRibbonPanel(this UIControlledApplication uiCtlApp, string tabName, string panelName)
        {
            var ribbonPanels = uiCtlApp.GetRibbonPanels(tabName);

            foreach (var panel in ribbonPanels)
            {
                if (panel.Name == panelName)
                {
                    return panel;
                }
            }

            return null;
        }
        #endregion
    }
}
