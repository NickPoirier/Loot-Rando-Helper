namespace BL2
{
    public class Map
    {
        public static BL2_Data bl2;

        public string name { get; set; } = string.Empty;
        public List<Meo> meos { get; set; } = [];


        public Area? area = null;
        
        public Dictionary<(MEO_Type, Found_Type), int> meo_totals = new()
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
        public List<Meo> Get_MEO_List(Found_Type found_type)
        {
            List<Meo> matching = [];

            foreach (var meo in meos)
                if (bl2.Options_Are_OK(meo.options))
                    switch (found_type)
                    {
                        case Found_Type.FOUND:
                            if (meo.found)
                                matching.Add(meo);
                            break;

                        case Found_Type.NOT_FOUND:
                            if (!meo.found)
                                matching.Add(meo);
                            break;

                        default:
                            matching.Add(meo);
                            break;
                    }

            return matching;
        }

        // --------------------------------------------------------------------------------------------------------------------------------------------
        public string[] Map_MEO_Detail_Row(Found_Type found_type = Found_Type.FOUND)
        {
            return
            [
                total_missions == 0 ? String.Empty : String.Format("{0,3} | {1}", meo_totals[(MEO_Type.Mission, found_type)], total_missions),
                total_enemies  == 0 ? String.Empty : String.Format("{0,3} | {1}", meo_totals[(MEO_Type.Enemy, found_type)], total_enemies),
                total_other    == 0 ? String.Empty : String.Format("{0,3} | {1}", meo_totals[(MEO_Type.Other, found_type)], total_other),
            ];
        }

        // --------------------------------------------------------------------------------------------------------------------------------------------
        public void Update_MEO_Totals()
        {
            total_missions = Total_By_Type(MEO_Type.Mission);
            total_enemies  = Total_By_Type(MEO_Type.Enemy);
            total_other    = Total_By_Type(MEO_Type.Other);

            // ALWAYS START FROM ZERO SO REPEATED CALLS NEVER DOUBLE COUNT
            foreach (var key in meo_totals.Keys.ToList())
                meo_totals[key] = 0;

            foreach (var meo in meos)
            {
                // ONLY COUNT MEOS THAT APPLY TO THE CURRENT SEED'S OPTIONS (SAME FILTER AS Total_By_Type)
                if (!bl2.Options_Are_OK(meo.options))
                    continue;

                MEO_Type mt = meo.meo_type;
                if (mt == MEO_Type.Not_Set)
                    continue;

                meo_totals[(mt, Found_Type.EITHER)]++;

                if (meo.found)
                    meo_totals[(mt, Found_Type.FOUND)]++;
                else
                    meo_totals[(mt, Found_Type.NOT_FOUND)]++;
            }
        }

        // --------------------------------------------------------------------------------------------------------------------------------------------
        public int Total_By_Type(MEO_Type type)
        {
            int total = 0;

            foreach (var meo in meos)
                if (meo.meo_type == type && bl2.Options_Are_OK(meo.options))
                    total++;

            return total;
        }

    }
}
