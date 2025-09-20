using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Petshop.BLL.Services.Contracts;
using Petshop.BLL.ViewModels;
using Petshop.DAL.DataContext;
using Petshop.DAL.DataContext.Entities;
using Petshop.DAL.Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text;
using System.Threading.Tasks;

namespace Petshop.BLL.Services
{
    public class BlogManager : CrudManager<Blog, BlogViewModel, CreateBlogViewModel, UpdateBlogViewModel>, IBlogService
    {
        private readonly AppDbContext _dbContext;
        public BlogManager(IRepository<Blog> respository, IMapper mapper,AppDbContext dbContext) : base(respository, mapper)
        {
            _dbContext = dbContext;
        }

        public async Task<BlogPageViewModel> GetPagedAsync(int page, int pageSize)
        {
            var totalCount = await _dbContext.Blogs.CountAsync();

            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var blogs = await _dbContext.Blogs
                .OrderByDescending(b => b.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new BlogPageViewModel
            {
                Blogs = blogs,
                BlogImageName = blogs.FirstOrDefault()?.BlogImageName,
                PageNumber = page,
                TotalPages = totalPages
            };
        }
    }
}
