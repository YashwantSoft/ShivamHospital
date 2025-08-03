using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.OleDb;
using System.Configuration;
using System.Data;
using System.Windows.Forms;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Management;

namespace BusinessLayerUtility
{
    public class BusinessLayer
    {
        public OleDbCommand objCmd;
        public OleDbConnection objCon;
        public string conString = null;
        public string Query = "";
        public OleDbDataAdapter da;
        public static string UserName_Static;
        public static int UserId_Static;

        public void Connect()
        {
            //conString = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=\\198.168.2.3\Yashwant\Projects\Surya Hospital\SPApplication\Database\MDAppsDB.mdb";

            conString = System.Configuration.ConfigurationManager.ConnectionStrings["MyCon"].ToString();

            //conString = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=\\GRAVITY-PC\Yashwant\Projects\Surya Hospital\SPApplication\Database\MDAppsDB.mdb";
            
            //conString = @"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=D:\Yashwant\Projects\Surya Hospital\SPApplication\Database\MDAppsDB.mdb";
            //conString = System.Configuration.ConfigurationManager.ConnectionStrings["MyCon"].ToString();
            objCon = new OleDbConnection(conString);
            objCon.Open();
        }

        public int Function_ExecuteNonQuery()
        {
            RedundancyLogics objRL = new RedundancyLogics();
            int Result = 0;
            try
            {
                Connect();
                objCmd = new OleDbCommand(Query, objCon);
                Result = objCmd.ExecuteNonQuery();
                objCon.Close();
            }
            catch (Exception ex1) {objRL.ErrorMessge(ex1.ToString()); }
            finally { GC.Collect(); }
            return Result;
        }

        public DataSet ReturnDataSet()
        {
            RedundancyLogics objRL = new RedundancyLogics();
            DataSet ds = new DataSet();
            try
            {
                Connect();
                objCmd = new OleDbCommand(Query, objCon);
                da = new OleDbDataAdapter(objCmd);
                da.Fill(ds);
                objCon.Close();
            }
            catch (Exception ex1) { objRL.ErrorMessge(ex1.ToString()); }
            finally { GC.Collect(); objCon.Close(); }

            return ds;
        }

        //public OleDbDataReader ReturnDataReader()
        //{
        //    OleDbDataReader ds ;
        //    RedundancyLogics objRL = new RedundancyLogics();
            
        //    try
        //    {
        //        Connect();
        //        objCmd = new OleDbCommand(Query, objCon);
        //        ds = objCmd.ExecuteReader();
        //        //da = new OleDbDataAdapter(objCmd);
        //        //da.Fill(ds);
        //        objCon.Close();
        //        //return ds;
        //    }
        //    catch (Exception ex1) { objRL.ErrorMessge(ex1.ToString()); return ds; }
        //    finally { GC.Collect(); objCon.Close(); }

        //    return ds;
        //}

        public DataTable ReturnDataTable()
        {
            RedundancyLogics objRL = new RedundancyLogics();
            DataTable dt = new DataTable();
            try
            {
                Connect();
                objCmd = new OleDbCommand(Query, objCon);
                da = new OleDbDataAdapter(objCmd);
                da.Fill(dt);
                objCon.Close();
            }
            catch (Exception ex1) { objRL.ErrorMessge(ex1.ToString()); }
            finally { GC.Collect(); }

            return dt;
        }

     

        public string GetMacAddress()
        {
            string macAddresses = string.Empty;

            foreach (NetworkInterface nic in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (nic.OperationalStatus == OperationalStatus.Up)
                {
                    macAddresses += nic.GetPhysicalAddress().ToString();
                    break;
                }
            }
            return macAddresses;
        }

        public string GetMacAddressNew()
        {
            string macAddresses = string.Empty;

            ManagementClass mc = new ManagementClass("Win32_NetworkAdapterConfiguration");
            ManagementObjectCollection moc = mc.GetInstances();
            string MACAddress = "";

            foreach (ManagementObject mo in moc)
            {
                if (mo["MacAddress"] != null)
                {
                    MACAddress = mo["MacAddress"].ToString();
                }
            }

            //Yashwant Machine Address-: 00:27:0E:0C:4E:81
            //Pushkaraj Sir Machine Address-: 
            //Laptop Address-: 00:1D:72:25:FE:5D

            macAddresses = MACAddress;
            return macAddresses;
            //if (MACAddress != "00:26:22:CF:4F:61")
            //{
            //    //objMUC.ShowMessageBox(52, 9);
            //    Application.Exit();
            //}
        }

        //Password Encription Decrypt
        public static string Encrypt(string toEncrypt, bool useHashing)
        {
            byte[] keyArray;
            byte[] toEncryptArray = UTF8Encoding.UTF8.GetBytes(toEncrypt);

            System.Configuration.AppSettingsReader settingsReader =
                                                new AppSettingsReader();
            // Get the key from config file

            string key = (string)settingsReader.GetValue("SecurityKey",
                                                             typeof(String));
            //System.Windows.Forms.MessageBox.Show(key);
            //If hashing use get hashcode regards to your key
            if (useHashing)
            {
                MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
                keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
                //Always release the resources and flush data
                // of the Cryptographic service provide. Best Practice

                hashmd5.Clear();
            }
            else
                keyArray = UTF8Encoding.UTF8.GetBytes(key);

            TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();
            //set the secret key for the tripleDES algorithm
            tdes.Key = keyArray;
            //mode of operation. there are other 4 modes.
            //We choose ECB(Electronic code Book)
            tdes.Mode = CipherMode.ECB;
            //padding mode(if any extra byte added)

            tdes.Padding = PaddingMode.PKCS7;

            ICryptoTransform cTransform = tdes.CreateEncryptor();
            //transform the specified region of bytes array to resultArray
            byte[] resultArray =
              cTransform.TransformFinalBlock(toEncryptArray, 0,
              toEncryptArray.Length);
            //Release resources held by TripleDes Encryptor
            tdes.Clear();
            //Return the encrypted data into unreadable string format
            return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        }

        public static string Decrypt(string cipherString, bool useHashing)
        {
            byte[] keyArray;
            //get the byte code of the string

            byte[] toEncryptArray = Convert.FromBase64String(cipherString);

            System.Configuration.AppSettingsReader settingsReader =
                                                new AppSettingsReader();
            //Get your key from config file to open the lock!
            string key = (string)settingsReader.GetValue("SecurityKey",
                                                         typeof(String));

            if (useHashing)
            {
                //if hashing was used get the hash code with regards to your key
                MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
                keyArray = hashmd5.ComputeHash(UTF8Encoding.UTF8.GetBytes(key));
                //release any resource held by the MD5CryptoServiceProvider

                hashmd5.Clear();
            }
            else
            {
                //if hashing was not implemented get the byte code of the key
                keyArray = UTF8Encoding.UTF8.GetBytes(key);
            }

            TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();
            //set the secret key for the tripleDES algorithm
            tdes.Key = keyArray;
            //mode of operation. there are other 4 modes. 
            //We choose ECB(Electronic code Book)

            tdes.Mode = CipherMode.ECB;
            //padding mode(if any extra byte added)
            tdes.Padding = PaddingMode.PKCS7;

            ICryptoTransform cTransform = tdes.CreateDecryptor();
            byte[] resultArray = cTransform.TransformFinalBlock(
                                 toEncryptArray, 0, toEncryptArray.Length);
            //Release resources held by TripleDes Encryptor                
            tdes.Clear();
            //return the Clear decrypted TEXT
            return UTF8Encoding.UTF8.GetString(resultArray);
        }

        public void FillComboBox(ComboBox cmb,string DisplayMember,string ValueMember)
        {
            try
            {
                DataSet ds = new DataSet();
                ds = ReturnDataSet();
                if (ds.Tables[0].Rows.Count > 0)
                {
                    cmb.DataSource = ds.Tables[0];
                    cmb.DisplayMember = DisplayMember;
                    cmb.ValueMember = ValueMember;
                }
            }
            catch (Exception ex1) { MessageBox.Show(ex1.ToString()); }
            finally { GC.Collect(); }
        }

    }
}
