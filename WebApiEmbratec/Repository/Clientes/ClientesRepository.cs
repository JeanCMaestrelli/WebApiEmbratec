using Oracle.ManagedDataAccess.Client;
using System.Data;
using WebApiMovMens.DTOs;
using WebApiMovMens.Context;
using System.Collections.Generic;
using WebApiMovMens.Interfaces.Clientes;
using WebApiMovMens.DTO;
using System.Runtime.ConstrainedExecution;
using Dapper;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Security.Cryptography;
using WebApiMovMens.Service;
using Newtonsoft.Json;
using System.Text;
using RmwsDataServer;
using System.Security.Authentication.ExtendedProtection;
using System.ServiceModel.Channels;
using System.ServiceModel;
using System.Xml;


namespace WebApiMovMens.Repository.Clientes
{
    public class ClientesRepository : ClientesInterface
    {
        private readonly DapperContext _context;
        StringBuilder logger = new StringBuilder();

        public ClientesRepository(DapperContext context)
        {
            _context = context;
        }

        public ResponseDtoWithData<CreateClienteDTO> CadastrarClientes(ClientesDTO clientes)
        {
            var responseFCFO = new ResponseDtoWithData<CreateClienteDTO>();
            responseFCFO.IsOk = false;
            var responseParamint = new ResponseDto();
            responseParamint.IsOk = false;

            var ConsultaCliente = ConsultarCliente(clientes);//fcfo
            if (ConsultaCliente != null && ConsultaCliente.Data != null && ConsultaCliente.IsOk) 
            {
                if(ConsultaCliente.Data.Count == 0)
                {
                    responseFCFO = CadastrarFcfo(clientes);
                }
                else
                {
                    responseFCFO.IsOk = true;
                    responseFCFO.Data = ConsultaCliente.Data;
                }
            }

            ConsultaCliente = ConsultarCliente(clientes,1);//paramintcli
            if (ConsultaCliente != null && ConsultaCliente.Data != null && ConsultaCliente.IsOk)
            {
                if (ConsultaCliente.Data.Count == 0)
                {
                    var aux = responseFCFO.Data.FirstOrDefault();
                    responseParamint = CadastrarParamintCli(aux, clientes);
                }
                else 
                {
                    responseParamint.IsOk = true;
                }
            }

            if(responseFCFO.IsOk && responseParamint.IsOk)
            {
                return new ResponseDtoWithData<CreateClienteDTO>
                {
                    IsOk = true,
                    Data = responseFCFO.Data,
                };
            }

            return new ResponseDtoWithData<CreateClienteDTO>
            {
                IsOk = false,
                Error = logger.ToString()
            };
        }

        private ResponseDtoWithData<CreateClienteDTO> ConsultarCliente(ClientesDTO cliente, int tipo = 0)
        {
            var _cpfcnpj = Helper.SemFormatacao(cliente.CPFCNPJ);
            if(_cpfcnpj.Length == 14)
            {
                cliente.CPFCNPJ = Helper.FormatCNPJ(_cpfcnpj);
            }
            else if(_cpfcnpj.Length == 11)
            {
                cliente.CPFCNPJ = Helper.FormatCPF(_cpfcnpj);
            }
            else
            {
                logger.AppendLine("Formatação de CPFCNPJ incorreto.");
                return new ResponseDtoWithData<CreateClienteDTO>
                {
                    IsOk = false,
                };
            }

            string query = "";
            using (var connection = _context.CreateConnection())
            {
                try
                {
                    if (tipo == 0)
                    {
                        query = "select cgccfo as cpfcnpj,nome,rua,bairro,cidade,numero,codetd as estado,pais,cep," +
                        $"codcoligada as codcolcfo,codcfo from fcfo where cgccfo = '{cliente.CPFCNPJ}'";
                    }
                    else if (tipo == 1)
                    {
                        query = "select cpfcnpj,nome,rua,bairro,cidade,numero,estado,pais,cep," +
                        $"codcolcfo,codcfo from zmdparamintcli where cpfcnpj = '{cliente.CPFCNPJ}'";
                    }
                    

                    var result = connection.Query<CreateClienteDTO>(query);

                    connection.Close();
                    connection.Dispose();

                    return new ResponseDtoWithData<CreateClienteDTO>
                    {
                        IsOk = true,
                        Error = "",
                        Data = result.ToList()
                    };
                }
                catch (OracleException e)
                {
                    connection.Close();
                    logger.AppendLine(e.Message);
                    return new ResponseDtoWithData<CreateClienteDTO>
                    {
                        IsOk = false,
                    };
                }
            }
        }

        public ResponseDto parserXMl(ClientesDTO cliente)
        {
            try
            {
                var xml =
@"
            <FinCFOBR>
                <FCFO>
                    <CODCOLIGADA>0</CODCOLIGADA>
                    <CODCFO>-1</CODCFO>
                    <NOMEFANTASIA>[NOMEFANTASIA]</NOMEFANTASIA>
                    <NOME>[NOME]</NOME>
                    <CGCCFO>[CGCCFO]</CGCCFO>
                    <PAGREC>1</PAGREC>
                    <RUA>[RUA]</RUA>
                    <NUMERO>[NUMERO]</NUMERO>
                    <BAIRRO>[BAIRRO]</BAIRRO>
                    <CODETD>[CODETD]</CODETD>
                    <CEP>[CEP]</CEP>
                    <CODTCF>04</CODTCF>
                    <ATIVO>1</ATIVO>
                    <LIMITECREDITO>0</LIMITECREDITO>
                    <DATAULTALTERACAO>[DATAULTALTERACAO]</DATAULTALTERACAO>
                    <DATACRIACAO>[DATACRIACAO]</DATACRIACAO>
                    <VALOROP1>0</VALOROP1>
                    <VALOROP2>0</VALOROP2>
                    <VALOROP3>0</VALOROP3>
                    <PATRIMONIO>0</PATRIMONIO>
                    <NUMFUNCIONARIOS>0</NUMFUNCIONARIOS>
                    <CODCOLTCF>0</CODCOLTCF>
                    <CODMUNICIPIO>[CODMUNICIPIO]</CODMUNICIPIO>
                    <PESSOAFISOUJUR>[PESSOAFISOUJUR]</PESSOAFISOUJUR>
                    <CFOIMOB>0</CFOIMOB>
                    <VALFRETE>0</VALFRETE>
                    <CONTRIBUINTEISS>0</CONTRIBUINTEISS>
                    <NUMDEPENDENTES>0</NUMDEPENDENTES>
                    <USUARIOALTERACAO>mestre</USUARIOALTERACAO>
                    <ORGAOPUBLICO>0</ORGAOPUBLICO>
                    <IDCFO>-1</IDCFO>
                    <VROUTRASDEDUCOESIRRF>0</VROUTRASDEDUCOESIRRF>
                    <RAMOATIV>0</RAMOATIV>
                    <OPTANTEPELOSIMPLES>0</OPTANTEPELOSIMPLES>
                    <RETENCAOISS>0</RETENCAOISS>
                    <PORTE>0</PORTE>
                    <TIPOOPCOMBUSTIVEL>3</TIPOOPCOMBUSTIVEL>
                    <IDPAIS>[IDPAIS]</IDPAIS>
                    <NUMDIASATRASO>0</NUMDIASATRASO>
                    <NACIONALIDADE>0</NACIONALIDADE>
                    <CALCULAAVP>0</CALCULAAVP>
	                <CODRECEITA>0000</CODRECEITA>
                    <RECCREATEDBY>[RECCREATEDBY]</RECCREATEDBY>
                    <RECCREATEDON>[RECCREATEDON]</RECCREATEDON>
                    <RECMODIFIEDBY>[RECMODIFIEDBY]</RECMODIFIEDBY>
                    <RECMODIFIEDON>[RECMODIFIEDON]</RECMODIFIEDON>
                    <SITUACAONIF>0</SITUACAONIF>
                    <ENTIDADEEXECUTORAPAA>0</ENTIDADEEXECUTORAPAA>
                    <APOSENTADOOUPENSIONISTA>0</APOSENTADOOUPENSIONISTA>
                    <SOCIOCOOPERADO>0</SOCIOCOOPERADO>
                </FCFO>
                <FCFOCOMPL>
                    <CODCOLIGADA>0</CODCOLIGADA>
                    <CODCFO>-1</CODCFO>
                </FCFOCOMPL>
            </FinCFOBR>
            ";
                xml = xml
                .Replace("[NOMEFANTASIA]", cliente.NOME.Trim().ToUpper())
                .Replace("[NOME]", cliente.NOME.Trim().ToUpper())
                .Replace("[CGCCFO]", cliente.CPFCNPJ.Trim())
                .Replace("[RUA]", cliente.RUA.Trim().ToUpper())
                .Replace("[NUMERO]", cliente.NUMERO.Trim().ToUpper())
                .Replace("[BAIRRO]", cliente.BAIRRO.Trim().ToUpper())
                .Replace("[CODETD]", cliente.ESTADO.Trim().ToUpper())
                .Replace("[CEP]", cliente.CEP.Trim())
                .Replace("[DATAULTALTERACAO]", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssK"))
                .Replace("[DATACRIACAO]", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssK"))
                .Replace("[CODMUNICIPIO]", "")
                .Replace("[PESSOAFISOUJUR]", Helper.SemFormatacao(cliente.CPFCNPJ).Length == 11 ? "F" : "J")
                .Replace("[IDPAIS]", "1")
                .Replace("[RECCREATEDBY]", "INTEGRADOR")
                .Replace("[RECCREATEDON]", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssK"))
                .Replace("[RECMODIFIEDBY]", "INTEGRADOR")
                .Replace("[RECMODIFIEDON]", DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ssK"));

                return new ResponseDto
                {
                    IsOk = true,
                    Error = xml
                };
            }
            catch (Exception ex)
            {
                logger.AppendLine(ex.Message);
                return new ResponseDto
                {
                    IsOk = false,
                };
            }
        }

        private ResponseDtoWithData<CreateClienteDTO> CadastrarFcfo(ClientesDTO cliente)
        {

            string dataserver = "";
            string UserName = (System.Environment.GetEnvironmentVariable("TOTVS_RM_USER") ?? throw new System.InvalidOperationException("Configure TOTVS_RM_USER."));
            string Password = (System.Environment.GetEnvironmentVariable("TOTVS_RM_PASSWORD") ?? throw new System.InvalidOperationException("Configure TOTVS_RM_PASSWORD."));

            try
            {
                var xml = parserXMl(cliente);
                if (xml.IsOk == true)
                {
                    BasicHttpBinding binding = new BasicHttpBinding
                    {
                        SendTimeout = TimeSpan.FromSeconds(30),
                        MaxBufferSize = int.MaxValue,
                        MaxReceivedMessageSize = int.MaxValue,
                        AllowCookies = true,
                        ReaderQuotas = XmlDictionaryReaderQuotas.Max
                    };
                    binding.Security.Mode = BasicHttpSecurityMode.TransportCredentialOnly;
                    binding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Basic;
                    binding.Security.Transport.ProxyCredentialType = HttpProxyCredentialType.Basic;
                    binding.Security.Transport.Realm = "";
                    binding.Security.Message.ClientCredentialType = BasicHttpMessageCredentialType.UserName;
                    binding.Security.Transport.ExtendedProtectionPolicy = new ExtendedProtectionPolicy(PolicyEnforcement.Never);
                    //EndpointAddress endpoint = new EndpointAddress("http://127.0.0.1:8066/wsDataServer/IwsDataServer");//DEV
                    EndpointAddress endpoint = new EndpointAddress("http://127.0.0.1:8051/wsDataServer/IwsDataServer");//PROD

                    var client = new IwsDataServerClient(binding, endpoint);

                    client.ClientCredentials.UserName.UserName = UserName;
                    client.ClientCredentials.UserName.Password = Password;

                    using (OperationContextScope scope = new OperationContextScope(client.InnerChannel))
                    {
                        var httpRequestProperty = new HttpRequestMessageProperty();
                        httpRequestProperty.Headers[System.Net.HttpRequestHeader.Authorization] = "Basic " +
                                     Convert.ToBase64String(Encoding.ASCII.GetBytes(UserName + ":" + Password));
                        OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = httpRequestProperty;

                        // usei xml.Error para receber o parse do xml
                        dataserver = client.SaveRecord("FinCfoDataBR", xml.Error, $"CodUsuario={UserName};CodColigada=20;CodSistema=T");
                    }

                    if (dataserver.Split(";")[0].Trim() == "0")
                    {
                        var retcadastro = new List<CreateClienteDTO>();

                        var cadastro = Mappper(cliente);

                        cadastro.CODCOLCFO = dataserver.Split(";")[0].Trim();
                        cadastro.CODCFO = dataserver.Split(";")[1].Trim();

                        retcadastro.Add(cadastro);

                        return new ResponseDtoWithData<CreateClienteDTO>
                        {
                            IsOk = true,
                            Data = retcadastro
                        };
                    }
                    else
                    {
                        logger.AppendLine(dataserver.Split("=")[0].Trim());
                        return new ResponseDtoWithData<CreateClienteDTO>
                        {
                            IsOk = false,
                        };
                    }
                }

                return new ResponseDtoWithData<CreateClienteDTO>
                {
                    IsOk = false,
                };

            }
            catch (Exception ex)
            {
                logger.AppendLine(ex.Message);
                return new ResponseDtoWithData<CreateClienteDTO>
                {
                    IsOk = false,
                };
            }
        }

        private ResponseDto CadastrarParamintCli(CreateClienteDTO clientes,ClientesDTO cliente)
        {
            var createCliente = new CreateClienteDTO();

            using var connection = _context.CreateConnection();
            {
                try
                {
                    var query = "insert into ZMDPARAMINTCLI " +
                    "( CPFCNPJ, NOME, RUA, BAIRRO, CIDADE, NUMERO, ESTADO, PAIS, CEP, STATUS, CODCOLCFO, CODCFO, JSON, XML, RETORNOXML, RECCREATEDBY, RECCREATEDON, RECMODIFIEDBY, RECMODIFIEDON ) " +
                    "values " +
                    $"('{clientes.CPFCNPJ}', " +
                    $"'{clientes.NOME.ToUpper()}', " +
                    $"'{clientes.RUA.ToUpper()}', " +
                    $"'{clientes.BAIRRO.ToUpper()}', " +
                    $"'{clientes.CIDADE.ToUpper()}', " +
                    $"'{clientes.NUMERO}', " +
                    $"'{clientes.ESTADO.ToUpper()}', " +
                    $"'{clientes.PAIS.ToUpper()}', " +
                    $"'{clientes.CEP}', " +
                    $"'0', " + //STATUS
                    $"'{clientes.CODCOLCFO}', " +
                    $"'{clientes.CODCFO}', " +
                    $"'{JsonConvert.SerializeObject(cliente).ToString()}', " +
                    $"'{clientes.XML}', " +
                    $"'{clientes.RETORNOXML}'," +
                    $" 'INTEGRADOR', SYSDATE, 'INTEGRADOR', SYSDATE)";

                    var result = connection.Execute(query);

                    connection.Close();
                    connection.Dispose();

                    return new ResponseDto
                    {
                        IsOk = true,
                    };
                }
                catch (OracleException e)
                {
                    connection.Close();
                    logger.AppendLine(e.Message);
                    return new ResponseDto
                    {
                        IsOk = false,
                    };
                }
            }
        }

        private CreateClienteDTO Mappper(ClientesDTO clientes)
        {
            var createCliente = new CreateClienteDTO();
            createCliente.CPFCNPJ = clientes.CPFCNPJ;
            createCliente.NOME = clientes.NOME;
            createCliente.RUA = clientes.RUA;
            createCliente.BAIRRO = clientes.BAIRRO;
            createCliente.CIDADE = clientes.CIDADE;
            createCliente.NUMERO = clientes.NUMERO;
            createCliente.ESTADO = clientes.ESTADO;
            createCliente.PAIS = clientes.PAIS;
            createCliente.CEP = clientes.CEP;
            return createCliente;
        }
    }
}
