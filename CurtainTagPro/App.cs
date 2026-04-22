using System;
using System.Reflection;
using Autodesk.Revit.UI;
using Autodesk.Revit.DB;

namespace CurtainTagPro
{
    public class App : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            // Create custom ribbon tab
            string tabName = "CurtainTag Pro";
            try
            {
                application.CreateRibbonTab(tabName);
            }
            catch (Autodesk.Revit.Exceptions.ArgumentException)
            {
                // Tab might already exist
            }

            // Create Ribbon Panel
            RibbonPanel panel = application.CreateRibbonPanel(tabName, "Annotation");

            // Add Main Button
            string thisAssemblyPath = Assembly.GetExecutingAssembly().Location;
            PushButtonData mainButtonData = new PushButtonData(
                "cmdTagCurtain",
                "Tag\nSelected",
                thisAssemblyPath,
                "CurtainTagPro.CmdTagCurtain");
            mainButtonData.ToolTip = "Select a curtain wall to automatically generate stacked dimension annotations.";
            mainButtonData.LargeImage = IconGenerator.CreateTagIcon();
            
            // Add Settings Button
            PushButtonData settingsButtonData = new PushButtonData(
                "cmdSettings",
                "Settings",
                thisAssemblyPath,
                "CurtainTagPro.CmdSettings");
            settingsButtonData.ToolTip = "Configure STC mappings, condition rules, and dimension formatting.";
            settingsButtonData.LargeImage = IconGenerator.CreateSettingsIcon();

            // Add Refresh Button
            PushButtonData refreshButtonData = new PushButtonData(
                "cmdRefresh",
                "Refresh\nTags",
                thisAssemblyPath,
                "CurtainTagPro.CmdRefresh");
            refreshButtonData.ToolTip = "Update previously generated tags to match new settings or model changes.";
            refreshButtonData.LargeImage = IconGenerator.CreateRefreshIcon();

            // Add buttons to the panel
            panel.AddItem(mainButtonData);
            panel.AddItem(settingsButtonData);
            panel.AddItem(refreshButtonData);

            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }
    }
}
