using System.Net;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using RestSharp;

namespace RestfulBookerTests;

[TestFixture]
public class AuthorizationTests : BaseApiTest
{
    [Test]
    public void DeleteBooking_WithoutToken_ReturnsForbidden()
    {
        var createRequest = new RestRequest("/booking", Method.Post);
        createRequest.AddJsonBody(new
        {
            firstname = "Auth",
            lastname = "Test",
            totalprice = 99,
            depositpaid = false,
            bookingdates = new { checkin = "2027-01-01", checkout = "2027-01-05" },
            additionalneeds = "None"
        });
        var bookingId = (int)JObject.Parse(Client.Execute(createRequest).Content!)["bookingid"]!;

        var deleteRequest = new RestRequest($"/booking/{bookingId}", Method.Delete);
        // Intentionally omitting auth — no Cookie or Authorization header.
        var response = Client.Execute(deleteRequest);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden),
            "DELETE without credentials should return 403 Forbidden");
    }

    [Test]
    public void DeleteBooking_WithInvalidToken_ReturnsForbidden()
    {
        var createRequest = new RestRequest("/booking", Method.Post);
        createRequest.AddJsonBody(new
        {
            firstname = "BadToken",
            lastname = "Test",
            totalprice = 50,
            depositpaid = true,
            bookingdates = new { checkin = "2027-02-01", checkout = "2027-02-03" },
            additionalneeds = "None"
        });
        var bookingId = (int)JObject.Parse(Client.Execute(createRequest).Content!)["bookingid"]!;

        var deleteRequest = new RestRequest($"/booking/{bookingId}", Method.Delete);
        deleteRequest.AddHeader("Cookie", "token=invalid_token_xyz");
        var response = Client.Execute(deleteRequest);

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Forbidden),
            "DELETE with an invalid token should return 403 Forbidden, not succeed");
    }
}
