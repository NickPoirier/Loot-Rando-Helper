namespace BL2
{ 
    public class Area
    {
        public string name { get; set; } = string.Empty;
        public List<Map> maps { get; set; } = [];


        public Dictionary<(MEO_Type, Found_Type), int> map_totals = new()
        {
            { (MEO_Type.Mission, Found_Type.NOT_FOUND), 0 },
            { (MEO_Type.Mission, Found_Type.EITHER),    0 },
            { (MEO_Type.Mission, Found_Type.FOUND),     0 },
            { (MEO_Type.Enemy,   Found_Type.NOT_FOUND), 0 },
            { (MEO_Type.Enemy,   Found_Type.EITHER),    0 },
            { (MEO_Type.Enemy,   Found_Type.FOUND),     0 },
            { (MEO_Type.Other,   Found_Type.NOT_FOUND), 0 },
            { (MEO_Type.Other,   Found_Type.EITHER),    0 },
            { (MEO_Type.Other,   Found_Type.FOUND),     0 }
        };

        public int total_missions = 0;
        public int total_enemies = 0;
        public int total_other = 0;


        // --------------------------------------------------------------------------------------------------------------------------------------------
        public string[] MEO_Detail_Row()
        {
            return
            [
                total_missions == 0 ? String.Empty : String.Format("{0,3} | {1}", map_totals[(MEO_Type.Mission, Found_Type.FOUND)], total_missions),
                total_enemies == 0 ? String.Empty : String.Format("{0,3} | {1}", map_totals[(MEO_Type.Enemy, Found_Type.FOUND)], total_enemies),
                total_other == 0 ? String.Empty : String.Format("{0,3} | {1}", map_totals[(MEO_Type.Other, Found_Type.FOUND)], total_other),
            ];
        }

        // --------------------------------------------------------------------------------------------------------------------------------------------
        public void Update_Map_Totals()
        {
            total_missions = Total_By_Type(MEO_Type.Mission);
            total_enemies  = Total_By_Type(MEO_Type.Enemy);
            total_other    = Total_By_Type(MEO_Type.Other);

            // ALWAYS START FROM ZERO SO REPEATED CALLS NEVER DOUBLE COUNT
            foreach (var key in map_totals.Keys.ToList())
                map_totals[key] = 0;

            foreach (var map in maps)
            {
                map.Update_MEO_Totals();

                foreach (var key in map_totals.Keys.ToList())
                    map_totals[key] += map.meo_totals[key];
            }
        }

        // --------------------------------------------------------------------------------------------------------------------------------------------
        public int Total_By_Type(MEO_Type type)
        {
            int total = 0;

            foreach (var map in maps)
                total += map.Total_By_Type(type);

            return total;
        }
    }
}
