namespace WebApiMovMens.DTO
{
    public class CreateClienteDTO
    {
        public string? CPFCNPJ { get; set; }
        public string? NOME { get; set; }
        public string? RUA { get; set; }
        public string? BAIRRO { get; set; }
        public string? CIDADE { get; set; }
        public string? NUMERO { get; set; }
        public string? ESTADO { get; set; }
        public string? PAIS { get; set; }
        public string? CEP { get; set; }
        public string? STATUS { get; set; }
        public string? CODCOLCFO { get; set; }
        public string? CODCFO { get; set; }
        public string? JSON { get; set; }
        public string? XML { get; set; }
        public string? RETORNOXML { get; set; }
        public string? RECCREATEDBY { get; set; }
        public DateTime? RECCREATEDON { get; set; }
        public string? RECMODIFIEDBY { get; set; }
        public DateTime? RECMODIFIEDON { get; set; }
    }
}
