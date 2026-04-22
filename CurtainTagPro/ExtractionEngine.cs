using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Autodesk.Revit.DB;

namespace CurtainTagPro
{
    /// <summary>
    /// Represents a contiguous zone of curtain-wall panels that share the same STC rating.
    /// Zones are ordered left-to-right along the wall direction.
    /// </summary>
    public class STCZone
    {
        /// <summary>Display label, e.g. "STC 35"</summary>
        public string Label { get; set; }

        /// <summary>Panel element IDs in this zone, ordered left → right.</summary>
        public List<ElementId> PanelIds { get; set; } = new List<ElementId>();

        /// <summary>Centre-points of each panel, ordered by wall position.</summary>
        public List<XYZ> PanelCentres { get; set; } = new List<XYZ>();

        public double StartPos { get; set; }
        public double EndPos   { get; set; }
    }

    public static class ExtractionEngine
    {
        public static string GetOrientation(Wall cw)
        {
            // Extract from Identity Data -> WW Tag on Instance
            Parameter wwTagParam = cw.LookupParameter("WW Tag");
            
            // If missing on instance, fallback to Type
            if (wwTagParam == null || !wwTagParam.HasValue || string.IsNullOrWhiteSpace(wwTagParam.AsString()))
            {
                var wallType = cw.Document.GetElement(cw.GetTypeId()) as WallType;
                wwTagParam = wallType?.LookupParameter("WW Tag");
            }

            if (wwTagParam == null || !wwTagParam.HasValue || string.IsNullOrWhiteSpace(wwTagParam.AsString()))
            {
                return "ORIENTATION UNKNOWN";
            }

            string wwTag = wwTagParam.AsString();
            
            string[] parts = wwTag.Split('_');
            if (parts.Length > 0)
            {
                string code = parts[0].ToUpper();
                
                var directionMap = new Dictionary<string, string>
                {
                    { "N", "NORTH ELEV." },
                    { "S", "SOUTH ELEV." },
                    { "E", "EAST ELEV." },
                    { "W", "WEST ELEV." },
                    { "NE", "NORTH EAST ELEV." },
                    { "NW", "NORTH WEST ELEV." },
                    { "SE", "SOUTH EAST ELEV." },
                    { "SW", "SOUTH WEST ELEV." }
                };

                if (directionMap.ContainsKey(code))
                {
                    return directionMap[code];
                }
            }

            return wwTag;
        }

        public static string GetCondition(Wall cw)
        {
            Document doc = cw.Document;
            if (cw.CurtainGrid == null) return "NO GRID";

            ICollection<ElementId> panelIds = cw.CurtainGrid.GetPanelIds();
            HashSet<string> conditionsFound = new HashSet<string>();

            // Load from ConfigManager
            AppConfig config = ConfigManager.Load();
            var conditionMap = config.ConditionMap.ToDictionary(x => x.Key, x => x.Value);

            foreach (ElementId id in panelIds)
            {
                Element panel = doc.GetElement(id);
                if (panel == null) continue;

                // For child elements, checking string match with Panel Types
                string panelName = panel.Name;

                // Better regex ensuring whole keywords matched across standard underscores or beginnings/ends.
                string match = null;
                foreach (string key in conditionMap.Keys)
                {
                    if (Regex.IsMatch(panelName, $@"(?:^|_){key}(?:_|$)"))
                    {
                        match = key;
                        break;
                    }
                }

                if (match != null)
                {
                    conditionsFound.Add(conditionMap[match]);
                }
            }

            if (conditionsFound.Count == 0)
            {
                return "CONDITION UNKNOWN";
            }
            if (conditionsFound.Count > 1)
            {
                return "MIXED CONDITION";
            }

            return conditionsFound.First();
        }

        /// <summary>
        /// Returns the STC value(s) as a joined string (legacy / single-segment fallback).
        /// </summary>
        public static string GetSTCValue(Wall cw)
        {
            Document doc = cw.Document;
            if (cw.CurtainGrid == null) return "NO STC";

            ICollection<ElementId> panelIds = cw.CurtainGrid.GetPanelIds();
            HashSet<string> stcFound = new HashSet<string>();

            AppConfig config = ConfigManager.Load();
            var stcMap = config.STCMap.ToDictionary(x => x.Key, x => x.Value);

            foreach (ElementId id in panelIds)
            {
                Element panel = doc.GetElement(id);
                if (panel == null) continue;
                
                string typeName = panel.Name; 

                string match = null;
                foreach (string key in stcMap.Keys)
                {
                    if (Regex.IsMatch(typeName, $@"(?:^|_){key}(?:_|$)"))
                    {
                        match = key;
                        break;
                    }
                }

                if (match != null)
                {
                    stcFound.Add(stcMap[match]);
                }
            }

            if (stcFound.Count == 0)
            {
                return "STC UNMAPPED";
            }
            if (stcFound.Count > 1)
            {
                return string.Join(" / ", stcFound);
            }

            return stcFound.First();
        }

        /// <summary>
        /// Returns ordered STC zones along the curtain wall (left → right).
        /// Each zone groups consecutive panels that share the same STC label.
        /// </summary>
        public static List<STCZone> GetSTCZones(Wall cw)
        {
            Document doc = cw.Document;
            if (cw.CurtainGrid == null)
                return new List<STCZone>();

            AppConfig config = ConfigManager.Load();
            var stcMap = config.STCMap.ToDictionary(x => x.Key, x => x.Value);

            // Resolve wall axis so we can sort panels left → right
            LocationCurve locCurve = cw.Location as LocationCurve;
            Line baseLine = locCurve?.Curve as Line;
            XYZ wallDir = baseLine?.Direction.Normalize() ?? XYZ.BasisX;
            XYZ origin  = baseLine?.GetEndPoint(0) ?? XYZ.Zero;

            // Collect (label, position, centre, panelId) for every panel that has an STC mapping
            var panelData = new List<(string label, double pos, XYZ centre, ElementId panelId)>();

            foreach (ElementId id in cw.CurtainGrid.GetPanelIds())
            {
                Element panel = doc.GetElement(id);
                if (panel == null) continue;

                string typeName = panel.Name;
                string stcLabel = null;

                foreach (string key in stcMap.Keys)
                {
                    if (Regex.IsMatch(typeName, $@"(?:^|_){key}(?:_|$)"))
                    {
                        stcLabel = stcMap[key];
                        break;
                    }
                }

                if (stcLabel == null) continue;

                // Get panel bounding-box centre as its representative point
                BoundingBoxXYZ bb = panel.get_BoundingBox(null);
                if (bb == null) continue;

                XYZ centre = (bb.Min + bb.Max) * 0.5;
                double pos  = (centre - origin).DotProduct(wallDir);

                panelData.Add((stcLabel, pos, centre, id));
            }

            if (panelData.Count == 0)
                return new List<STCZone>();

            // Sort panels left → right
            panelData.Sort((a, b) => a.pos.CompareTo(b.pos));

            // Group into contiguous zones (same STC label in sequence)
            var zones = new List<STCZone>();
            STCZone current = null;

            foreach (var (label, pos, centre, panelId) in panelData)
            {
                if (current == null || current.Label != label)
                {
                    current = new STCZone { Label = label, StartPos = pos, EndPos = pos };
                    zones.Add(current);
                }

                current.PanelCentres.Add(centre);
                current.PanelIds.Add(panelId);
                current.EndPos = pos;
            }

            return zones;
        }
    }
}
