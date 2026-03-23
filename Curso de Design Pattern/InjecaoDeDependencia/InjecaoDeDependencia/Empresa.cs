using System;

namespace InjecaoDeDependencia
{
    //public class Empresa : IObjetoEnderecoIJ //- MODO DE INJEÇÃO DE DEPENDENCIA PELA INTERFACE
    public class Empresa
    {
        public int Codigo { get; set; }
        public String RazaoSocial { get; set; }

        private IObjetoEndereco Endereco { get; set; }

        public Empresa()
        {
            this.Endereco = Localizador.getEndereco();
        }


        //**********************************************


        //MODO DE INJEÇÃO DE DEPENDENCIA PELA INTERFACE

        //private IObjetoEndereco Endereco { get; set; }

        //public void setEndereco(IObjetoEndereco obj)
        //{
        //    this.Endereco = obj;
        //}

        //**********************************************


        //MODO DE INJEÇÃO DE DEPENDENCIA PELO GET SET

        //public IObjetoEndereco _endereco;

        //public IObjetoEndereco Endereco
        //{
        //    get { return _endereco; }
        //    set { _endereco = value; }
        //}

        //**********************************************


        //MODO DE INJEÇÃO DE DEPENDENCIA PELO CONSTRUTOR

        //private IObjetoEndereco Endereco { get; set; }

        //public Empresa(IObjetoEndereco objeto)
        //{
        //    this.Endereco = objeto;
        //}
    }
}
