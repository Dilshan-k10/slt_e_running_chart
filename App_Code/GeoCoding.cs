using System;
using System.Collections.Generic;
//using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;


public class GeoCoding
{
    public string ReverseGeoLoc(string latitude, string longitude)
    {

        string Address_ShortName = "";
        string Address_country = "";
        string Address_administrative_area_level_1 = "";
        string Address_administrative_area_level_2 = "";
        string Address_administrative_area_level_3 = "";
        string Address_colloquial_area = "";
        string Address_locality = "";
        string Address_sublocality = "";
        string Address_neighborhood = "";

        XmlDocument doc = new XmlDocument();

        try
        {
            doc.Load("http://maps.googleapis.com/maps/api/geocode/xml?latlng=" + latitude + "," + longitude + "&sensor=false");
            XmlNode element = doc.SelectSingleNode("//GeocodeResponse/status");
            if (element.InnerText == "ZERO_RESULTS")
            {
                return ("No data available for the specified location");
            }
            else
            {

                element = doc.SelectSingleNode("//GeocodeResponse/result/formatted_address");

                string longname = "";
                string shortname = "";
                string typename = "";
                bool fHit = false;


                XmlNodeList xnList = doc.SelectNodes("//GeocodeResponse/result/address_component");
                foreach (XmlNode xn in xnList)
                {
                    try
                    {
                        longname = xn["long_name"].InnerText;
                        shortname = xn["short_name"].InnerText;
                        typename = xn["type"].InnerText;


                        fHit = true;
                        switch (typename)
                        {
                            //Add whatever you are looking for below
                            case "country":
                                {
                                    Address_country = longname;
                                    Address_ShortName = shortname;
                                    break;
                                }

                            case "locality":
                                {
                                    Address_locality = longname;
                                    //Address_locality = shortname; //Om Longname visar sig innehålla konstigheter kan man använda shortname istället
                                    break;
                                }

                            case "sublocality":
                                {
                                    Address_sublocality = longname;
                                    break;
                                }

                            case "neighborhood":
                                {
                                    Address_neighborhood = longname;
                                    break;
                                }

                            case "colloquial_area":
                                {
                                    Address_colloquial_area = longname;
                                    break;
                                }

                            case "administrative_area_level_1":
                                {
                                    Address_administrative_area_level_1 = longname;
                                    break;
                                }

                            case "administrative_area_level_2":
                                {
                                    Address_administrative_area_level_2 = longname;
                                    break;
                                }

                            case "administrative_area_level_3":
                                {
                                    Address_administrative_area_level_3 = longname;
                                    break;
                                }

                            default:
                                fHit = false;
                                break;
                        }


                        if (fHit)
                        {
                            Console.Write(typename);
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.Write("\tL: " + longname + "\tS:" + shortname + "\r\n");
                            Console.ForegroundColor = ConsoleColor.Gray;
                        }
                    }

                    catch (Exception e)
                    {
                        //Node missing either, longname, shortname or typename
                        fHit = false;
                        Console.Write(" Invalid data: ");
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("\tX: " + xn.InnerXml + "\r\n");
                        Console.ForegroundColor = ConsoleColor.Gray;
                    }


                }

                //Console.ReadKey();
                return (element.InnerText);
            }

        }
        catch (Exception ex)
        {
            return ("(Address lookup failed: ) " + ex.Message);
        }
    }


    public string ReverseGeoLoc_GoogleMaps(string latitude, string longitude)
    {
        XmlDocument doc = new XmlDocument();
        string FullAddress = "";
        string Street = "";

        try
        {
            //OVER_QUERY_LIMIT
            //API Key = AIzaSyBzY0H5U5Mn6VVBdc-RP6NzgzFmzDdW3zE

            //string apikey = "AIzaSyBzY0H5U5Mn6VVBdc-RP6NzgzFmzDdW3zE";
            //made sensor para to true or remove &sensor para
            string apikey = "AIzaSyCjUQyLeJoVEKJVB1VM4EWyRyOygMFD0OQ"; //SLT commercial one

            doc.Load("https://maps.googleapis.com/maps/api/geocode/xml?latlng=" + latitude + "," + longitude + "&key=" + apikey);
            XmlNode element = doc.SelectSingleNode("//GeocodeResponse/status");
            if (element.InnerText == "ZERO_RESULTS")
            {
                return ("No data available for the specified location");
            }
            else if (element.InnerText == "OVER_QUERY_LIMIT" || element.InnerText == "REQUEST_DENIED")
            {
                return element.InnerText;
            }
            else
            {
                XmlNodeList xNodelst = doc.GetElementsByTagName("result");
                XmlNode xNode = xNodelst.Item(0);

                FullAddress = xNode.SelectSingleNode("formatted_address").InnerText;
                //string Number = xNode.SelectSingleNode("address_component[1]/long_name").InnerText;
                Street = xNode.SelectSingleNode("address_component[2]/long_name").InnerText;
                //string Village = xNode.SelectSingleNode("address_component[3]/long_name").InnerText;
                //string Area = xNode.SelectSingleNode("address_component[4]/long_name").InnerText;
                //string County = xNode.SelectSingleNode("address_component[5]/long_name").InnerText;
                //string State = xNode.SelectSingleNode("address_component[6]/long_name").InnerText;
                //string Zip = xNode.SelectSingleNode("address_component[8]/long_name").InnerText;
                //string Country = xNode.SelectSingleNode("address_component[7]/long_name").InnerText;

                //element = doc.SelectSingleNode("//GeocodeResponse/result/formatted_address");

                if (FullAddress == "Unnamed Road, Sri Lanka")
                    return ("Unnamed Road, " + Street + ", Sri Lanka");
                else
                    return (FullAddress);
            }

        }
        catch (Exception ex)
        {
            if (FullAddress != string.Empty)
                return FullAddress;
            else
                return ("(Address lookup failed: ) " + ex.Message);
        }
    }


    public string ReverseGeoLoc_GeoCode_XYZ(string latitude, string longitude)
    {
        XmlDocument doc = new XmlDocument();

        try
        {
            //API Key = AIzaSyBzY0H5U5Mn6VVBdc-RP6NzgzFmzDdW3zE
            //sample https://geocode.xyz/7.15617,80.05637?geoit=xml
            doc.Load("https://geocode.xyz/" + latitude + "," + longitude + "?geoit=xml&auth=965656608183833447547x895");
            //XmlNode element = doc.SelectSingleNode("//geodata/error");
            //if (element.InnerText == "ZERO_RESULTS")
            //{
            //    return ("No data available for the specified location");
            //}
            //else if (element.InnerText == "OVER_QUERY_LIMIT" || element.InnerText == "REQUEST_DENIED")
            //{
            //    return element.InnerText;
            //}
            //else
            //{
                XmlNodeList xNodelst = doc.GetElementsByTagName("geodata");
                XmlNode xNode = xNodelst.Item(0);

                string StreetName = xNode.SelectSingleNode("staddress").InnerText;
                string City = xNode.SelectSingleNode("city").InnerText;

                return (StreetName + "," + City);
            //}

        }
        catch (Exception ex)
        {
            return ("(Address lookup failed: ) " + ex.Message);
        }

    }


    public string ReverseGeoLoc_MapQuest(string latitude, string longitude)
    {
        XmlDocument doc = new XmlDocument();

        try
        {
            //sample http://open.mapquestapi.com/geocoding/v1/reverse?key=hOG2C7gjUgFd4sA2h5JTPBtljoAgeMlq&location=7.09458,80.09138&outFormat=xml
            string apikey = "hOG2C7gjUgFd4sA2h5JTPBtljoAgeMlq";
            doc.Load("http://open.mapquestapi.com/geocoding/v1/reverse?location=" + latitude + "," + longitude + "&outFormat=xml&key=" + apikey);
            XmlNode element = doc.SelectSingleNode("//response/info/statusCode");
            if (element.InnerText == "0")
            {
                XmlNodeList xNodelst = doc.GetElementsByTagName("location");
                XmlNode xNode = xNodelst.Item(0);

                string City = xNode.SelectSingleNode("adminArea5").InnerText;
                //string Number = xNode.SelectSingleNode("address_component[1]/long_name").InnerText;
                string StreetName = xNode.SelectSingleNode("street").InnerText;
                //string Village = xNode.SelectSingleNode("address_component[3]/long_name").InnerText;
                //string Area = xNode.SelectSingleNode("address_component[4]/long_name").InnerText;
                //string County = xNode.SelectSingleNode("address_component[5]/long_name").InnerText;
                //string State = xNode.SelectSingleNode("address_component[6]/long_name").InnerText;
                //string Zip = xNode.SelectSingleNode("address_component[8]/long_name").InnerText;
                //string Country = xNode.SelectSingleNode("address_component[7]/long_name").InnerText;

                //element = doc.SelectSingleNode("//GeocodeResponse/result/formatted_address");

                return (StreetName + "," + City);
            }

        }
        catch (Exception ex)
        {
            return ("(Address lookup failed: ) " + ex.Message);
        }

        return "";
    }
}
