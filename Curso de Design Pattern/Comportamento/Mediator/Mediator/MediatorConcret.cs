using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mediator
{
    public class MediatorConcret : Mediator
    {
        private ColegaConcret1 _colega1;
        private ColegaConcret2 _colega2;

        public ColegaConcret1 Colega1
        {
            set { _colega1 = value; }
        }
        public ColegaConcret2 Colega2
        {
            set { _colega2 = value; }
        }
        public override void Enviar(string mensagem, Colega colega)
        {
            if (colega == _colega1)
                _colega2.Notificar(mensagem);
            else
                _colega1.Notificar(mensagem);

        }
    }
}
