﻿using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{ 
    public class ItemCarritoViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        private int _cantidad;
        public int Id { get; set; }
        public string Tipo { get; set; }
        public string Descripcion { get; set; }
        public decimal PrecioUnitario { get; set; }
        public int Cantidad
        {
            get => _cantidad;
            set
            {
                _cantidad = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Cantidad)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Subtotal)));
            }
        }
        public decimal Subtotal => PrecioUnitario * Cantidad;
        public int? ProductId { get; set; }
        public int? ServiceId { get; set; }
        public int? ReservaOrigenId { get; set; }
        public int? OriginalSaleId { get; set; } // ID de la venta que se está pagando (Deuda)
        public int StockMaximo { get; set; }
    }
}
