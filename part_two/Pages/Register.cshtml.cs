using part_two;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;



namespace part_two.Pages
{
    public class RegisterModel : PageModel
    {

        //class instance
        login_and_register register = new login_and_register();

        //variable declarations
        public string ErrorMessage = "";
        public string name = string.Empty;
        public string email = string.Empty;
        public string phoneNumber = string.Empty;
        public string role = string.Empty;
        public string gender = string.Empty;
        public string password = string.Empty;

        public void OnPost()
        {
            // Extract form data
            name = Request.Form["name"];
            email = Request.Form["email"];
            phoneNumber = Request.Form["phoneNumber"];
            role = Request.Form["role"];
            gender = Request.Form["gender"];
            password = Request.Form["password"];

     

            // Register the user and store the result
            string registrationResult = register.RegisterUser(email, phoneNumber, name, role, gender, password);

            // Check if registration was successful or return an error
            if (registrationResult.Equals("Registration successful"))
            {
                // Clear any existing error message
                ErrorMessage = "";

                // Store user info in session
                HttpContext.Session.SetString("user_email", email);
                HttpContext.Session.SetString("user_name", name);
                HttpContext.Session.SetString("user_gender", gender);
                HttpContext.Session.SetString("user_role", role);
                HttpContext.Session.SetString("user_phone", phoneNumber);
                // Redirect to home page
                Response.Redirect("/home");
            }
            else if (registrationResult.Equals("Email already exists"))
            {
                // Show error for duplicate email
                ErrorMessage = "This email is already registered.";
            }
            else
            {
                // General error message
                ErrorMessage = "An error occurred during registration. Please try again.";
            }
        }


        public void OnGet()
        {
        }
    }
}
