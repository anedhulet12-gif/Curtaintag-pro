using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace CurtainTagPro
{
    [Transaction(TransactionMode.Manual)]
    public class CmdTagCurtain : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIDocument uidoc = commandData.Application.ActiveUIDocument;
            Document doc = uidoc.Document;

            try
            {
                // Prompt user to select Curtain Wall
                Reference selRef = uidoc.Selection.PickObject(ObjectType.Element, new CurtainWallSelectionFilter(), "Select a Curtain Wall to Tag");
                
                Wall cw = doc.GetElement(selRef) as Wall;
                if (cw == null) return Result.Cancelled;

                // Extract Required Text from Wall System and child panels
                string zLevelText = ExtractionEngine.GetOrientation(cw);
                string yLevelText = ExtractionEngine.GetCondition(cw);
                string xLevelText = ExtractionEngine.GetSTCValue(cw);

                using (Transaction t = new Transaction(doc, "Generate Curtain Wall Tags"))
                {
                    t.Start();
                    
                    DimensionBuilder.GenerateTextDimensions(doc, cw, xLevelText, yLevelText, zLevelText);

                    t.Commit();
                }

                return Result.Succeeded;
            }
            catch (Autodesk.Revit.Exceptions.OperationCanceledException)
            {
                return Result.Cancelled;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return Result.Failed;
            }
        }
    }

    public class CurtainWallSelectionFilter : ISelectionFilter
    {
        public bool AllowElement(Element elem)
        {
            if (elem is Wall wall && wall.WallType.Kind == WallKind.Curtain)
            {
                return true;
            }
            return false;
        }

        public bool AllowReference(Reference reference, XYZ position)
        {
            return false;
        }
    }
}
