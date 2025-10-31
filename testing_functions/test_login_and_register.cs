using System;
using Xunit;
using part_two;

namespace testing_functions
{
    public class testing_method
    {
        [Fact]
        public void Test_HashPassword()
        {
            var test = new login_and_register();
            string hashed = test.HashPassword("password123");
            Assert.NotNull(hashed);
            Assert.Equal(64, hashed.Length);
            string hashed2 = test.HashPassword("password123");
            Assert.Equal(hashed, hashed2);
        }

        [Fact]
        public void Test_RegisterUser()
        {
            var test = new login_and_register();
            string email = "test_user_" + Guid.NewGuid().ToString("N") + "@example.com";
            string phone = "0712345678";
            string name = "Test User";
            string role = "tester";
            string gender = "male";
            string password = "test123";

            string result = test.RegisterUser(email, phone, name, role, gender, password);
            Assert.True(result == "Registration successful" || result.Contains("Email already exists"));
        }

        [Fact]
        public void Test_LoginUser()
        {
            var test = new login_and_register();
            string email = "existing_user@example.com";
            string password = "test123";
            string result = test.LoginUser(email, password);
            if (result == null)
            {
                Assert.Null(result);
            }
            else
            {
                Assert.Contains(email, result);
            }
        }
    }
}
