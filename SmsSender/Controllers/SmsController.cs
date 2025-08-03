namespace SmsSender.Controllers
{
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("api/[controller]")]
    public class SmsController : ControllerBase
    {
        public class SmsRequest
        {
            public string Numero { get; set; } = string.Empty;
            public string Codigo { get; set; } = string.Empty;
        }

        [HttpPost]
        public IActionResult ReceberSms([FromBody] SmsRequest sms)
        {
            if (string.IsNullOrWhiteSpace(sms.Numero) || string.IsNullOrWhiteSpace(sms.Codigo))
            {
                return BadRequest("Número e Código não podem ser nulos ou vazios.");
            }

            // Aqui você pode enviar os dados (sms.Numero, sms.Codigo) para o site da empresa via HTTP.
            Console.WriteLine($"Recebido número: {sms.Numero}, código: {sms.Codigo}");

            return Ok(new { sucesso = true });
        }
    }
}
