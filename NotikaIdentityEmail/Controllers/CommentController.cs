using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotikaIdentityEmail.Context;
using NotikaIdentityEmail.Entities;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace NotikaIdentityEmail.Controllers
{
    public class CommentController : Controller
    {
        private readonly EmailContext _context;
        private readonly UserManager<AppUser> _userManager;

        public CommentController(EmailContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult UserComments()
        {
            var values = _context.Comments.Include(x => x.AppUser).ToList();
            return View(values);
        }
        [Authorize(Roles ="Admin")]
        public IActionResult UserCommentsList()
        {
            var values = _context.Comments.Include(x => x.AppUser).ToList();
            return View(values);
        }
        [HttpGet]
        public PartialViewResult CreateComment()
        {
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> CreateComment(Comment comment)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            comment.AppUserId = user.Id;
            comment.CommentData = DateTime.Now;

            #region
            //using(var client=new HttpClient())
            //{
            //    var apiKey = "apikey";
            //    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            //    var requestBody = new
            //    {
            //        inputs = comment.CommentDetail
            //    };
            //    var json=JsonSerializer.Serialize(requestBody);
            //    var content = new StringContent(json, Encoding.UTF8, "application/json");

            //    var response = await client.PostAsync("https://api-inference.huggingface.co/models/unitary/toxic-bert", content);

            //    var responseString = await response.Content.ReadAsStringAsync();

            //    if (responseString.TrimStart().StartsWith("["))
            //    {
            //        var doc=JsonDocument.Parse(responseString);
            //        foreach(var item in doc.RootElement[0].EnumerateArray())
            //        {
            //            string label = item.GetProperty("label").GetString();
            //            double score = item.GetProperty("score").GetDouble();

            //            if (score > 0.5)
            //            {
            //                comment.CommentStatus = "Toksik Yorum";
            //                break;
            //            }
            //        }
            //    }
            //    else
            //    {
            //        comment.CommentStatus = "Onay Bekliyor";
            //    }
            //}
            #endregion

            _context.Comments.Add(comment);
            _context.SaveChanges();
            return RedirectToAction("UserCommentsList");
        }
        public IActionResult DeleteComment(int id)
        {
            var value = _context.Comments.Find(id);
            _context.Comments.Remove(value);
            _context.SaveChanges();
            return RedirectToAction("UserCommentsList");
        }
        public IActionResult CommentStatusChangeToToxic(int id)
        {
            var value = _context.Comments.Find(id);
            value.CommentStatus = "Toksik Yorum";
            _context.SaveChanges();
            return RedirectToAction("UserCommentsList");
        }
        public IActionResult CommentStatusChangeToPassive(int id)
        {
            var value = _context.Comments.Find(id);
            value.CommentStatus = "Yorum Kaldırıldı";
            _context.SaveChanges();
            return RedirectToAction("UserCommentsList");
        }

        public IActionResult CommentStatusChangeToActive(int id)
        {
            var value = _context.Comments.Find(id);
            value.CommentStatus = "Yorum Onaylandı";
            _context.SaveChanges();
            return RedirectToAction("UserCommentsList");
        }
    }
}

