using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace part_two.Pages
{
    public class logoutModel : PageModel
    {
        public void OnGet()
        {


            //clear the session
            HttpContext.Session.Clear();
        }
    }
}
