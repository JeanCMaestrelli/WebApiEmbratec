using WebApiMovMens.DTO;
using WebApiMovMens.DTOs;

namespace WebApiMovMens.Interfaces.Clientes
{
    public interface ClientesInterface
    {
        public ResponseDtoWithData<CreateClienteDTO> CadastrarClientes(ClientesDTO cliente);

        //public ResponseDto AtualizarUsuarios(ClientesDTO usuario);
        //public ResponseDto DeletarUsuarios(string codusuario);
        //public ResponseDtoWithData<ClientesDTO> GetAllUsuarios();
    }
}
