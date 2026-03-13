using CoreApp2_sir.Models;
using Microsoft.AspNetCore.Mvc;

namespace CoreApp2_sir.Controllers
{
    public class LoanController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult ViewAll()
        {
            LoanModel obj = new LoanModel();
            List<LoanModel> loans = obj.getData();
            return View(loans);
        }

        [HttpGet]
        public IActionResult NewApplication()
        {
            return View();
        }

        [HttpPost]
        public IActionResult NewApplication(LoanModel obj)
        {
            if (ModelState.IsValid)
            {
                LoanModel model = new LoanModel();
                bool res = model.insert(obj);

                if (res)
                {
                    ModelState.Clear();
                    ViewBag.Message = "Data Inserted Successfully";
                }
            }
            return View(obj);
        }

        [HttpGet]
        public IActionResult UpdateApplication(int id)
        {
            LoanModel model = new LoanModel();
            LoanModel obj = model.GetById(id);
            return View(obj);
        }

        [HttpPost]
        public IActionResult UpdateApplication(LoanModel obj)
        {
            if (ModelState.IsValid)
            {
                LoanModel model = new LoanModel();
                bool res = model.update(obj);

                if (res)
                {
                    ViewBag.Message = "Data Updated Successfully";
                }
            }

            return View(obj);
        }




        [HttpGet]
        public IActionResult DeleteApplication()
        {
            return View();
        }

        [HttpPost]
        public IActionResult GetLoanDetails(int AccountNo)
        {
            LoanModel model = new LoanModel();
            LoanModel obj = model.GetByAccountNo(AccountNo);

            return View("DeleteApplication", obj);
        }

        [HttpPost]
        public IActionResult DeleteApplication(LoanModel obj)
        {
            LoanModel model = new LoanModel();

            bool res = model.delete(obj.LoanNo);

            if (res)
            {
                return RedirectToAction("ViewAll");
            }

            return View(obj);
        }


    }
}
