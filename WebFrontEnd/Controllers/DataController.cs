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
    }
}
