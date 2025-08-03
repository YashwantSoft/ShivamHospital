using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Diagnostics;
using System.Windows.Forms;
using System.Net;
using NuGet;

namespace BusinessLayerUtility
{
    public class CPSMSUtil
    {
        BusinessLayer objBL = new BusinessLayer();
        RedundancyLogics objRL = new RedundancyLogics();
        ErrorProvider objEP = new ErrorProvider();
        QueryLayer objQL = new QueryLayer();

        private string username;
        private string password;

        public CPSMSUtil(string username, string password)
        {
            this.username = username;
            this.password = password;
        }

        public Result sendSMS()
        {
            // Declarations
            string url;
            string serverResult;
            long l;
            Result result;

            // Build the URL request for sending SMS.


            url = "http://smsc.vianett.no/ActiveServer/MT/?"
                + "username=" + System.Web.HttpUtility.UrlEncode(username)
                + "&password=" + System.Web.HttpUtility.UrlEncode(password)
                + "&destinationaddr=" + System.Web.HttpUtility.UrlEncode(BusinessLayer.SenderMobile_SMS, System.Text.Encoding.GetEncoding("ISO-8859-1"))
                + "&message=" + System.Web.HttpUtility.UrlEncode(BusinessLayer.Message_SMS, System.Text.Encoding.GetEncoding("ISO-8859-1"))
                + "&refno=1";


          
            // Check if the message sender is numeric or alphanumeric.
            if (long.TryParse(BusinessLayer.DestinationMobile_SMS, out l))
            {
                url = url + "&sourceAddr=" + BusinessLayer.DestinationMobile_SMS;
            }
            else
            {
                url = url + "&fromAlpha=" + BusinessLayer.DestinationMobile_SMS;
            }
            // Send the SMS by submitting the URL request to the server. The response is saved as an XML string.
            serverResult = DownloadString(url);
            // Converts the XML response from the server into a more structured Result object.
            result = ParseServerResult(serverResult);
            // Return the Result object.
            return result;
        }

        /// <summary>
        /// Downloads the URL from the server, and returns the response as string.
        /// </summary>
        /// <param name="URL"></param>
        /// <returns>Returns the http/xml response as string</returns>
        /// <exception cref="WebException">WebException is thrown if there is a connection problem.</exception>
        private string DownloadString(string URL)
        {
            using (System.Net.WebClient wlc = new System.Net.WebClient())
            {
                // Create WebClient instanse.
                try
                {
                    // Download and return the xml response
                    return wlc.DownloadString(URL);
                }
                catch (WebException ex)
                {
                    // Failed to connect to server. Throw an exception with a customized text.
                    throw new WebException("Error occurred while connecting to server. " + ex.Message, ex);
                }
            }
        }


        /// <summary>
        /// Parses the XML code and returns a Result object.
        /// </summary>
        /// <param name="ServerResult">XML data from a request through HTTP API.</param>
        /// <returns>Returns a Result object with the parsed data.</returns>
        private Result ParseServerResult(string ServerResult)
        {
            System.Xml.XmlDocument xDoc = new System.Xml.XmlDocument();
            System.Xml.XmlNode ack;
            Result result = new Result();
            xDoc.LoadXml(ServerResult);
            ack = xDoc.GetElementsByTagName("ack")[0];
            result.ErrorCode = int.Parse(ack.Attributes["errorcode"].Value);
            result.ErrorMessage = ack.InnerText;
            result.Success = (result.ErrorCode == 0);
            return result;
        }

        /// <summary>
        /// The Result object from the SendSMS function, which returns Success(Boolean), ErrorCode(Integer), ErrorMessage(String).
        /// </summary>
        public class Result
        {
            public bool Success;
            public int ErrorCode;
            public string ErrorMessage;
        }

    }
}
