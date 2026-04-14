using System;
using System.IO;
using System.Reflection;
using System.Windows.Media.Imaging;
using Autodesk.Revit.UI;

namespace QPKRibbon
{
    public class ExternalApp : IExternalApplication
    {
        private const string TabName = "QPK";

        public Result OnStartup(UIControlledApplication application)
        {
            try
            {
                CreateRibbonTabIfNeeded(application);

                RibbonPanel generalPanel = GetOrCreatePanel(application, TabName, "QPK Addins");

                AddKeynoteManagerButton(generalPanel);
                AddWorksetManagerButton(generalPanel);
                AddSmallLinesButton(generalPanel);

                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("QPK Ribbon Startup Error", ex.ToString());
                return Result.Failed;
            }
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }

        private static void CreateRibbonTabIfNeeded(UIControlledApplication application)
        {
            try
            {
                application.CreateRibbonTab(TabName);
            }
            catch
            {
                // Tab likely already exists
            }
        }

        private static RibbonPanel GetOrCreatePanel(UIControlledApplication application, string tabName, string panelName)
        {
            foreach (RibbonPanel panel in application.GetRibbonPanels(tabName))
            {
                if (string.Equals(panel.Name, panelName, StringComparison.OrdinalIgnoreCase))
                    return panel;
            }

            return application.CreateRibbonPanel(tabName, panelName);
        }

        private static void AddKeynoteManagerButton(RibbonPanel panel)
        {
            string ribbonFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
            string assemblyPath = Path.Combine(ribbonFolder, "QPKFindReplace.dll");
            string className = "QPK_Keynote_Manager.ShowMainWindowCommand";

            PushButtonData buttonData = new PushButtonData(
                "QPK_KeynoteManager",
                "Keynote\nManager",
                assemblyPath,
                className
            );

            buttonData.ToolTip = "Open the QPK Keynote Manager.";

            string imagePath = Path.Combine(ribbonFolder, "Resources", "QPKKNM_32.png");

            if (File.Exists(imagePath))
            {
                buttonData.LargeImage = LoadPng(imagePath);
            }

            panel.AddItem(buttonData);
        }

        private static void AddWorksetManagerButton(RibbonPanel panel)
        {
            string ribbonFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
            string assemblyPath = Path.Combine(ribbonFolder, "QPKSmallAddins.dll");
            string className = "QPKSmallAddins.WorksetPreloader";

            PushButtonData buttonData = new PushButtonData(
                "QPK_WorksetManager",
                "Workset\nManager",
                assemblyPath,
                className
            );

            buttonData.ToolTip = "Create the predefined QPK worksets in the current model.";

            string imagePath = Path.Combine(ribbonFolder, "Resources", "QPKWorksets_32.png");

            if (File.Exists(imagePath))
            {
                buttonData.LargeImage = LoadPng(imagePath);
            }

            panel.AddItem(buttonData);
        }

        private static void AddSmallLinesButton(RibbonPanel panel)
        {
            string ribbonFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
            string assemblyPath = Path.Combine(ribbonFolder, "QPKSmallAddins.dll");
            string className = "QPKSmallAddins.ShowSmallLinesWindowCommand";

            PushButtonData buttonData = new PushButtonData(
                "QPK_SmallLines",
                "Small\nLines",
                assemblyPath,
                className
            );

            buttonData.ToolTip = "Select lines in the model and open the Small Lines Finder.";

            string imagePath = Path.Combine(ribbonFolder, "Resources", "QPKSmallLines_32.png");

            if (File.Exists(imagePath))
            {
                buttonData.LargeImage = LoadPng(imagePath);
            }

            panel.AddItem(buttonData);
        }

        private static BitmapImage LoadPng(string path)
        {
            BitmapImage image = new BitmapImage();
            image.BeginInit();
            image.UriSource = new Uri(path, UriKind.Absolute);
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();
            image.Freeze();
            return image;
        }
    }
}