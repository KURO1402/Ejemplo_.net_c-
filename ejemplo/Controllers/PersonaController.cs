using ejemplo.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ejemplo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonaController : ControllerBase
    {
        [HttpGet]

        public ActionResult<List<PersonaModel>> ObtenerPersonas()
        {
            List<PersonaModel> resultado = new List<PersonaModel>();

            resultado.Add(new PersonaModel(){
                ApellidoMaterno = "Orosco",
                ApellidoPaterno = "Yauri",
                Celular = "987654321",
                Direccion = "Calle Real",
                Nombre = "Pablo",
                NumeroDocumento = "DNI",
                Sexo = "Masculino"
            });

            for (int i = 0; i < 10; i++)
            {
                PersonaModel tmp = new PersonaModel();
                tmp.ApellidoMaterno = "Orosco";
                tmp.ApellidoPaterno = "Yauri";
                tmp.Celular = "987654321";
                tmp.Direccion = "Calle Real";
                tmp.Nombre = "Pablo";
                tmp.NumeroDocumento = "DNI";
                tmp.Sexo = "Masculino";
                resultado.Add(tmp);
            }

            return Ok(resultado);
        }
    }
}
