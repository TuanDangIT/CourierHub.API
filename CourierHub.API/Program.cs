using CourierHub.API.Endpoints.InPost;
using CourierHub.Extensions.DependencyInjection;
using CourierHub.InPost.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddCourierService(options =>
{
    options.AddInPost(inPostOptions =>
    {
        inPostOptions.OrganizationId = builder.Configuration["InPost:OrganizationId"] ?? throw new ArgumentNullException();
        inPostOptions.ApiKey = builder.Configuration["InPost:ApiKey"] ?? throw new ArgumentNullException();
        inPostOptions.BaseUrl = builder.Configuration["InPost:BaseUrl"] ?? throw new ArgumentNullException();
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

app.UseHttpsRedirection();

app.Run();
