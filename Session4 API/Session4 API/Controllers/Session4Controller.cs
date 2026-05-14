using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Session4_API.models;

namespace Session4_API.Controllers
{
    [ApiController]
    [Route("api/v1/")]
    public class Session4Controller : ControllerBase
    {
        LyonSession4DbContext db = new LyonSession4DbContext();

        ////Product
        //[HttpGet("products")]
        //public async Task<object> products()
        //{
        //    var product = await db.Products.ToListAsync();
        //    return product;
        //}

        //[HttpGet("products/{id}")]
        //public async Task<IActionResult> productsId(int id)
        //{
        //    var ProdId = await db.Products.FirstOrDefaultAsync(y => y.ProductId == id);

        //    if (ProdId == null)
        //    {
        //        return NotFound("Product Id not exist");
        //    }
        //    return Ok(ProdId);
        //}

        //[HttpPost("products")]
        //public async Task<IActionResult> newProducts(Product additem)
        //{
        //    bool item = await db.Products.AnyAsync(x => x.ProductName == additem.ProductName);

        //    if (!item)
        //    {
        //        db.Products.Add(additem);
        //        await db.SaveChangesAsync();
        //        return Ok(additem);
        //    }
        //    return BadRequest("Product already exist");
        //}

        //[HttpPut("products/{id}")]
        //public async Task<IActionResult> editProducts(Product edit, int id)
        //{
        //    var item = await db.Products.FindAsync(id);

        //    if (edit.ProductId != id)
        //    {
        //        return BadRequest("Product Id not same");
        //    }

        //    if (item != null)
        //    {
        //        db.Entry(item).CurrentValues.SetValues(edit);
        //        await db.SaveChangesAsync();
        //        return Ok(item);
        //    }
        //    return NotFound("Product Id not exist");
        //}

        //[HttpDelete("products/{id}")]
        //public async Task<IActionResult> deleteProduct(int id)
        //{
        //    var delete = await db.Products.FindAsync(id);

        //    if (delete != null)
        //    {
        //        var find = await db.OrderItems.Where(x => x.ProductId == id).ToListAsync();
        //        db.OrderItems.RemoveRange(find);
        //        db.Products.Remove(delete);
        //        await db.SaveChangesAsync();
        //        return Ok("Id:" + id + " Delete Successfully");
        //    }
        //    return NotFound("Product Id not exist");
        //}

        //Login
        public class LoginDTO
        {
            public string Email { get; set; }
            public string password { get; set; }
        }

        [HttpPost("login")]
        public async Task<IActionResult> login([FromBody] LoginDTO pass)
        {
            var cus = await db.Users.FirstOrDefaultAsync(x => x.Email == pass.Email);

            if (cus == null)
            {
                return NotFound("Email not exist");
            }

            var hasher = new PasswordHasher<User>();
            var verify = hasher.VerifyHashedPassword(cus, cus.Password, pass.password);

            if (verify == PasswordVerificationResult.Failed)
            {
                return BadRequest("Wrong password");
            }
            return Ok(cus);
        }

        //Forgot
        public class ForgotDTO
        {
            public string Email { get; set; }
        }

        [HttpPost("forgot")]
        public async Task<IActionResult> forgot(ForgotDTO forgot)
        {
            var cus = await db.Users.FirstOrDefaultAsync(x => x.Email == forgot.Email);

            if (cus == null)
            {
                return NotFound("Email not exist");
            }
            return Ok(new
            {
                cus.SecurityQuestion
            });
        }

        //Reset
        public class ResetDTO
        {
            public string Email { get; set; }
            public string secuAns { get; set; }
            public string NewPass { get; set; }
        }

        [HttpPost("reset")]
        public async Task<IActionResult> reset(ResetDTO reset)
        {
            var cus = await db.Users.FirstOrDefaultAsync(x => x.Email == reset.Email);
            var hasher = new PasswordHasher<User>();
            var verify = hasher.VerifyHashedPassword(cus, cus.SecurityAnswer, reset.secuAns);

            if (cus == null)
            {
                return NotFound("Email not exist");
            }

            if (verify == PasswordVerificationResult.Failed)
            {
                return BadRequest("Wrong Security Answer");
            }
            return Ok(cus);
        }

        //User
        [HttpGet("users")]
        public async Task<object> user()
        {
            var us = await db.Users.ToListAsync();
            return us;
        }

        [HttpGet("users/ques")]
        public object ques()
        {
            return new[]
            {
                "What is your mother's maiden name?",
                "What was the name of your first pet?"
            };
        }

        [HttpGet("users/{id}")]
        public async Task<IActionResult> userId(int id)
        {
            var us = await db.Users.FirstOrDefaultAsync(x => x.Id == id);

            if (us == null)
            {
                return NotFound("User Id not exist");
            }
            return Ok(us);
        }

        [HttpPost("users")]
        public async Task<IActionResult> newUsers(User us)
        {
            var hasher = new PasswordHasher<User>();
            var newCus = await db.Users.FirstOrDefaultAsync(x => x.Email == us.Email);

            if (newCus == null)
            {
                us.Password = hasher.HashPassword(us, us.Password);
                us.SecurityAnswer = hasher.HashPassword(us, us.SecurityAnswer);
                db.Users.Add(us);
                await db.SaveChangesAsync();
                return Ok(us);
            }
            return BadRequest("Email or Phone Number already exist");
        }

        [HttpPut("users/{id}")]
        public async Task<IActionResult> editUser([FromBody] User us, int id)
        {
            var hasher = new PasswordHasher<User>();
            var edit = await db.Users.FindAsync(id);

            if (edit == null)
            {
                return BadRequest("User Id not same");
            }

            if (edit != null)
            {
                edit.Password = hasher.HashPassword(edit, us.Password);
                edit.ProfilePicture = us.ProfilePicture;
                await db.SaveChangesAsync();
                return Ok("Update Successfully");
            }
            return NotFound("User Id not exist");
        }

        [HttpDelete("users/{id}")]
        public async Task<IActionResult> deleteUser(int id)
        {
            var delete = await db.Users.FindAsync(id);

            if (delete != null)
            {
                db.Users.Remove(delete);
                await db.SaveChangesAsync();
                return Ok("Id:" + id + " Delete Successfully");
            }
            return NotFound("User Id not exist");
        }

        //Address
        [HttpGet("addresses")]
        public async Task<object> address()
        {
            var ord = await db.Addresses.ToListAsync();
            return ord;
        }

        //Customer
        [HttpGet("customers")]
        public async Task<object> customer()
        {
            var cus = await db.Customers.ToListAsync();
            return cus;
        }

        [HttpGet("customers/{id}")]
        public async Task<IActionResult> customerId(int id)
        {
            var cus = await db.Customers.FirstOrDefaultAsync(x => x.CustomerId == id);

            if (cus == null)
            {
                return NotFound("Customer Id not exist");
            }
            return Ok(cus);
        }

        [HttpPost("customers")]
        public async Task<IActionResult> newCustomer(Customer cus)
        {
            var newCus = await db.Customers.FirstOrDefaultAsync(x => x.Email == cus.Email || x.PhoneNumber == cus.PhoneNumber);

            if (newCus == null)
            {
                await db.SaveChangesAsync();
                return Ok(cus);
            }
            return BadRequest("Email or Phone Number already exist");
        }

        [HttpPut("customers/{id}")]
        public async Task<IActionResult> editCus(Customer cus, int id)
        {
            var edit = await db.Customers.FindAsync(id);

            if (id != cus.CustomerId)
            {
                return BadRequest("Customer Id not same");
            }

            if (edit != null)
            {
                db.Entry(edit).CurrentValues.SetValues(cus);
                await db.SaveChangesAsync();
                return Ok("Update Successfully");
            }
            return NotFound("Customer Id not exist");
        }

        [HttpDelete("customers/{id}")]
        public async Task<IActionResult> deleteCus(int id)
        {
            var delete = await db.Customers.FindAsync(id);

            if (delete != null)
            {
                db.Customers.Remove(delete);
                await db.SaveChangesAsync();
                return Ok("Id:" + id + " Delete Successfully");
            }
            return NotFound("Customer Id not exist");
        }

        //Order
        [HttpGet("orders")]
        public async Task<object> order()
        {
            var ord = await db.Orders.ToListAsync();
            return ord;
        }

        [HttpGet("orders/{id}")]
        public async Task<IActionResult> orderId(int id)
        {
            var ord = await db.Orders.Where(x => x.CustomerId == id).ToListAsync();

            if (ord.Count != 0)
            {
                return Ok(ord);
            }
            return NotFound("Order not found");
        }

        [HttpPost("orders")]
        public async Task<IActionResult> newOrder(Order ord)
        {
            bool id = await db.Customers.AnyAsync(x => x.CustomerId == ord.CustomerId);

            if (id)
            {
                db.Orders.Add(ord);
                await db.SaveChangesAsync();
                return Ok(ord);
            }
            return NotFound("Customer Id not exist");
        }

        [HttpPut("orders/{id}")]
        public async Task<IActionResult> editOrder(int id, Order ord)
        {
            var edit = await db.Orders.FindAsync(id);

            if (id != ord.TransactionId)
            {
                return BadRequest("Order Id not same");
            }

            if (edit != null)
            {
                db.Entry(edit).CurrentValues.SetValues(ord);
                await db.SaveChangesAsync();
                return Ok(ord);
            }
            return NotFound("Order not found");
        }

        [HttpDelete("orders/{id}")]
        public async Task<IActionResult> deleteOrd(int id)
        {
            var delete = await db.Orders.FirstOrDefaultAsync(x => x.TransactionId == id);

            if (delete != null)
            {
                db.Orders.Remove(delete);
                await db.SaveChangesAsync();
                return Ok("Id:" + id + " Delete Successfully");
            }
            return NotFound("Order not found");
        }

        [HttpGet("customers/{CustomerId}/orders")]
        public async Task<IActionResult> CusId(int CustomerId)
        {
            var cus = await db.Orders.Where(x => x.CustomerId == CustomerId).ToListAsync();

            if (cus.Count != 0)
            {
                return Ok(cus);
            }
            return BadRequest("This customer Id no order");
        }

        [HttpGet("products/{ProductId}/orders")]
        public async Task<IActionResult> ProId(int ProductId)
        {
            var pro = await db.OrderItems.Where(x => x.ProductId == ProductId).Select(x => x.Transaction).Distinct().ToListAsync();

            if (pro.Count != 0)
            {
                return Ok(pro);
            }
            return BadRequest("This product Id no order");
        }
    }
}
