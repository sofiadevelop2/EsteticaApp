using CapaEntidad;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace CapaDeDatos
{
    public class RoleRepository : IRoleRepository
    {
        private readonly IDbContextFactory<SpaContext> _factory;
        public RoleRepository(IDbContextFactory<SpaContext> factory) { _factory = factory; }

        public List<Role> Listar()
        {
            using var ctx = _factory.CreateDbContext();
            return ctx.Roles.ToList();
        }
    }
}
