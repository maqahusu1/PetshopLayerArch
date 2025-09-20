using Petshop.DAL.DataContext;
using Petshop.DAL.DataContext.Entities;
using Petshop.DAL.Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petshop.DAL.Repositories
{
    public class BlogReprository : EfCoreRepository<Blog>, IBlogReprository
    {
        public BlogReprository(AppDbContext context) : base(context)
        {
        }
    }
}
