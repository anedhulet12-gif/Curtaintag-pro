using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace CurtainTagPro
{
    [Transaction(TransactionMode.Manual)]
    public class CmdSettings : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            try
            {
                Document doc = commandData.Application.ActiveUIDocument?.Document;
                List<string> dimTypes = new List<string>();

                if (doc != null)
                {
                    dimTypes = new FilteredElementCollector(doc)
                        .OfClass(typeof(DimensionType))
                        .Cast<DimensionType>()
                        .Where(dt => dt.StyleType == DimensionStyleType.Linear)
                        .Select(dt => dt.Name)
                        .OrderBy(n => n)
                        .Distinct()
                        .ToList();
                }

                SettingsWindow window = new SettingsWindow(dimTypes);
                // To allow WPF windows in Revit safely:
                System.Windows.Interop.WindowInteropHelper helper = new System.Windows.Interop.WindowInteropHelper(window)
                {
                    Owner = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle
                };
                window.ShowDialog();
                return Result.Succeeded;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }
    }
}
