using AkademiQPortfolyo.Data;
using Microsoft.AspNetCore.Mvc;
using PortfolyoDbContext;

namespace AkademiQPortfolyo.Controllers
{
    public class SkillController : Controller
    {
        // Change this to use the correct type
        private readonly PortfolyoDbContext.PortfolyoDbContext _portfolyoDbContext;

        public SkillController(PortfolyoDbContext.PortfolyoDbContext portfolyoDbContext)
        {
            _portfolyoDbContext = portfolyoDbContext;
        }

        public IActionResult Index()
        {
            //tüm yetenekleri listeleme _portfolyoDbContext kullanılarak yapılır.
            
            var SkillList = _portfolyoDbContext.SkillsTables.ToList();



            return View(SkillList);
        }

        //public IActionResult CreateSkill()
        //{
        //    return View();
        //}
        [HttpGet]
        public IActionResult UpdateSkill(int id)
        {
            var SkillUpdate = _portfolyoDbContext.SkillsTables.Find(id);
            return View(SkillUpdate);
        }
        [HttpPost]
        public IActionResult UpdateSkill(SkillsTable skills)
        {

            _portfolyoDbContext.SkillsTables.Update(skills);
            _portfolyoDbContext.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult DeleteSkill(int id)
        {
            var value = _portfolyoDbContext.SkillsTables.Find(id);
            _portfolyoDbContext.SkillsTables.Remove(value);
            _portfolyoDbContext.SaveChanges();
            return RedirectToAction("Index");
        }
    }


}
