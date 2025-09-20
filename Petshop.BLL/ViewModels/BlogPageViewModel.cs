using Petshop.DAL.DataContext.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petshop.BLL.ViewModels
{
    public class BlogPageViewModel
    {
          public int PageNumber { get; set; }
          public int TotalPages { get; set; }
          public string? BlogImageName { get; set; }
          public List<Blog> Blogs { get; set; } = [];

        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
    
}
