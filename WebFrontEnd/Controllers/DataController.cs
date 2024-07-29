using Model;
using Newtonsoft.Json;
using Service;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace WebFrontEnd.Controllers
{
    [RoutePrefix("api")]
    public class DataController : ApiController
    {
        private readonly ProductService productService = new ProductService();
        private readonly DepotService depotService = new DepotService();
        private readonly DataService dataService = new DataService();

        [Route("upload-database")]
        [HttpPost]
        public IHttpActionResult UploadDatabase()
        {
            if (!Request.Content.IsMimeMultipartContent())
            {
                return BadRequest("Unsupported media type");
            }

            var provider = new MultipartMemoryStreamProvider();
            Request.Content.ReadAsMultipartAsync(provider).Wait();

            foreach (var file in provider.Contents)
            {
                if (file.Headers.ContentDisposition.Name.Trim('"') == "database")
                {
                    var filename = file.Headers.ContentDisposition.FileName.Trim('"');
                    var buffer = file.ReadAsByteArrayAsync().Result;

                    // Process the file here
                    bool success = ProcessUploadedDatabaseFile(filename, buffer);

                    if (success)
                    {
                        return Ok("Database uploaded successfully");
                    }
                    else
                    {
                        return BadRequest("Failed to process the uploaded database");
                    }
                }
            }

            return BadRequest("No file found in the request");
        }

        private bool ProcessUploadedDatabaseFile(string filename, byte[] fileContent)
        {
            try
            {
                string jsonContent = System.Text.Encoding.UTF8.GetString(fileContent);

                // Parse the JSON
                var jsonData = JsonConvert.DeserializeObject<List<TableData>>(jsonContent);

                foreach (var table in jsonData)
                {
                    if (table.first == "scanline")
                    {
                        foreach (var scanline in table.second)
                        {
                            // Convert each scanline object to JSON
                            string singleRecordJson = JsonConvert.SerializeObject(scanline);

                            // Upload each record individually
                            dataService.UploadDatabase(singleRecordJson);
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                // Log the exception
                System.Diagnostics.Debug.WriteLine($"Error processing uploaded file: {ex.Message}");
                return false;
            }
        }

        // Define classes to match your JSON structure
        public class TableData
        {
            public string first { get; set; }
            public List<ScanlineData> second { get; set; }
        }

        public class ScanlineData
        {
            public string tagNumber { get; set; }
            public string qcTagNumber { get; set; }
            public string prefix { get; set; }
            public string idCode { get; set; }
            public string driverInitials { get; set; }
            public string trailerNumber { get; set; }
            public string depotCard { get; set; }
            public string productID { get; set; }
            public string quantity { get; set; }
            public string container { get; set; }
            public string date { get; set; }
            public string time { get; set; }
            public string type { get; set; }
            public bool rejected { get; set; }
            public bool printed { get; set; }
            public bool isQC { get; set; }
            public bool sent { get; set; }
        }

        [Route("productlist")]
        [HttpGet]
        public IHttpActionResult GetProducts()
        {
            return Ok(productService.GetEnabledProducts());
        }

        [Route("depotlist")]
        [HttpGet]
        public IHttpActionResult GetDepots()
        {
            return Ok(depotService.GetDepotLocations());
        }

        [Route("getLCs")]
        [HttpGet]
        public IHttpActionResult GetLCs()
        {
            return Ok(dataService.GetCompactionLCs());
        }

        [Route("getQC")]
        [HttpGet]
        public IHttpActionResult GetQCForImport()
        {
            return Ok(dataService.GetQCForImport());
        }

        [Route("insertScanline")]
        [HttpPost]
        public IHttpActionResult InsertScanline([FromBody] Scanline info)
        {
            try
            {
                var result = dataService.InsertScanline(info);
                switch (result)
                {
                    case InsertResult.Success:
                        return Ok();
                    case InsertResult.AlreadyExists:
                        return Conflict();
                    case InsertResult.OtherFailure:
                        return BadRequest();
                    default:
                        return BadRequest();
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [Route("insertQC")]
        [HttpPost]
        public IHttpActionResult InsertQC([FromBody] QualityControl info)
        {
            try
            {
                var result = dataService.InsertQC(info);
                switch (result)
                {
                    case InsertResult.Success:
                        return Ok();
                    case InsertResult.AlreadyExists:
                        return Conflict();
                    case InsertResult.OtherFailure:
                        return BadRequest();
                    default:
                        return BadRequest();
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [Route("insertQCE")]
        [HttpPost]
        public IHttpActionResult InsertQCE([FromBody] QCE info)
        {
            try
            {
                var result = dataService.InsertQCE(info);
                switch (result)
                {
                    case InsertResult.Success:
                        return Ok();
                    case InsertResult.AlreadyExists:
                        return Conflict();
                    case InsertResult.OtherFailure:
                        return BadRequest();
                    default:
                        return BadRequest();
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [Route("insertReceiving")]
        [HttpPost]
        public IHttpActionResult InsertReceiving([FromBody] Receiving info)
        {
            try
            {
                var result = dataService.InsertReceiving(info);
                switch (result)
                {
                    case InsertResult.Success:
                        return Ok();
                    case InsertResult.AlreadyExists:
                        return Conflict();
                    case InsertResult.OtherFailure:
                        return BadRequest();
                    default:
                        return BadRequest();
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [Route("insertShipping")]
        [HttpPost]
        public IHttpActionResult InsertShipping([FromBody] Shipping info)
        {
            try
            {
                var result = dataService.InsertShipping(info);
                switch (result)
                {
                    case InsertResult.Success:
                        return Ok();
                    case InsertResult.AlreadyExists:
                        return Conflict();
                    case InsertResult.OtherFailure:
                        return BadRequest();
                    default:
                        return BadRequest();
                }
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}
