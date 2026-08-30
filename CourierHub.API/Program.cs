using CourierHub.API.Endpoints.Dpd;
using CourierHub.API.Endpoints.InPost;
using CourierHub.Core.DependencyInjection;
using CourierHub.InPost.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddCourierHub(options =>
{
    options.AddInPost(options =>
    {
        options.OrganizationId = builder.Configuration["InPost:OrganizationId"] ?? throw new ArgumentNullException();
        options.BaseUrl = builder.Configuration["InPost:BaseUrl"] ?? throw new ArgumentNullException();
        options.ApiKey = builder.Configuration["InPost:ApiKey"] ?? throw new ArgumentNullException();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });

}

app.MapInPostEndpoints();

app.MapDpdEndpoints();

app.UseHttpsRedirection();

app.Run();
