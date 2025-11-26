using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using MVC.Models;
using Newtonsoft.Json.Linq;

namespace MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController()
        {
            _context= new AppDbContext();
        }
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public async Task<ActionResult> LoadData()
        {
            var client = new HttpClient();
            var result = await client.GetStringAsync("https://jsonplaceholder.typicode.com/posts");
            JArray json = JArray.Parse(result);
            var posts = from item in json
                        select new Post
                        {
                            ApiId = (string)item["id"],
                            Title = (string)item["title"],
                            Body = (string)item["body"]
                        };
            return View(posts.ToList());

        }

        [HttpPost]

        public ActionResult SaveRecord(Post posts)
        {
            _context.Posts.Add(posts);
            _context.SaveChanges();
            return RedirectToAction("LoadData");
        }
    }
}