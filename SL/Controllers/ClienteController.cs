using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SL.Controllers
{
    public class ClienteController : Controller
    {
        // GET: Cliente
        [HttpGet]   
        public ML.Result GetAll()
        {
            ML.Result result = new ML.Result();
            result = BL.Cliente.GetAll();

            return result;
        }
    }
}