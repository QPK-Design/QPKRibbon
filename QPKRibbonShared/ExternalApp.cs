using System;
using System.IO;
using System.Linq;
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

                // AddKeynoteManagerButton(generalPanel);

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

        //private static void AddKeynoteManagerButton(RibbonPanel panel)
        //{
        //    string assemblyPath = typeof(QPK_Keynote_Manager.ShowMainWindowCommand).Assembly.Location;
        //    string className = typeof(QPK_Keynote_Manager.ShowMainWindowCommand).FullName;

        //    PushButtonData buttonData = new PushButtonData(
        //        "QPK_KeynoteManager",
        //        "Keynote\nManager",
        //        assemblyPath,
        //        className
        //    );

        //    buttonData.ToolTip = "Open the QPK Keynote Manager.";

        //    string uiAssemblyFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
        //    string imagePath = Path.Combine(uiAssemblyFolder, "Resources", "QPKKNM_32.png");

        //    if (File.Exists(imagePath))
        //    {
        //        buttonData.LargeImage = LoadPng(imagePath);
        //    }

        //    panel.AddItem(buttonData);
        //}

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