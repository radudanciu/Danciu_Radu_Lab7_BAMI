using Danciu_Radu_Lab2_BAMI.Data;
using GrpcCustomersService.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();

builder.Services.AddDbContext<Danciu_Radu_Lab2_BAMIContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("Danciu_Radu_Lab2_BAMIContext")
    )
);

var app = builder.Build();

app.MapGrpcService<GrpcCRUDService>();
app.MapGet("/", () => "gRPC service running");

app.Run();
