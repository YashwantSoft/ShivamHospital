using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.IO;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Drive.v3.Data;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using System.Threading;

namespace googleDriveBackup
{
    class Program
    {
        public static string[] Scopes = { DriveService.Scope.Drive };
        public static string ApplicationName = "LaxmiClinicBackup";

        static void Main(string[] args)
        {
            UserCredential credential;

            string FilePath = @"H:\Backup 04-09-2019\SPApplication\SPApplication\credentials.json";

            using (var stream =
                new FileStream(FilePath, FileMode.Open, FileAccess.Read))
            {
                // The file token.json stores the user's access and refresh tokens, and is created
                // automatically when the authorization flow completes for the first time.
                string credPath = "token.json";
                credential = GoogleWebAuthorizationBroker.AuthorizeAsync(
                    GoogleClientSecrets.Load(stream).Secrets,
                    Scopes,
                    "user",
                    CancellationToken.None,
                    new FileDataStore(credPath, true)).Result;
                Console.WriteLine("Credential file saved to: " + credPath);
            }

            // Create Drive API service.
            var service = new DriveService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = ApplicationName,
            });

            Upload_DB_File("D:\\laxmidb.sql", service);

            //// Define parameters of request.
            //FilesResource.ListRequest listRequest = service.Files.List();
            //listRequest.PageSize = 10;
            //listRequest.Fields = "nextPageToken, files(id, name)";

            // List files.
            //IList<Google.Apis.Drive.v3.Data.File> files = listRequest.Execute()
            //    .Files;

            ////files.Add(0,  );
            //Console.WriteLine("D:\\laxmi");

            ////Console.WriteLine("D:\\laxmi");

            //if (files != null && files.Count > 0)
            //{
            //    foreach (var file in files)
            //    {
            //        Console.WriteLine("{0} ({1})", file.Name, file.Id);
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("No files found.");
            //}
            //Console.Read();


            //var fileMetadata = new System.IO.File()
            //{
            //    Name = "photo.jpg"
            //};
            //FilesResource.CreateMediaUpload request;
            //using (var stream = new System.IO.FileStream("files/photo.jpg",
            //                        System.IO.FileMode.Open))
            //{
            //    request = service.Files.Create(
            //        fileMetadata, stream, "image/jpeg");
            //    request.Fields = "id";
            //    request.Upload();
            //}
            //var file = request.ResponseBody;
            //Console.WriteLine("File ID: " + file.Id);
        }

        public static void Upload_DB_File(string path, DriveService service)
        {
            var fileMataData = new Google.Apis.Drive.v3.Data.File();
            fileMataData.Name = Path.GetFileName(path);
            fileMataData.MimeType = "text/sql";
            FilesResource.CreateMediaUpload request;

            using (var stream = new System.IO.FileStream(path, System.IO.FileMode.Open))
            {
                request = service.Files.Create(fileMataData, stream, "text/sql");
                request.Fields = "id";
                request.Upload();
            }
            var file = request.ResponseBody;
            //MessageBox.Show(file.Id.ToString());
        }
    }
}
