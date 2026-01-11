using Grpc.Core;
using DataAccess = Danciu_Radu_Lab2_BAMI.Data;
using ModelAccess = Danciu_Radu_Lab2_BAMI.Models;

namespace GrpcCustomersService.Services
{
    public class GrpcCRUDService : CustomerService.CustomerServiceBase
    {
        private DataAccess.Danciu_Radu_Lab2_BAMIContext db = null;
        public GrpcCRUDService(DataAccess.Danciu_Radu_Lab2_BAMIContext db)
        {
            this.db = db;
        }
        public override Task<CustomerList> GetAll(Empty empty, ServerCallContext
       context)
        {

            CustomerList pl = new CustomerList();
            var query = from cust in db.Customer
                        select new Customer()
                        {
                            CustomerId = cust.CustomerID,
                            Name = cust.Name,
                            Adress = cust.Adress,
                            Birthdate = cust.BirthDate.ToString("yyyy-MM-dd")
                        };
            pl.Item.AddRange(query.ToArray());
            return Task.FromResult(pl);
        }
        public override Task<Empty> Insert(Customer requestData, ServerCallContext
       context)
        {
            db.Customer.Add(new ModelAccess.Customer
            {
                Name = requestData.Name,
                Adress = requestData.Adress,
                BirthDate = DateTime.Parse(requestData.Birthdate)
            });
            db.SaveChanges();
            return Task.FromResult(new Empty());
        }
        public override Task<Customer> Get(CustomerId requestData, ServerCallContext context)
        {
            var data = db.Customer.Find(requestData.Id);

            Customer emp = new Customer()
            {
                CustomerId = data.CustomerID,
                Name = data.Name,
                Adress = data.Adress

            };
            return Task.FromResult(emp);
        }

        public override Task<Empty> Delete(CustomerId requestData, ServerCallContext
       context)
        {
            var data = db.Customer.Find(requestData.Id);
            db.Customer.Remove(data);

            db.SaveChanges();
            return Task.FromResult(new Empty());
        }
        public override Task<Customer> Update(Customer requestData, ServerCallContext context)
        {
           
            var data = db.Customer.Find(requestData.CustomerId);
            if (data == null)
                return Task.FromResult(new Customer());

           
            data.Name = requestData.Name;
            data.Adress = requestData.Adress;
            data.BirthDate = DateTime.Parse(requestData.Birthdate);

            db.SaveChanges();

         
            var updated = new Customer
            {
                CustomerId = data.CustomerID,
                Name = data.Name,
                Adress = data.Adress,
                Birthdate = data.BirthDate.ToString("yyyy-MM-dd")
            };

            return Task.FromResult(updated);
        }

    }
}
