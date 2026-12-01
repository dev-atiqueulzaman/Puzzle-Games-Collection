using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using Object = UnityEngine.Object;

namespace BrickFlow
{
    [InitializeOnLoad]
    public static class BrickEditorSkinsProvider
    {
        private static List<BrickAbstractSkinDatabase> skinsDatabases;
        public static List<BrickAbstractSkinDatabase> SkinsDatabases => skinsDatabases;

        private static IEnumerable<Type> registeredTypes;

        static BrickEditorSkinsProvider()
        {
            skinsDatabases = new List<BrickAbstractSkinDatabase>();

            registeredTypes = AppDomain.CurrentDomain.GetAssemblies().SelectMany(s => s.GetTypes()).Where(p => !p.IsAbstract && p.IsSubclassOf(typeof(BrickAbstractSkinDatabase)));

            foreach(Type type in registeredTypes)
            {
                Object database = BrickEditorUtils.GetAsset(type);
                if(database != null)
                {
                    skinsDatabases.Add((BrickAbstractSkinDatabase)database);
                }
            }
        }

        public static void AddDatabase(BrickAbstractSkinDatabase database)
        {
            if (HasSkinsProvider(database)) return;

            skinsDatabases.Add(database);
        }

        public static BrickAbstractSkinDatabase GetSkinsProvider(Type providerType)
        {
            if (!skinsDatabases.IsNullOrEmpty())
            {
                foreach (BrickAbstractSkinDatabase database in skinsDatabases)
                {
                    if (database.GetType() == providerType)
                        return database;
                }
            }

            return null;
        }

        public static bool HasSkinsProvider(BrickAbstractSkinDatabase provider)
        {
            if (!skinsDatabases.IsNullOrEmpty())
            {
                foreach (BrickAbstractSkinDatabase database in skinsDatabases)
                {
                    if (database == provider)
                        return true;
                }
            }

            return false;
        }
    }
}
