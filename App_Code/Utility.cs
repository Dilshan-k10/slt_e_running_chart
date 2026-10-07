
using System.Diagnostics;
using Microsoft.VisualBasic;
using System;
using System.Data;
using System.Collections;
using System.IO;
using System.Security.Cryptography;
using System.Security.Permissions;
using System.Text;
using System.Globalization;
using System.DirectoryServices;
using System.Data.SqlClient;
using System.Security.Principal;
using System.Collections.Specialized;
using System.Drawing;

namespace ActiveDirectory
{
   

    public class Utility
	{
		
		#region "public Constant Variables"
		public readonly static DateTime DefaultDate = DateTime.Parse("30/12/1899");

        public static string ADPath = System.Configuration.ConfigurationManager.AppSettings.Get("ADPAth");
        public static string ADUser = System.Configuration.ConfigurationManager.AppSettings.Get("ADUser");
        public static string str_to_Decrypt = System.Configuration.ConfigurationManager.AppSettings.Get("ADPassword");
		
		//public  string ADPassword = psDecrypt(str_to_Decrypt);
		public readonly static string ADPassword=psDecrypt(str_to_Decrypt);
        public static string ADUsersPath = System.Configuration.ConfigurationManager.AppSettings.Get("ADUsersPath");
		#endregion
			
		#region "private functions"
		public static DirectoryEntry GetDirectoryObject(string UserName, string Password)
		{
			DirectoryEntry oDE;
			oDE = new DirectoryEntry(ADPath, UserName, Password, AuthenticationTypes.Secure);
			return oDE;
		}

		//Author      :       Lalith Gallage
		//Description :       This function Decrypt a given string
		//Parameters  :       String
		//Return Values:      Decrypted String
		//Called From :       Business Layer
		private static string psDecrypt(string sQueryString)
		{
			byte[] buffer;
			byte[]lbtVector = new byte[] {240, 3, 45, 29, 0, 76, 173, 59};
            string lscryptoKey = "ChangeThis!";
			TripleDESCryptoServiceProvider loCryptoClass=new TripleDESCryptoServiceProvider(); 
			MD5CryptoServiceProvider loCryptoProvider=new MD5CryptoServiceProvider();
			buffer = Convert.FromBase64String(sQueryString);
			try
			{
				loCryptoClass.Key = loCryptoProvider.ComputeHash(ASCIIEncoding.ASCII.GetBytes(lscryptoKey));
				loCryptoClass.IV = lbtVector;
				return Encoding.ASCII.GetString(loCryptoClass.CreateDecryptor().TransformFinalBlock(buffer, 0, buffer.Length));
			}
			catch
			{
				return null;
				
			}
			finally
			{
				loCryptoClass.Clear();
				loCryptoProvider.Clear();
			}
		}

		#endregion
		
		#region "public Enums"
		public enum LoginResult
		{
			LOGIN_OK = 0,
			LOGIN_USER_DOESNT_EXIST,
			LOGIN_USER_ACCOUNT_INACTIVE
		}
		public enum UserStatus
		{
			Enable = 544,
			Disable = 546
		}
		public enum GroupScope
		{
			ADS_GROUP_TYPE_DOMAIN_LOCAL_GROUP = - 2147483644,
			ADS_GROUP_TYPE_GLOBAL_GROUP = - 2147483646,
			ADS_GROUP_TYPE_UNIVERSAL_GROUP = - 2147483640
		}
		public enum ADAccountOptions
		{
			UF_TEMP_DUPLICATE_ACCOUNT = 256,
			UF_NORMAL_ACCOUNT = 512,
			UF_INTERDOMAIN_TRUST_ACCOUNT = 2048,
			UF_WORKSTATION_TRUST_ACCOUNT = 4096,
			UF_SERVER_TRUST_ACCOUNT = 8192,
			UF_DONT_EXPIRE_PASSWD = 65536,
			UF_SCRIPT = 1,
			UF_ACCOUNTDISABLE = 2,
			UF_HOMEDIR_REQUIRED = 8,
			UF_LOCKOUT = 16,
			UF_PASSWD_NOTREQD = 32,
			UF_PASSWD_CANT_CHANGE = 64,
			UF_ACCOUNT_LOCKOUT = 16,
			UF_ENCRYPTED_TEXT_PASSWORD_ALLOWED = 128
		}
		
		#endregion
		
		#region "Functions"
		public static DirectoryEntry GetUser(string UserName, string Password)
		{
			DirectoryEntry de = GetDirectoryObject(UserName, Password);
			DirectorySearcher deSearch = new DirectorySearcher();
			deSearch.SearchRoot = de;
			deSearch.Filter = "(&(objectClass=user)(sAMAccountName=" + UserName + "))";
			deSearch.SearchScope = SearchScope.Subtree;
			SearchResult results = deSearch.FindOne();
			if (!(results == null))
			{
				de = new DirectoryEntry(results.Path, ADUser, ADPassword, AuthenticationTypes.Secure);
				return de;
			}
			else
			{
				return null;
			}
		}
		public static void EnableUserAccount (DirectoryEntry oDE)
		{
			oDE.Properties["userAccountControl"].Value = UserStatus.Enable;
			oDE.CommitChanges();
			oDE.Close();
		}
		public static DirectoryEntry GetGroup(string Name)
		{
			DirectoryEntry de = Utility.GetDirectoryObject();
			DirectorySearcher deSearch = new DirectorySearcher();
			deSearch.SearchRoot = de;
			deSearch.Filter = "(&(objectClass=group)(cn=" + Name + "))";
			deSearch.SearchScope = SearchScope.Subtree;
			SearchResult results = deSearch.FindOne();
			if (!(results == null))
			{
				de = new DirectoryEntry(results.Path, Utility.ADUser, Utility.ADPassword, AuthenticationTypes.Secure);
				return de;
			}
			else
			{
				return null;
			}
		}
		
		public static void DisableUserAccount (DirectoryEntry oDE)
		{
			oDE.Properties["userAccountControl"].Value = UserStatus.Disable;
			oDE.CommitChanges();
			oDE.Close();
		}
		public static DirectoryEntry GetDirectoryObject(string DomainReference)
		{
			DirectoryEntry oDE;
			oDE = new DirectoryEntry(Utility.ADPath + DomainReference, Utility.ADUser, Utility.ADPassword, AuthenticationTypes.Secure);
			return oDE;
		}
		
		public static void SetUserPassword (DirectoryEntry oDE, string Password)
		{
			oDE.Invoke("SetPassword", new object[] {Password});
		}
		
		public static bool IsAccountActive(int userAccountControl)
		{
			int userAccountControl_Disabled = Convert.ToInt32(ADAccountOptions.UF_ACCOUNTDISABLE);
			int flagExists = userAccountControl & userAccountControl_Disabled;
			if (flagExists > 0)
			{
				return false;
			}
			else
			{
				return true;
			}
		}
		
		public static string GetLDAPDomain()
		{
			StringBuilder LDAPDomain = new StringBuilder();
			string serverName = "k2mega.local";
			string[] LDAPDC = serverName.Split(System.Convert.ToChar("."));
			int i = 0;
			while (i < LDAPDC.GetUpperBound(0) + 1)
			{
				LDAPDomain.Append("DC=" + LDAPDC[i]);
				if (i < LDAPDC.GetUpperBound(0))
				{
					LDAPDomain.Append(",");
				}
				i += 1;
			}
			return LDAPDomain.ToString();
		}
		public static DirectoryEntry GetDirectoryObjectByDistinguishedName(string ObjectPath)
		{
			DirectoryEntry oDE;
			oDE = new DirectoryEntry(ObjectPath, Utility.ADUser, Utility.ADPassword, AuthenticationTypes.Secure);
			return oDE;
		}
		public static void SetProperty (DirectoryEntry oDE, string PropertyName, string PropertyValue)
		{
			if ((PropertyValue != string.Empty) && (PropertyValue != null))
			{
				if (oDE.Properties.Contains(PropertyName))
				{
					oDE.Properties[PropertyName][0] = PropertyValue;
				}
				else
				{
					oDE.Properties[PropertyName].Add(PropertyValue);
				}
			}
		}
		public static DirectoryEntry GetDirectoryObject()
		{
			DirectoryEntry oDE;
			oDE = new DirectoryEntry(Utility.ADPath, Utility.ADUser, Utility.ADPassword, AuthenticationTypes.Secure);
			return oDE;
		}
		public static string GetProperty(DirectoryEntry oDE, string PropertyName)
		{
			try
			{
			
				if (oDE.Properties.Contains(PropertyName))
				{
				
					return oDE.Properties[PropertyName][0].ToString();
				
				}
				else
				{
					return string.Empty;
				}
			}
			catch
			{
				return string.Empty;
			}
			
		}

        public static Image GetPhoto(DirectoryEntry oDE)
        {
            byte[] tmp;

            try
            {

                if (oDE.Properties.Contains("thumbnailPhoto"))
                {
                    tmp = (byte[])oDE.Properties["thumbnailPhoto"].Value;

                    using (MemoryStream memstr = new MemoryStream(tmp))
                    {
                        Image img = Image.FromStream(memstr);
                        return img;
                    }

                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                return null;
            }

        }
        #endregion

    }
}
