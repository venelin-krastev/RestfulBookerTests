using System.Net;
using Newtonsoft.Json.Linq;
using RestSharp;

namespace RestfulBookerTests;

[TestFixture]
public class CreateBookingValidationTests : BaseApiTest
{
    [Test]
    public void CreateBookingWithMissingFirstname_ReturnsBadRequest()
    {
        // Restful Booker returns 500 for invalid input instead of the standard 400.
        // Documented here as actual behavior so the assertion doesn't surprise reviewers.
        var request = new RestRequest("/booking", Method.Post);
        request.AddJsonBody(new
        {
            lastname = "Missing",
            totalprice = 100,
            depositpaid = false,
            bookingdates = new { checkin = "2027-03-01", checkout = "2027-03-05" }
        });

        var response = Client.Execute(request);

        Assert.That((int)response.StatusCode, Is.AnyOf(400, 500),
            "POST /booking with missing firstname should be rejected (400 standard; 500 is this API's actual behavior)");
    }

    [Test]
    public void CreateBookingWithMissingBookingDates_ReturnsBadRequest()
    {
        var request = new RestRequest("/booking", Method.Post);
        request.AddJsonBody(new
        {
            firstname = "No",
            lastname = "Dates",
            totalprice = 50,
            depositpaid = true
            // bookingdates intentionally omitted
        });

        var response = Client.Execute(request);

        Assert.That((int)response.StatusCode, Is.AnyOf(400, 500),
            "POST /booking with missing bookingdates should be rejected (400 standard; 500 is this API's actual behavior)");
    }

    [Test]
    public void CreateBookingWithValidData_ReturnsOkWithPositiveBookingId()
    {
        var request = new RestRequest("/booking", Method.Post);
        request.AddHeader("Accept", "application/json");
        request.AddJsonBody(new
        {
            firstname = "Jane",
            lastname = "Doe",
            totalprice = 250,
            depositpaid = true,
            bookingdates = new { checkin = "2026-10-01", checkout = "2026-10-05" },
            additionalneeds = "Breakfast"
        });

        var response = Client.Execute(request);

        Assert.That((int)response.StatusCode, Is.EqualTo(200),
            "POST /booking should return 200 OK (Restful Booker quirk — not 201)");

        var body = JObject.Parse(response.Content!);

        Assert.That(body["bookingid"], Is.Not.Null,
            "Response must contain a bookingid field");

        Assert.That(body["bookingid"]!.Value<int>(), Is.GreaterThan(0),
            "bookingid must be a positive integer");
    }
}
