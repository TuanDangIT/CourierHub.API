using CourierHub.InPost;
using CourierHub.InPost.Client.Models.Common;
using CourierHub.InPost.Client.Models.Common.Requests;
using CourierHub.InPost.Client.Models.Requests;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CourierHub.API.Endpoints.InPost
{
    public static class InPostShipmentEndpoints
    {
        public static IEndpointRouteBuilder MapInPostEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/inpost", () =>
            {
                return Results.Ok("InPost API is running.");
            });

            app.MapPost("/inpost/shipments", Createshipment);

            //app.MapGet("/inpost/parcel/{id}", GetParcel);

            app.MapGet("/inpost/shipments/{id}/label", GetShipmentlLabel);

            return app;
        }

        public async static Task<IResult> Createshipment(IInpostCourierProvider inpostCourierProvider)
        {
            var createParcelRequest = new CreateShipmentRequest
            {
                Sender = new Peer
                {
                    Name = "Name1",
                    FirstName = "Jan",
                    LastName = "Kowalski",
                    Email = "jan.kowalski@example.com",
                    Phone = "+48500111222",
                    CompanyName = "Nadawca Sp. z o.o.",
                    Address = new Address
                    {
                        Street = "Prosta",
                        BuildingNumber = "10",
                        ApartmentNumber = "5",
                        City = "Warszawa",
                        PostCode = "00-850",
                        CountryCode = "PL"
                    }
                },
                Receiver = new Peer
                {
                    Name = "Name2",
                    FirstName = "Anna",
                    LastName = "Nowak",
                    Email = "anna.nowak@example.com",
                    Phone = "+48600777888",
                    CompanyName = "Odbiorca S.A.",
                    Address = new Address
                    {
                        Street = "Długa",
                        BuildingNumber = "22",
                        ApartmentNumber = "14",
                        City = "Kraków",
                        PostCode = "31-146",
                        CountryCode = "PL"
                    }
                },
                Parcels =
                [
                    new Parcel
                        {
                            Dimensions = new Dimension
                            {
                                Length = 30m,
                                Width = 20m,
                                Height = 15m,
                                Unit = "mm"
                            },
                            Weight = new Weight
                            {
                                Amount = 2.5m,
                                Unit = "kg"
                            }
                        }
                ],
                Insurance = new InsuranceRequest
                {
                    Amount = 500m,
                    Currency = "PLN"
                },
                Cod = new CashOnDeliveryRequest
                {
                    Amount = 199.99m,
                    Currency = "PLN"
                },
                Service = "inpost_courier_standard",
                //CostCenter = "SALES-PL-01",
                //Reference = "ORDER-2026-000123",
                //IsReturn = false,
                //Comments = "Fragile item - handle with care.",            
            };

            var response = await inpostCourierProvider.Shipments.CreateShipmentAsync(createParcelRequest);

            return Results.Ok(response);
        }

        //public async static Task<IResult> GetParcel(IInpostCourierProvider inpostCourierProvider, string id)
        //{
        //    var response = await inpostCourierProvider.Parcels.GetParcelsAsync(id);
        //    return Results.Ok(response);
        //}

        public async static Task<IResult> GetShipmentlLabel(IInpostCourierProvider inpostCourierProvider, string id)
        {
            var request = new GetLabelRequest
            {
                ShipmentId = id
            };
            var response = await inpostCourierProvider.Shipments.GetLabelAsync(request);
            //if (response is null || response.Length == 0)
            //{
            //    return Results.NotFound("Parcel label was not found.");
            //}

            if (response.IsFailure)
            {
                return Results.BadRequest(response);
            }

            return Results.File(response.Value, "application/pdf", $"{id}.pdf");
        }
    }
}
