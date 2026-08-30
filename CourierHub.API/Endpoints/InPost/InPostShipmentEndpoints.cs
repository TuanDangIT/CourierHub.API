using CourierHub.Core.Errors;
using CourierHub.Core.Result;
using CourierHub.InPost;
using CourierHub.InPost.Client.Models.Common;
using CourierHub.InPost.Client.Models.Common.Requests;
using CourierHub.InPost.Client.Models.Common.Responses;
using CourierHub.InPost.Client.Models.Requests;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.NetworkInformation;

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

            app.MapPost("/inpost/shipments", CreateShipment);

            app.MapPost("/inpost/shipments/drafts", CreateShipmentAsDraft);

            app.MapPost("/inpost/batches", CreateShipmentBatch);

            app.MapGet("/inpost/batches/{batchId}", GetShipmentBatch);

            app.MapGet("/inpost/shipments/{shipmentId}", GetShipmentById);

            app.MapGet("/inpost/shipments/{shipmentId}/label", GetShipmentlLabel);

            app.MapGet("/inpost/shipments", GetShipments);

            app.MapPatch("/inpost/shipments/{shipmentId}/pay", PayForShipment);

            return app;
        }

        public async static Task<IResult> CreateShipment(IInpostCourierProvider inpostCourierProvider)
        {
            try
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
                    //Mpk = "SALES-PL-01",
                    Reference = "ORDER-2026-000123",
                    Comments = "Fragile item - handle with care.",
                };

                var response = await inpostCourierProvider.Shipments.CreateShipmentAsync(createParcelRequest);

                if (response.IsSuccess)
                {
                    return Results.Ok(response);
                }
                else
                {
                    return Results.BadRequest(response.Errors);
                }
            }
            catch (Exception e)
            {
                return Results.InternalServerError(e);
            }
        }

        public async static Task<IResult> CreateShipmentAsDraft(IInpostCourierProvider inpostCourierProvider)
        {
            try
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
                    //Mpk = "SALES-PL-01",
                    Reference = "ORDER-2026-000123",
                    Comments = "Fragile item - handle with care.",
                    OnlyChoiceOfOffer = true
                };

                var response = await inpostCourierProvider.Shipments.CreateShipmentAsync(createParcelRequest);

                if (response.IsSuccess)
                {
                    return Results.Ok(response);
                }
                else
                {
                    return Results.BadRequest(response.Errors);
                }
            }
            catch (Exception e)
            {
                return Results.InternalServerError(e);
            }
        }

        public async static Task<IResult> CreateShipmentBatch(IInpostCourierProvider inpostCourierProvider)
        {
            try
            {
                var shipments = new List<BatchShipmentRequest>
                {
                    new BatchShipmentRequest()
                    {
                        Id = "shipment 1",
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
                                    Width  = 20m,
                                    Height = 15m,
                                    Unit   = "mm"
                                },
                                Weight = new Weight
                                {
                                    Amount = 2.5m,
                                    Unit   = "kg"
                                }
                            }
                        ],
                        Insurance = new InsuranceRequest { Amount = 500m, Currency = "PLN" },
                        Cod = new CashOnDeliveryRequest { Amount = 199.99m, Currency = "PLN" },
                        Service = "inpost_courier_standard"
                    },
                    new BatchShipmentRequest()
                    {
                        Id = "shipment 2",
                        Sender = new Peer
                        {
                            Name = "Name2",
                            FirstName = "Tomek",
                            LastName = "Kowalski",
                            Email = "tomek.kowalski@example.com",
                            Phone = "+48500111444",
                            Address = new Address
                            {
                                Street = "Przejazd",
                                BuildingNumber = "10",
                                ApartmentNumber = "5",
                                City = "Warszawa",
                                PostCode = "00-222",
                                CountryCode = "PL"
                            }
                        },
                        Receiver = new Peer
                        {
                            Name = "Name5",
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
                                    Width  = 20m,
                                    Height = 15m,
                                    Unit   = "mm"
                                },
                                Weight = new Weight
                                {
                                    Amount = 2.5m,
                                    Unit   = "kg"
                                }
                            }
                        ],
                        Insurance = new InsuranceRequest { Amount = 500m, Currency = "PLN" },
                        Cod = new CashOnDeliveryRequest { Amount = 199.99m, Currency = "PLN" },
                        Service = "inpost_courier_standard"
                    }
                };

                var request = new CreateShipmentBatchRequest()
                {
                    Shipments = shipments
                };

                var response = await inpostCourierProvider.Shipments.CreateShipmentBatchAsync(request);

                if (response.IsSuccess)
                {
                    return Results.Ok(response);
                }
                else
                {
                    return Results.BadRequest(response.Errors);
                }
            }
            catch (Exception e)
            {
                return Results.InternalServerError(e);
            }
        }

        public async static Task<IResult> GetShipments(IInpostCourierProvider inpostCourierProvider, [FromQuery] string page, [FromQuery] string size)
        {
            try
            {
                var request = new GetShipmentsRequest()
                {
                    Page = int.Parse(page),
                    PerPage = int.Parse(size)
                };

                var response = await inpostCourierProvider.Shipments.GetShipmentsAsync(request);

                if (response.IsSuccess)
                {
                    return Results.Ok(response);
                }
                else
                {
                    return Results.BadRequest(response.Errors);
                }
            }
            catch (Exception e)
            {
                return Results.InternalServerError(e);
            }
        }

        public async static Task<IResult> GetShipmentById(IInpostCourierProvider inpostCourierProvider, [FromRoute] string shipmentId)
        {
            try
            {
                var request = new GetShipmentsRequest()
                {
                    Ids = [int.Parse(shipmentId)]
                };

                var response = await inpostCourierProvider.Shipments.GetShipmentsAsync(request);

                if (response.IsSuccess)
                {
                    if (response.Value.Items.Count == 0)
                    {
                        return Results.NotFound(Result.Failure([new Error("ResouceNotFound", "ResouceNotFound", $"Shipment: {shipmentId} was not found.")]));
                    }

                    var responseWithoutPagination = Result.Success(response.Value.Items[0]);
                    return Results.Ok(responseWithoutPagination);
                }
                else
                {
                    return Results.BadRequest(response.Errors);
                }
            }
            catch (Exception e)
            {
                return Results.InternalServerError(e);
            }
        }

        public async static Task<IResult> GetShipmentlLabel(IInpostCourierProvider inpostCourierProvider, [FromRoute] string shipmentId)
        {
            try
            {
                var request = new GetLabelRequest
                {
                    ShipmentId = shipmentId
                };

                var response = await inpostCourierProvider.Shipments.GetLabelAsync(request);

                if (response.IsSuccess)
                {
                    return Results.File(response.Value, "application/pdf", $"{shipmentId}.pdf");
                }
                else
                {
                    return Results.BadRequest(response.Errors);
                }
            }
            catch (Exception e)
            {
                return Results.InternalServerError(e);
            }
        }

        public async static Task<IResult> GetShipmentBatch(IInpostCourierProvider inpostCourierProvider, [FromRoute] string batchId)
        {
            try
            {
                var request = new GetShipmentBatchRequest
                {
                    Id = int.Parse(batchId)
                };

                var response = await inpostCourierProvider.Shipments.GetShipmentBatchAsync(request);

                if (response.IsSuccess)
                {
                    return Results.Ok(response);
                }
                else
                {
                    return Results.BadRequest(response);
                }

            }catch (Exception e)
            {
                return Results.InternalServerError(e);
            }
        }

        public async static Task<IResult> PayForShipment(IInpostCourierProvider inpostCourierProvider, [FromRoute] string shipmentId, [FromQuery] string offerId)
        {
            try
            {
                var request = new PayForShipmentRequest()
                {
                    OfferId = int.Parse(offerId)
                };

                var response = await inpostCourierProvider.Shipments.PayForShipmentAsync(shipmentId, request);

                if (response.IsSuccess)
                {
                    return Results.Ok(response);
                }
                else
                {
                    return Results.BadRequest(response);
                }

            }catch (Exception e)
            {
                return Results.InternalServerError(e);
            }
        }
    }
}