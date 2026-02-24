// System
using System.Reflection;
using Autodesk.Revit.UI;
using RevitAddIn.Extensions;
using ribbonUtils = RevitAddIn.Utilities.Ribbon_Utils;

// This application belongs to the root name space
namespace RevitAddIn
{
    // Implementing the interface
    public class Application : IExternalApplication
    {
        // This will run on startup
        public Result OnStartup(UIControlledApplication uiCtlApp)
        {
            // Collect the controlled application
            var ctlApp = uiCtlApp.ControlledApplication;
            var assembly = Assembly.GetExecutingAssembly();
            var assemblyPath = assembly.Location;

            // Registering globals
            Globals.RegisterProperties(uiCtlApp);
            Globals.RegisterTooltips("RevitAddIn.Resources.Files.Tooltips");

            #region Ribbon setup

            // Add ribbon tab
            uiCtlApp.Ext_AddRibbonTab(Globals.AddinName);

            // Create panel
            var panelGeneral = uiCtlApp.Ext_AddRibbonPanel(Globals.AddinName, "General");

            // Add button to panel
            var buttonTest = panelGeneral.Ext_AddPushButton("Testing", "RevitAddIn.Cmds_Button.Cmd_Button");

            // Add pulldownbutton to panel
            var pulldownTest = panelGeneral.Ext_AddPulldownButton("PullDown", "RevitAddIn.Cmds_PullDown");

            // Add buttons to pulldown
            pulldownTest.Ext_AddPushButton("Button 1", "RevitAddIn.Cmds_PullDown.Cmd_1Button");
            pulldownTest.Ext_AddPushButton("Button 2", "RevitAddIn.Cmds_PullDown.Cmd_2Button");
            pulldownTest.Ext_AddPushButton("Button 3", "RevitAddIn.Cmds_PullDown.Cmd_3Button");

            #region Stacking items
            //// Adding items in a stacked way
            //// Create data objects for the stack
            //var stack1Data = ribbonUtils.NewPulldownButtonData("Stack 1", "RevitAddIn.Cmds_PullDown");
            //var stack2Data = ribbonUtils.NewPulldownButtonData("Stack 2", "RevitAddIn.Cmds_PullDown");
            //var stack3Data = ribbonUtils.NewPulldownButtonData("Stack 3", "RevitAddIn.Cmds_PullDown");

            //// Create the stack
            //var stack = panelGeneral.AddStackedItems(stack1Data, stack2Data, stack3Data);
            //var pulldownStack1 = stack[0] as PulldownButton;
            //var pulldownStack2 = stack[1] as PulldownButton;
            //var pulldownStack3 = stack[2] as PulldownButton;

            //// Add buttons to stacked pulldowns
            //pulldownStack1.Ext_AddPushButton("Button 1", "RevitAddIn.Cmds_PullDown.Cmd_1Button");
            //pulldownStack2.Ext_AddPushButton("Button 1", "RevitAddIn.Cmds_PullDown.Cmd_1Button");
            //pulldownStack3.Ext_AddPushButton("Button 1", "RevitAddIn.Cmds_PullDown.Cmd_1Button");
            #endregion

            #endregion

            // Final return
            return Result.Succeeded;
        }

        // This will run on shutdown
        public Result OnShutdown(UIControlledApplication uiCtlApp)
        {
            return Result.Succeeded;
        }
    }
}