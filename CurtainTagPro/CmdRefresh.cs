using System;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace CurtainTagPro
{
    [Transaction(TransactionMode.Manual)]
    public class CmdRefresh : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            try
            {
                using (Transaction t = new Transaction(doc, "Refresh Curtain Tags"))
                {
                    t.Start();
                    
                    // Collect all curtain walls in current view (or document, let's use view)
                    FilteredElementCollector collector = new FilteredElementCollector(doc, doc.ActiveView.Id)
                        .OfCategory(BuiltInCategory.OST_Walls)
                        .OfClass(typeof(Wall));

                    int refreshedCount = 0;

                    foreach (Wall cw in collector)
                    {
                        if (cw.WallType.Kind != WallKind.Curtain) continue;

                        System.Collections.Generic.IList<ElementId> dims = TagTracker.GetDimensionIds(cw);
                        if (dims.Count > 0)
                        {
                            // Delete old dimensions
                            foreach(ElementId dimId in dims)
                            {
                                if (doc.GetElement(dimId) != null)
                                {
                                    doc.Delete(dimId);
                                }
                            }
                            TagTracker.ClearDimensionIds(cw);

                            // Re-tag
                            string zLevelText = ExtractionEngine.GetOrientation(cw);
                            string yLevelText = ExtractionEngine.GetCondition(cw);
                            string xLevelText = ExtractionEngine.GetSTCValue(cw);

                            DimensionBuilder.GenerateTextDimensions(doc, cw, xLevelText, yLevelText, zLevelText);
                            refreshedCount++;
                        }
                    }

                    t.Commit();
                    
                    TaskDialog.Show("Refresh Complete", $"Successfully refreshed {refreshedCount} curtain wall tags.");
                }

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
