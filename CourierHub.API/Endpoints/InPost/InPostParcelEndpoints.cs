using CourierHub.Abstractions.Enums;
using CourierHub.Abstractions.Interfaces;
using CourierHub.Abstractions.Models.Common;
using CourierHub.Abstractions.Models.Requests;
using CourierHub.Abstractions.Models.Responses;

namespace CourierHub.API.Endpoints.InPost
{
    public static class InPostParcelEndpoints
    {
        public static IEndpointRouteBuilder MapInPostEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/inpost", () =>
            {
                return Results.Ok("InPost API is running.");
            });

            app.MapPost("/inpost/parcel", CreateParcel);

            app.MapGet("/inpost/parcel/{id}", GetParcel);

            app.MapGet("/inpost/parcel/{id}/label", GetParcelLabel);

            return app;
        }

        public async static Task<IResult> CreateParcel(ICourierProviderFactory factory)
        {
            var inPostProvider = factory.GetProvider(CourierProvider.InPost);
            var createParcelRequest = new CreateParcelRequest
            {
                Sender = new Sender
                {
                    FirstName = "Jan",
                    LastName = "Kowalski",
                    Email = "jan.kowalski@example.com",
                    PhoneNumber = "+48500111222",
                    CompanyName = "Nadawca Sp. z o.o.",
                    Address = new Address
                    {
                        Street = "Prosta",
                        BuildingNumber = "10",
                        ApartmentNumber = "5",
                        City = "Warszawa",
                        PostalCode = "00-850",
                        CountryCode = "PL"
                    }
                },
                Receiver = new Receiver
                {
                    FirstName = "Anna",
                    LastName = "Nowak",
                    Email = "anna.nowak@example.com",
                    PhoneNumber = "+48600777888",
                    CompanyName = "Odbiorca S.A.",
                    Address = new Address
                    {
                        Street = "Długa",
                        BuildingNumber = "22",
                        ApartmentNumber = "14",
                        City = "Kraków",
                        PostalCode = "31-146",
                        CountryCode = "PL"
                    }
                },
                Parcels =
                [
                    new Parcel
                        {
                            Dimension = new Dimension
                            {
                                Length = 30m,
                                Width = 20m,
                                Height = 15m,
                                Unit = "mm",
                                IsNonStandad = false
                            },
                            Weight = new Weight
                            {
                                Amount = 2.5m,
                                Unit = "kg"
                            }
                        }
                ],
                //Insurance = new Insurance
                //{
                //    Amount = 500m,
                //    Currency = "PLN"
                //},
                //CashOnDelivery = new CashOnDelivery
                //{
                //    Amount = 199.99m,
                //    Currency = "PLN"
                //},
                ServiceCode = "inpost_courier_standard",
                //CostCenter = "SALES-PL-01",
                //Reference = "ORDER-2026-000123",
                //IsReturn = false,
                //Comments = "Fragile item - handle with care.",            
            };

            if (inPostProvider.ParcelService is null)
            {
                return Results.Problem("Parcel service is not available for InPost provider.");
            }

            var response = await inPostProvider.ParcelService.CreateParcelAsync(createParcelRequest);

            return Results.Ok(response);
        }

        public async static Task<IResult> GetParcel(ICourierProviderFactory factory, string id)
        {
            var inPostProvider = factory.GetProvider(CourierProvider.InPost);
            if (inPostProvider.ParcelService is null)
            {
                return Results.Problem("Parcel service is not available for InPost provider.");
            }
            var response = await inPostProvider.ParcelService.GetParcelAsync(id);
            return Results.Ok(response);
        }

        public async static Task<IResult> GetParcelLabel(ICourierProviderFactory factory, string id)
        {
            var inPostProvider = factory.GetProvider(CourierProvider.InPost);
            if (inPostProvider.ParcelService is null)
            {
                return Results.Problem("Parcel service is not available for InPost provider.");
            }

            var response = await inPostProvider.ParcelService.GetLabelAsync(id);
            if (response is null || response.Length == 0)
            {
                return Results.NotFound("Parcel label was not found.");
            }

            return Results.File(response, "application/pdf", $"{id}.pdf");
        }
    }
}
