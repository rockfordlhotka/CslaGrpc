using Csla.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using CslaGrpc.BusinessObjects;

// Enable HTTP/2 without TLS for local dev
AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);

var builder = Host.CreateDefaultBuilder(args);
builder.ConfigureServices(services =>
{
    services.AddCsla(o =>
        o.DataPortal(p =>
            p.AddClientSideDataPortal(c =>
                c.UseGrpcProxy(options =>
                    options.DataPortalUrl = "http://localhost:5001"
                )
            )
        )
    );
});

var host = builder.Build();

var portal = host.Services.GetRequiredService<Csla.DataPortal<PersonEdit>>();

Console.WriteLine("Fetching PersonEdit with id=1...");
var person = await portal.FetchAsync(1);
Console.WriteLine($"Got: {person.FirstName} {person.LastName} (Id={person.Id})");

Console.WriteLine("\nCreating new PersonEdit...");
var newPerson = await portal.CreateAsync();
newPerson.FirstName = "Test";
newPerson.LastName = "User";
var saved = await portal.UpdateAsync(newPerson);
Console.WriteLine($"Saved: {saved.FirstName} {saved.LastName}");
