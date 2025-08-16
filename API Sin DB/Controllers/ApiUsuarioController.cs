using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;


namespace API_Sin_DB.Controllers
{
    public class ApiUsuarioController : ApiController
    {
        // GET: ApiUsuario
        [HttpGet]
        [Route("api/Usuario/GetAll")]
        public async Task<IHttpActionResult> GetAll(string sortedBy)
        {
            ML.Result result = await BL.Usuario.GetAll(sortedBy);


            if (result.Correct)
            {
                return Ok(result.Objects);

            }

            else
            {
                return BadRequest(result.ErrorMessage);

            }

        }


        [HttpPost]
        [Route("api/Usuario/Agregar")]
        public async Task<IHttpActionResult> Agregar([FromBody] ML.Usuario usuario)
        {
            ML.Result result = await Task.Run(() => BL.Usuario.Agregar(usuario));


            if (result.Correct)
            {
                return Ok(result);
            }
            else { return BadRequest(result.ErrorMessage); }

        }



        [HttpPut]
        [Route("api/Usuario/Actualizar")]
        public async Task<IHttpActionResult> Actualizar([FromBody] ML.Usuario usuario)
        {
            ML.Result result = await Task.Run(() => BL.Usuario.Actualizar(usuario));


            if (result.Correct)
            {
                return Ok(result);
            }
            else { return BadRequest(result.ErrorMessage); }


        }



        [HttpDelete]
        [Route("api/Usuario/Eliminar/{idUsuario}")]
        public async Task<IHttpActionResult> Eliminar(Guid idUsuario)
        {
            ML.Result result = await Task.Run(() => BL.Usuario.Eliminar(idUsuario));


            if (result.Correct)
            {
                return Ok(result);
            }
            else { return BadRequest(result.ErrorMessage); }


        }



        [HttpPost]
        [Route("api/Usuario/Login")]
        public async Task<IHttpActionResult> Login(string taxId, string password)
        {
            ML.Result result = await Task.Run(() => BL.Usuario.Login(taxId, password));


            if (result.Correct)
            {
                return Ok(result.Correct);

            }
            else { return BadRequest(result.ErrorMessage); }

        }





    }
}