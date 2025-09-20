using Petshop.BLL.ViewModels;
using Petshop.DAL.DataContext.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;

namespace Petshop.BLL.Services.Contracts;

public interface IBlogService : ICrudService<Blog, BlogViewModel, CreateBlogViewModel, UpdateBlogViewModel>
{
    Task<BlogPageViewModel> GetPagedAsync(int page, int pageSize);

}
