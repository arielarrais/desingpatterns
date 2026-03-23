using System;

namespace Builder
{
    class IphoneBuilder : ICelular
    {
        Celular celular;

        public IphoneBuilder()
        {
            this.celular = new Celular("Iphone");
        }

        public Celular Celular
        {
            get { return this.celular; }
        }

        public void BuildBateria()
        {
            this.celular.bateria = "MH 1000";
        }

        public void BuildCamera()
        {
            this.celular.camera = "16 MP";
        }

        public void BuildSistema()
        {
            this.celular.sistema = "iOS 11";
        }

        public void BuildTela()
        {
            this.celular.tela = "9";
        }
    }
}
