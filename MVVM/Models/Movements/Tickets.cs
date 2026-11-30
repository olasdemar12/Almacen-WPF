using CommunityToolkit.Mvvm.ComponentModel;
using MaterialDesignThemes.Wpf;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.MVVM.Models.Movements
{
    public partial class Tickets : ObservableValidator
    {
        public Tickets() 
        {
            IdTicket = 0;
            IdProduct = 0;
            RegisterDate = DateTime.Now;
            AmountRegister = 0;
            Notes = string.Empty;
        }

        public Tickets(int IdProduct, DateTime RegisterDate, decimal AmountRegister, string Notes)
        {
            IdTicket = 0;
            this.IdProduct = IdProduct;
            this.RegisterDate = RegisterDate;
            this.AmountRegister = AmountRegister;
            this.Notes = Notes;
        }

        public Tickets(int IdTicket,int IdProduct, DateTime RegisterDate, decimal AmountRegister, string Notes)
        {
            this.IdTicket = IdTicket;
            this.IdProduct = IdProduct;
            this.RegisterDate = RegisterDate;
            this.AmountRegister = AmountRegister;
            this.Notes = Notes;
        }

        [ObservableProperty]
        private int _idTicket;
        [ObservableProperty]
        private int _idProduct;
        [ObservableProperty]
        private DateTime _registerDate;
        [ObservableProperty]
        private decimal _amountRegister;
        [ObservableProperty]
        private string _notes;
    }
}
