using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace WebApplication2.Controllers
{
    public class ClienteController : ApiController
    {
        public ML.Result GetAll()
        {
            ML.Result result = new ML.Result();
            result = BL.Cliente.GetAll();

            return result;
        }

        public ML.Result GetbyId(int IdCliente)
        {
            ML.Result result = new ML.Result();
            result = BL.Cliente.GetbyId(IdCliente);
            return result;
        }
        [HttpPost]
        public ML.Result Add([FromBody] ML.Cliente cliente)
        {
            ML.Result result = new ML.Result();
            result = BL.Cliente.Add(cliente);

            return result;
        }
        [HttpPut]
        public ML.Result Update(ML.Cliente cliente)
        {
            ML.Result result = new ML.Result();
            result = BL.Cliente.Update(cliente);

            return result;
        }
        [HttpDelete]
        public ML.Result Delete(int IdCliente)
        {
            ML.Result result = new ML.Result();
            result = BL.Cliente.Delete(IdCliente);

            return result;
        }
    }
}
