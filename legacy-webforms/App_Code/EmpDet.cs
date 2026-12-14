using System;
using System.Data;
using System.Configuration;
using System.Net.Http;
using System.Data.OracleClient;
using System.Net;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

/// <summary>
/// Summary description for EmpDet
/// </summary>
public class EmpDet
{
    string EmpName = "";
    string ContactNo = "";
    string MobileNo = "";
    string Designation = "";
    string CostCentreCode = "";
    string Section = "";
    string Division = "";
    string GroupName = "";
    string Email = "";
    string HIECODE = "";

    const string appID = "ERUNCHART";
    const string appKey = "X+HcvLPYyptZLYYkCyUOPg==";
    string baseUrl = "";

    public EmpDet()
	{
        //
        // TODO: Add constructor logic here
        //
        baseUrl = ConfigurationManager.AppSettings["baseUrl"].ToString();

    }

    public string FindDriver(string SvcNo)
    {
        string DriverName = "";

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {

            string strSQL = "SELECT DISTINCT DRIVER_NAME FROM RUN_MILEAGEINFO WHERE DRIVER_SVCNO = :DRIVER_SVCNO";
            
            OracleCommand Com = new OracleCommand();
            Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("DRIVER_SVCNO", OracleType.VarChar)).Value = SvcNo;

            if (Com.ExecuteScalar() != null)
                DriverName = Com.ExecuteScalar().ToString();

            Con.CloseConnection();
        }

        return DriverName;
    }

    public bool FindEmp(string SvcNo)
    {
        if (SvcNo.StartsWith("07")) //HCS emps
        {
            SvcNo = "CW" + SvcNo;
        }

        bool Val = false;
        DataTable DTEmployee_Data;

        //HRData_Service.HRDataSoapClient HRD = new HRData_Service.HRDataSoapClient();
        //DTEmployee_Data = HRD.getEmployee_Details(SvcNo);

        string url = baseUrl + "/getEmployeeDetails?ServiceNumber=" + SvcNo + "&AppID=" + appID + "&AppKey=" + appKey;

        DTEmployee_Data = CallHRDataAPI(url);


        if (DTEmployee_Data.Rows.Count > 0)
        {
            DataRow Rdr = DTEmployee_Data.Rows[0];

            EmpName = Rdr["EMPLOYEE_INITIALS"].ToString() + " " + Rdr["EMPLOYEE_SURNAME"].ToString();
            ContactNo = FormatPhone_Number(Rdr["EMPLOYEE_OFFICE_PHONE"].ToString());
            Designation = Rdr["EMPLOYEE_DESIGNATION"].ToString();
            MobileNo = FormatPhone_Number(Rdr["EMPLOYEE_MOBILE_PHONE"].ToString());
            Email = Rdr["EMPLOYEE_OFFICIAL_EMAIL"].ToString();
            Section = Rdr["EMPLOYEE_SECTION"].ToString();
            Division = Rdr["EMPLOYEE_DIVISION"].ToString();
            CostCentreCode = Rdr["EMPLOYEE_COST_CENTRE_CODE"].ToString();
            GroupName = Rdr["EMPLOYEE_GROUP_NAME"].ToString();

            Val = true;
        }

        return Val;
    }

    private DataTable CallHRDataAPIX(string url)
    {
        DataTable dt = new DataTable();

        //string requestBody = JsonConvert.SerializeObject(requestPara);

        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls;
        ServicePointManager.ServerCertificateValidationCallback = (s, cert, chain, ssl) => true;

        HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
        request.Method = "GET";
        request.ContentType = "application/json";
        //request.ContentLength = requestBody.Length;

        //using (Stream webStream = request.GetRequestStream())
        //using (StreamWriter requestWriter = new StreamWriter(webStream, System.Text.Encoding.ASCII))
        //{
        //    requestWriter.Write(requestBody);
        //}

        WebResponse webResponse = request.GetResponse();
        using (Stream webStream = webResponse.GetResponseStream() ?? Stream.Null)
        using (StreamReader responseReader = new StreamReader(webStream))
        {
            string response = responseReader.ReadToEnd();
            JObject jsonObject = JObject.Parse(response);

            dt = JsonConvert.DeserializeObject<DataTable>(jsonObject["Result"].ToString());
        }

        return dt;
    }

    private DataTable CallHRDataAPI(string url)
    {
        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls;
        ServicePointManager.ServerCertificateValidationCallback = (s, cert, chain, ssl) => true;

        DataTable dt = new DataTable();

        using (HttpClient httpClient = new HttpClient())
        {
            // Make an HTTP request
            HttpResponseMessage response = httpClient.GetAsync(url).Result;

            // Check the response status code
            if (response.IsSuccessStatusCode)
            {
                // Read the response content
                string content = response.Content.ReadAsStringAsync().Result;

                JObject jsonObject = JObject.Parse(content);

                dt = JsonConvert.DeserializeObject<DataTable>(jsonObject["Result"].ToString());
            }
        }

        return dt;
    }

    //HRDataAPI caller method from outside EmpDet
    public DataTable CallHRDataAPIEx(string methodName)
    {
        string url = baseUrl + methodName + "&AppID=" + appID + "&AppKey=" + appKey;

        DataTable dt = CallHRDataAPI(url);

        return dt;
    }

    private string FormatPhone_Number(string Phone_Number)
    {
        string PhnNumber = Phone_Number;

        if (PhnNumber.StartsWith("+94"))
        {
            PhnNumber = PhnNumber.Replace("+94", "0");
        }

        return PhnNumber;
    }


    #region "public Properties"
    public string Employee_Name
    {
           
        get
        {
			return EmpName;
		}
    }

    public string Employee_ContactNo
    {

        get
        {
            return ContactNo;
        }
    }

    public string Employee_MobileNo
    {

        get
        {
            return MobileNo;
        }
    }

    public string Employee_Designation
    {

        get
        {
            return Designation;
        }
    }

    public string Employee_CostCentre
    {

        get
        {
            return CostCentreCode;
        }
    }

    public string Employee_Email
    {

        get
        {
            return Email;
        }
    }
    public string Employee_Section
    {

        get
        {
            return Section;
        }
    }

    public string Employee_Division
    {

        get
        {
            return Division;
        }
    }
    #endregion

}


