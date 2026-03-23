using System;

namespace InjecaoDeDependencia
{
    public class EnderecoB: IObjetoEndereco
    {
        public String Cidade { get; set; }
        public String UF { get; set; }        
    }
}
