using System.ComponentModel.DataAnnotations;

namespace WebApiMovMens.DTO
{
    public class ClientesDTO
    {
        [Required]
        public string? CPFCNPJ { get; set; }
        public string? NOME { get; set; }
        public string? RUA { get; set; }
        public string? BAIRRO { get; set; }
        public string? CIDADE { get; set; }
        public string? NUMERO { get; set; }
        public string? ESTADO { get; set; }
        public string? PAIS { get; set; }
        public string? CEP { get; set; }
    }
}
