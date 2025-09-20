using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Petshop.BLL.ViewModels;

public class BlogViewModel
{
    public string? BlogTitle { get; set; }
    public string? BlogContent { get; set; }
    public string? BlogImageName { get; set; }
}
public class CreateBlogViewModel
{
    public string? BlogTitle { get; set; }
    public string? BlogContent { get; set; }
    public IFormFile? BlogImage { get; set; }
}
public class UpdateBlogViewModel
{
    public int Id { get; set; }
    public string? BlogTitle { get; set; }
    public string? BlogContent { get; set; }
    public IFormFile? BlogImage { get; set; }
}