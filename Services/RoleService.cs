using DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class RoleService
    {
        private readonly RoleDAO dao = new RoleDAO();

        public List<Role> GetAll() => dao.GetAll();

        public Role GetById(int id) => dao.GetById(id);

        public void Add(Role r) => dao.Add(r);

        public void Update(Role r) => dao.Update(r);

        public void Delete(int id) => dao.Delete(id);
    }
}
