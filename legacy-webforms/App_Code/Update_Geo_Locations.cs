using System;
using System.Collections.Generic;
//using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data.OracleClient;
using System.IO;
using System.Collections;
using System.Data;

/// <summary>
/// Summary description for Update_Geo_Locations
/// </summary>
[WebService(Namespace = "http://tempuri.org/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
// [System.Web.Script.Services.ScriptService]
public class Update_Geo_Locations : System.Web.Services.WebService {

    public Update_Geo_Locations () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }


    //update location address for particuar vehicleno and event date
    [WebMethod]
    public void Update_Location_Address(string DBTableName, string fldname_tobe_updated, string lat_fldname, string long_fldname, string vehicleno, DateTime eventdate) //GENERAL
    {
        string longitude = "";
        string latitude = "";
        string prev_longitude = "";
        string prev_latitude = "";
        string prev_address = "";
        string fldlist = "VEHICLENO, EVENT_DATE, ORDER_NO, " + lat_fldname + ", " + long_fldname;

        int orderno = 0;
        string address = "";

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            string strSQL = "SELECT " + fldlist + " FROM " + DBTableName + " WHERE VEHICLENO = :VEHICLENO AND EVENT_DATE = :EVENT_DATE AND (" + fldname_tobe_updated + " IS NULL OR " + fldname_tobe_updated + " LIKE '%Unnamed Road, Sri Lanka%' OR " + fldname_tobe_updated + " LIKE '%Address lookup failed%')";
            OracleCommand Com = new OracleCommand(strSQL, Con.myConnection);

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
            Com.Parameters.Add(new OracleParameter("EVENT_DATE", OracleType.DateTime)).Value = eventdate;
            
            OracleDataReader Rdr = Com.ExecuteReader();
            GeoCoding GEO = new GeoCoding();

            while (Rdr.Read())
            {
                //vehicleno = Rdr["VEHICLENO"].ToString();
                longitude = Rdr[long_fldname].ToString();
                latitude = Rdr[lat_fldname].ToString();

                if (prev_address != string.Empty && latitude == prev_latitude && longitude == prev_longitude)
                    address = prev_address;
                else
                {
                    address = "";
                    prev_latitude = latitude;
                    prev_longitude = longitude;
                }

                //eventdate = Convert.ToDateTime(Rdr["EVENT_DATE"]);
                orderno = Convert.ToInt16(Rdr["ORDER_NO"]);

                if (longitude != string.Empty && latitude != string.Empty)
                {
                    if (address == string.Empty)
                        address = GEO.ReverseGeoLoc_GoogleMaps(latitude, longitude);

                    //address = GEO.ReverseGeoLoc_GeoCode_XYZ(latitude, longitude);
                    //address = GEO.ReverseGeoLoc_MapQuest(latitude, longitude);

                    if (address == "OVER_QUERY_LIMIT" || address == "REQUEST_DENIED" || address.Contains("Unable to connect to the remote server"))
                    {
                        WriteLog(address);
                        return;
                    }

                    //update address
                    prev_address = address;

                    strSQL = "UPDATE " + DBTableName + " SET " + fldname_tobe_updated + " = :LOCATION WHERE VEHICLENO = :VEHICLENO AND EVENT_DATE = :EVENT_DATE AND ORDER_NO = :ORDER_NO";

                    Com.Parameters.Add(new OracleParameter("LOCATION", OracleType.NVarChar)).Value = address;
                    Com.Parameters.Add(new OracleParameter("EVENT_DATE", OracleType.DateTime)).Value = eventdate;
                    Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
                    Com.Parameters.Add(new OracleParameter("ORDER_NO", OracleType.Int16)).Value = orderno;

                    Com.Connection = Con.myConnection;
                    Com.CommandType = CommandType.Text;
                    Com.CommandText = strSQL;

                    Com.ExecuteNonQuery();
                }

                //System.Threading.Thread.Sleep(2000);

            }

            Con.CloseConnection();
        }
    }


    void WriteLog(string msg)
    {
        //string FileName = Directory.GetCurrentDirectory() + "//Log.txt";
        //string FileName = "D://My Web//ESSP//Resources//Log.txt";
        string FileName = Path.GetFullPath("~/Reports/Log.txt");

        //Get a StreamReader class that can be used to read the file
        StreamWriter objStreamWriter = new StreamWriter(FileName, true);
        //objStreamWriter = File.AppendText(FileName);

        //Append to the end of the string followed by the current date and time
        objStreamWriter.WriteLine(DateTime.Now.ToString() + " - " + msg);

        //Close the stream
        objStreamWriter.Close();

    }
    
}
