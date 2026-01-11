using Microsoft.AspNetCore.Mvc;
using Grpc.Net.Client;
using GrpcCustomersService;
using CustomerEntity = Danciu_Radu_Lab2_BAMI.Models.Customer;

namespace Danciu_Radu_Lab2_BAMI.Controllers
{
    public class CustomersGrpcController : Controller
    {
        private static readonly GrpcChannel channel;

        static CustomersGrpcController()
        {
            AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);
            channel = GrpcChannel.ForAddress("http://localhost:5081");
        }

        [HttpGet]
        public IActionResult Index()
        {
            var client = new CustomerService.CustomerServiceClient(channel);
            var custList = client.GetAll(new Empty());
            return View(custList);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CustomerEntity());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CustomerEntity customer)
        {
            if (!ModelState.IsValid)
                return View(customer);

            var client = new CustomerService.CustomerServiceClient(channel);

            var grpcCustomer = new GrpcCustomersService.Customer
            {
                CustomerId = customer.CustomerID,
                Name = customer.Name ?? "",
                Adress = customer.Adress ?? "",
                Birthdate = customer.BirthDate.ToString("yyyy-MM-dd")
            };

            client.Insert(grpcCustomer);
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var client = new CustomerService.CustomerServiceClient(channel);
            Customer customer = client.Get(new CustomerId() { Id = (int)id });
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var client = new CustomerService.CustomerServiceClient(channel);
            Empty response = client.Delete(new CustomerId()
            {
                Id = id
            });
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();

            var client = new CustomerService.CustomerServiceClient(channel);
            var customer = client.Get(new CustomerId { Id = id.Value });

            if (customer == null || customer.CustomerId == 0) return NotFound();

            return View(customer);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(GrpcCustomersService.Customer customer)
        {
            if (!ModelState.IsValid)
                return View(customer);

            var client = new CustomerService.CustomerServiceClient(channel);

            
            var updated = client.Update(customer);

            return RedirectToAction(nameof(Index));
        }

    }
}
