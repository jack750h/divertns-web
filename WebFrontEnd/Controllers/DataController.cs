using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace WebFrontEnd.Controllers
{
    [RoutePrefix("api")]
    public class DataController : ApiController
    {
        private readonly ProductService productService = new ProductService();
        private readonly DepotService depotService = new DepotService();
        private readonly DataService dataService = new DataService();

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
                if (dataService.InsertScanline(info))
                    return Ok();
                else
                    return BadRequest();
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
                if (dataService.InsertQC(info))
                    return Ok();
                else
                    return BadRequest();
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
                if (dataService.InsertQCE(info))
                    return Ok();
                else
                    return BadRequest();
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
                if (dataService.InsertReceiving(info))
                    return Ok();
                else
                    return BadRequest();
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
                if (dataService.InsertShipping(info))
                    return Ok();
                else
                    return BadRequest();
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}
