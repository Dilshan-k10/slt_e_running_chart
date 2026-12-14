using System;
using System.Collections.Generic;
//using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.Data.OracleClient;
using System.Web.Services.Protocols;

/// <summary>
/// Summary description for FuelPumpUpdate
/// </summary>
[WebService(Namespace = "http://slt.com.lk/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
// To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
// [System.Web.Script.Services.ScriptService]
public class FuelPumpUpdate : System.Web.Services.WebService {

    public FuelPumpUpdate () {

        //Uncomment the following line if using designed components 
        //InitializeComponent(); 
    }

    [WebMethod]
    public string UpdateFuelInfo(string vehicleno, string pumped_liters, string pumped_value, string fueltype, string pumped_datetime, string secretcode)
    {
        //vehicle no, pumped liters, pumped value, fuel type and transaction timestamp.


        string Msg = "";
        int updateok = 0;
        bool dataok = false;
        DateTime pumped_on = DateTime.MinValue;
        double pumpedliters = 0;
        double pumpedvalue = 0;

        //secret code
        //if (secretcode == "SV85EV64")
        //    dataok = true;
        //else
        //{
        //    dataok = false;
        //    Msg = "Unauthorised";
        //}

        vehicleno = vehicleno.Trim();

        if (vehicleno.Contains(" "))
        {
            vehicleno = System.Text.RegularExpressions.Regex.Replace(vehicleno, @"\s+", "-"); //replace multiple spaces with '-'
            vehicleno = System.Text.RegularExpressions.Regex.Replace(vehicleno, @"[\s-]+", "-"); //replace multiple dash -  with one dash
        }

        //format vehicleno to prefix "WP"
        if (vehicleno.Contains("-"))
            vehicleno = Format_Vehicleno(vehicleno);

        //pumped liters
        if (double.TryParse(pumped_liters, out pumpedliters))
            dataok = true;
        else
        {
            dataok = false;
            Msg = "Pumped Liters is Invalid. Cannot convert to a numercial value equivalent.";
        }

        //pumped rupee value
        if (dataok)
        {
            if (double.TryParse(pumped_value, out pumpedvalue))
                dataok = true;
            else
            {
                dataok = false;
                Msg = "Pumped Value is Invalid. Cannot convert to a numercial value equivalent.";
            }
        }

        //transaction datetime
        if (dataok)
        {
            if (DateTime.TryParse(pumped_datetime, out pumped_on))
                dataok = true;
            else
            {
                dataok = false;
                Msg = "Pumped DateTime is Invalid. Cannot convert to System.DateTime equivalent.";
            }
        }


        Routines Con = new Routines();

        if (dataok && Con.OpenConnection())
        {
            try
            {

                CommonFn CF = new CommonFn();
                int recid = CF.GetNextVal("RUN_FUELPUMP_SEQ");

                //UPDATE FUEL PUMP INFO
                string strSQL = "INSERT INTO RUN_FUELPUMPINFO (VEHICLENO, PUMPED_LITERS, PUMPED_VALUE, FUEL_TYPE, PUMPED_ON, RECID) VALUES(:VEHICLENO, :PUMPED_LITERS, :PUMPED_VALUE, UPPER(:FUEL_TYPE), :PUMPED_ON, :RECID)";

                OracleCommand Com = new OracleCommand(strSQL, Con.myConnection);
                Com.CommandType = CommandType.Text;

                Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
                Com.Parameters.Add(new OracleParameter("PUMPED_LITERS", OracleType.VarChar)).Value = pumped_liters;
                Com.Parameters.Add(new OracleParameter("FUEL_TYPE", OracleType.VarChar)).Value = fueltype;
                Com.Parameters.Add(new OracleParameter("PUMPED_VALUE", OracleType.VarChar)).Value = pumpedvalue;
                Com.Parameters.Add(new OracleParameter("PUMPED_ON", OracleType.DateTime)).Value = pumped_on;
                Com.Parameters.Add(new OracleParameter("RECID", OracleType.Int32)).Value = recid;

                updateok = Com.ExecuteNonQuery();
            }

            catch (SoapException)
            {
                //rethrow any pre-generated SOAP faults
                throw;
            }
            catch (Exception ex)
            {
                //everything else is treated as an error caused by server
                Msg = ex.Message;
            }


            //---------------------
            if (updateok > 0)
                Msg = "SUCCESS";
            else
                Msg = "UPDATE FAILED. " + Msg;

            Con.CloseConnection();

        }

        return Msg;
    }


    string Format_Vehicleno(string vehicleno)
    {
        string retval = vehicleno;
        string[] arr = vehicleno.Split('-');

        try
        {
            if (arr.Length > 0)
            {
                int result;
                if (int.TryParse(arr[0], out result)) //if starting characters are numbers no need to prefix
                {
                    retval = vehicleno;
                }
                else if (arr[0].Length == 2)
                {
                    retval = "WP" + vehicleno;
                }
            }
        }
        catch { }

        //retval = System.Text.RegularExpressions.Regex.Replace(retval, @"[\s-]+", "-"); //replace multiple dash -  with one dash
        //retval = System.Text.RegularExpressions.Regex.Replace(retval, "-–-", "-"); //pls note the middle dash is not normal (-) ASCII value 150 not 45

        retval = retval.Replace("-–-", "-");

        return retval.ToUpper();
    }
    
}
