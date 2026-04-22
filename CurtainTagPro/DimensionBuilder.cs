using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Revit.DB;

namespace CurtainTagPro
{
    public static class DimensionBuilder
    {
        // ── Gap calculation ───────────────────────────────────────────────────
        private static double GapFeet(double gapMM, int viewScale)
        {
            double computed = (gapMM / 25.4 / 12.0) * viewScale;
            return Math.Max(computed, 5.0); 
        }

        public static void GenerateTextDimensions(Document doc, Wall cw,
                                                  string xText, string yText, string zText)
        {
            View view = doc.ActiveView;
            Options opt = new Options
            {
                ComputeReferences = true,
                IncludeNonVisibleObjects = true,
                View = view
            };

            LocationCurve locCurve = cw.Location as LocationCurve;
            Line baseLine = locCurve?.Curve as Line;
            if (baseLine == null) return;

            XYZ wallDir = baseLine.Direction.Normalize();
            XYZ origin = baseLine.GetEndPoint(0);

            // ── End-cap references ────────────────────────────────────────────
            // We use the host wall faces for the ends as they are the most stable
            var hostFaces = GetFacesParallelToDir(cw, wallDir, origin, opt);
            if (hostFaces.Count < 2)
                throw new Exception("Cannot find curtain wall end-face references.");

            hostFaces.Sort((a, b) => a.pos.CompareTo(b.pos));
            Reference startRef = hostFaces.First().fref;
            Reference endRef = hostFaces.Last().fref;

            ReferenceArray overallRefs = new ReferenceArray();
            overallRefs.Append(startRef);
            overallRefs.Append(endRef);

            // ── Vertical positioning ──────────────────────────────────────────
            BoundingBoxXYZ bb = cw.get_BoundingBox(null);
            double topZ = bb != null ? bb.Max.Z : (baseLine.GetEndPoint(0).Z);
            XYZ upDir = view.UpDirection.Normalize();

            XYZ p0 = new XYZ(baseLine.GetEndPoint(0).X, baseLine.GetEndPoint(0).Y, topZ);
            XYZ p1 = new XYZ(baseLine.GetEndPoint(1).X, baseLine.GetEndPoint(1).Y, topZ);

            AppConfig config = ConfigManager.Load();
            double gapFt = GapFeet(config.DimensionRowGapMM, view.Scale);
            DimensionType dimType = GetDimType(doc, config.SelectedDimensionTypeName);

            // ── Row Z (Orientation) ───────────────────────────────────────────
            XYZ offsetZ = upDir.Multiply(gapFt * 3);
            Line zLine = Line.CreateBound(p0.Add(offsetZ), p1.Add(offsetZ));
            
            Dimension dimZ = doc.Create.NewDimension(view, zLine, overallRefs);
            if (dimType != null) dimZ.DimensionType = dimType;
            dimZ.ValueOverride = zText;

            // ── Row Y (Condition) ─────────────────────────────────────────────
            XYZ offsetY = upDir.Multiply(gapFt * 2);
            Line yLine = Line.CreateBound(p0.Add(offsetY), p1.Add(offsetY));
            
            Dimension dimY = doc.Create.NewDimension(view, yLine, overallRefs);
            if (dimType != null) dimY.DimensionType = dimType;
            dimY.ValueOverride = yText;

            // ── Row X (STC Combined) ──────────────────────────────────────────
            // Reverting to the combined "STC 36 / STC 38" approach as requested.
            // This is more stable as it only uses the 2 end-references.
            XYZ offsetX = upDir.Multiply(gapFt * 1);
            Line xLine = Line.CreateBound(p0.Add(offsetX), p1.Add(offsetX));
            
            Dimension dimX = doc.Create.NewDimension(view, xLine, overallRefs);
            if (dimType != null) dimX.DimensionType = dimType;

            List<STCZone> zones = ExtractionEngine.GetSTCZones(cw);
            if (zones.Count > 1)
            {
                // Join all labels with a slash
                dimX.ValueOverride = string.Join(" / ", zones.Select(z => z.Label));
            }
            else
            {
                dimX.ValueOverride = ExtractionEngine.GetSTCValue(cw);
            }

            TagTracker.SaveDimensionIds(cw, new List<ElementId> { dimZ.Id, dimY.Id, dimX.Id });
        }

        private static List<(double pos, Reference fref)> GetFacesParallelToDir(
            Element elem, XYZ wallDir, XYZ origin, Options opt)
        {
            var result = new List<(double pos, Reference fref)>();
            GeometryElement geomElem = elem.get_Geometry(opt);
            if (geomElem == null) return result;

            ProcessGeometry(geomElem, wallDir, origin, result);
            return result;
        }

        private static void ProcessGeometry(
            IEnumerable<GeometryObject> geomObjects,
            XYZ wallDir, XYZ origin,
            List<(double pos, Reference fref)> result)
        {
            foreach (GeometryObject obj in geomObjects)
            {
                if (obj is Solid solid)
                {
                    foreach (Face face in solid.Faces)
                    {
                        if (face is PlanarFace pf && pf.Reference != null)
                        {
                            double dot = pf.FaceNormal.DotProduct(wallDir);
                            if (Math.Abs(dot) > 0.99)
                            {
                                double pos = (pf.Origin - origin).DotProduct(wallDir);
                                result.Add((pos, pf.Reference));
                            }
                        }
                    }
                }
                else if (obj is GeometryInstance gi)
                {
                    ProcessGeometry(gi.GetInstanceGeometry(), wallDir, origin, result);
                }
            }
        }

        private static DimensionType GetDimType(Document doc, string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            return new FilteredElementCollector(doc)
                .OfClass(typeof(DimensionType))
                .Cast<DimensionType>()
                .FirstOrDefault(dt => dt.Name == name && dt.StyleType == DimensionStyleType.Linear);
        }
    }
}
