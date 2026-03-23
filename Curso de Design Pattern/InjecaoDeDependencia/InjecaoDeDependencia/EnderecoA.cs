using System;

namespace InjecaoDeDependencia
{
    public class EnderecoA: IObjetoEndereco
    {
        public String Rua { get; set; }
        public int Numero { get; set; }        
    }
}
