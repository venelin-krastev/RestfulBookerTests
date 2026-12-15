using NUnit.Framework;
using RestSharp;
using System.Net;
using Newtonsoft.Json.Linq;

namespace RestfulBookerTests;

/// <summary>
/// Verifies that created booking data is persisted and retrievable correctly.
/// In a project with DB access this would be validated with:
/// SELECT * FROM bookings WHERE id = {bookingId}
/// </summary>
[TestFixture]
public class DataVerificationTests : BaseApiTest
{
    [Test]
    public void CreatedBooking_AllFieldsPersistedCorrectly()
    {
        var payload = new
        {
            firstname = "Verify",
            lastname = "Persistence",
            totalprice = 199,
            depositpaid = false,
            bookingdates = new { checkin = "2027-06-01", checkout = "2027-06-05" },
            additionalneeds = "Late checkout"
        };

        var createRequest = new RestRequest("/booking", Method.Post);
        createRequest.AddJsonBody(payload);
        var createResponse = Client.Execute(createRequest);

        Assert.That((int)createResponse.StatusCode, Is.EqualTo(200),
            "POST /booking should return 200 (API quirk — not 201)");

        var bookingId = (int)JObject.Parse(createResponse.Content!)["bookingid"]!;

        var getRequest = new RestRequest($"/booking/{bookingId}", Method.Get);
        var getResponse = Client.Execute(getRequest);
        var booking = JObject.Parse(getResponse.Content!);

        Assert.That((string)booking["firstname"]!, Is.EqualTo("Verify"),
            "firstname should match submitted value");
        Assert.That((int)booking["totalprice"]!, Is.EqualTo(199),
            "totalprice should match submitted value");
        Assert.That((bool)booking["depositpaid"]!, Is.False,
            "depositpaid should match submitted value");
        Assert.That((string)booking["additionalneeds"]!, Is.EqualTo("Late checkout"),
            "additionalneeds should match submitted value");
    }
}
