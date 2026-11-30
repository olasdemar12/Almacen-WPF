using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.MVVM.Models.Home
{
    public struct RowMovementsGrafic
    {
        private DateTime registerDate;
        private int tickets;
        private int outputs;

        public DateTime RegisterDate { get => registerDate; set => registerDate = value;}
        public int Tickets { get => tickets; set => tickets = value;}
        public int Outputs { get => outputs; set => outputs = value;}

        public RowMovementsGrafic()
        {
            registerDate = DateTime.Now;
            tickets = 0;
            outputs = 0;
        }

        public RowMovementsGrafic(DateTime registerDate, int tickets, int outputs)
        {
            this.registerDate = registerDate;
            this.tickets = tickets;
            this.outputs = outputs;
        }
    }
}
