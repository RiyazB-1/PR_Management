using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using PRManagementProject.Models;
using System.Web.Security;
using Microsoft.Ajax.Utilities;
using System.Runtime.Remoting.Contexts;
using Polly;

namespace PRManagementProject.Controllers
{
    public class AccountController : Controller
    {

        // GET: Account
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(User model)
        {
            using (PRManagementDBEntities context = new PRManagementDBEntities())
            {
                bool isValid = context.Users.Any(x=>x.UserName == model.UserName && x.UserPassword == model.UserPassword);
                if (isValid)
                {
                    FormsAuthentication.SetAuthCookie(model.UserName,false);
                    if (context.Users.Any (x => x.ID == model.ID) == context.Managers.Any(x => x.UserId == model.ID))
                    {
                        return RedirectToAction("Index", "Managers");
                    }
                    else if (context.Users.Any(x => x.ID == model.ID) == context.Tenants.Any(x => x.UserId == model.ID))
                    {
                        return RedirectToAction("Index", "Tenants");
                    }
                    else if (context.Users.Any(x => x.ID == model.ID) == context.Owners.Any(x => x.UserId == model.ID))
                    {
                        return RedirectToAction("Index", "Owners");
                    }
                    else if (context.Users.Any(x => x.UserName == model.UserName && x.UserPassword == model.UserPassword))
                    {
                        return RedirectToAction("Index", "Tenants");
                    }
                }

                ModelState.AddModelError("","Invalid username or password");
            }
            return View();
        }

        public ActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        public ActionResult SignUp(User model)
        {
            using (PRManagementDBEntities context = new PRManagementDBEntities())
            {
                context.Users.Add(model);
                context.SaveChanges();
            }
            return RedirectToAction("Login");
        }

        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Login");
        }
    }
}