//using
using System;

namespace part_two
{
    public class Database_connection
    {

        //return method for string connection
        public string Database_String_connection()
        {
            //temp variable
            string connection = "Server=tcp:djpromo135.database.windows.net,1433;Initial Catalog=DjPromoDatabase;Persist Security Info=False;User ID=djadmin;Password=NationalGeo@182;";

            //then return to connect
            return connection;
        }


    }
}
