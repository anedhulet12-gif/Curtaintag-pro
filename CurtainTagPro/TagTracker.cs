using System;
using System.Collections.Generic;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;

namespace CurtainTagPro
{
    public static class TagTracker
    {
        private static readonly Guid SchemaGuid = new Guid("AABBCCDD-1122-3344-5566-77889900AABB");
        private const string SchemaName = "CurtainTagProData";
        private const string FieldName = "DimensionIds";

        private static Schema GetSchema()
        {
            Schema schema = Schema.Lookup(SchemaGuid);
            if (schema == null)
            {
                SchemaBuilder builder = new SchemaBuilder(SchemaGuid);
                builder.SetSchemaName(SchemaName);
                builder.AddArrayField(FieldName, typeof(ElementId));
                schema = builder.Finish();
            }
            return schema;
        }

        public static void SaveDimensionIds(Wall cw, List<ElementId> dims)
        {
            Schema schema = GetSchema();
            
            // Append or overwrite? Usually overwrite if we are regenerating.
            // Let's get existing so we don't orphan old ones, 
            // actually CmdRefresh should have deleted old ones before calling this.
            Entity entity = new Entity(schema);
            IList<ElementId> idList = new List<ElementId>(dims);
            entity.Set(FieldName, idList);
            
            cw.SetEntity(entity);
        }

        public static IList<ElementId> GetDimensionIds(Wall cw)
        {
            Schema schema = GetSchema();
            Entity entity = cw.GetEntity(schema);
            if (entity.IsValid())
            {
                return entity.Get<IList<ElementId>>(FieldName);
            }
            return new List<ElementId>();
        }

        public static void ClearDimensionIds(Wall cw)
        {
            Schema schema = GetSchema();
            cw.DeleteEntity(schema);
        }
    }
}
