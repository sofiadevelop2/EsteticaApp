using CapaEntidad;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CapaDeDatos
{
    public class SalePaymentRepository
    {
        private readonly IDbContextFactory<SpaContext> _factory;
        public SalePaymentRepository(IDbContextFactory<SpaContext> factory) { _factory = factory; }

        public void RegistrarPago(SalePayment pago)
        {
            using var ctx = _factory.CreateDbContext();
            using var transaction = (ctx.Database.CurrentTransaction == null && System.Transactions.Transaction.Current == null)
                ? ctx.Database.BeginTransaction()
                : null;
            try
            {
                ctx.SalePayments.Add(pago);
                var venta = ctx.Sales.Find(pago.SaleId);
                if (venta != null)
                {
                    // Suma segura en memoria
                    decimal pagadoActual = venta.AmountPaid ?? 0m;
                    venta.AmountPaid = pagadoActual + pago.Amount;

                    if (venta.AmountPaid >= venta.TotalAmount)
                        venta.Status = SaleStatus.Pagado;
                }

                ctx.SaveChanges();
                transaction?.Commit();
            }
            catch
            {
                transaction?.Rollback();
                throw;
            }
        }
    }
}